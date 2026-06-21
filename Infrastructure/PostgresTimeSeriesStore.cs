using Npgsql;
using System.Text.Json;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure
{
    /*
     * PostgresTimeSeriesStore
     * ------------------------
     * This class implements a time-series / event storage layer using PostgreSQL.
     *
     * Purpose:
     * ---------
     * - Persist Domain Events into a relational database
     * - Act as an alternative to EventStoreDB or InMemoryEventStore
     * - Support analytics, auditing, and historical event queries
     *
     * Architectural Role:
     * -------------------
     * This is part of a "multi-event-store architecture":
     *
     *   DomainEvent
     *        ↓
     *   Event Store (multiple implementations)
     *        ↓
     *   - InMemory (dev)
     *   - EventStoreDB (production streaming)
     *   - PostgreSQL (analytics / time-series storage)
     */
    public class PostgresTimeSeriesStore
    {
        /*
         * Connection string for PostgreSQL database
         */
        private readonly string _connectionString;

        public PostgresTimeSeriesStore(IConfiguration configuration)
        {
            // Read connection string from configuration (appsettings.json / env vars)
            _connectionString = configuration.GetSection("Postgres")["ConnectionString"] ?? string.Empty;

            /*
             * Ensures database + table exist at startup
             *
             * ⚠️ Note:
             * This is convenient for development,
             * but in production this should be handled via migrations (EF Core / SQL scripts)
             */
            EnsureDatabaseAndTable().GetAwaiter().GetResult();
        }

        /*
         * Ensures that:
         * 1. Target PostgreSQL database exists
         * 2. Required table exists inside it
         */
        private async Task EnsureDatabaseAndTable()
        {
            var builder = new NpgsqlConnectionStringBuilder(_connectionString);

            // Target database name (defaults to "analytics" if not specified)
            var targetDb = string.IsNullOrWhiteSpace(builder.Database) ? "analytics" : builder.Database;

            /*
             * Step 1: Connect to maintenance database ("postgres")
             * This is required because you cannot create a database while connected to itself.
             */
            var maintBuilder = new NpgsqlConnectionStringBuilder(_connectionString) { Database = "postgres" };

            await using var maintConn = new NpgsqlConnection(maintBuilder.ConnectionString);
            await maintConn.OpenAsync();

            /*
             * Check if target database exists
             */
            await using (var cmdCheck = new NpgsqlCommand(
                "SELECT COUNT(*) FROM pg_database WHERE datname = @db",
                maintConn))
            {
                cmdCheck.Parameters.AddWithValue("db", targetDb);

                var existsObj = await cmdCheck.ExecuteScalarAsync();
                var exists = Convert.ToInt64(existsObj ?? 0L);

                // Create database if missing
                if (exists == 0)
                {
                    await using var cmdCreate =
                        new NpgsqlCommand($"CREATE DATABASE \"{targetDb}\";", maintConn);

                    await cmdCreate.ExecuteNonQueryAsync();
                }
            }

            /*
             * Step 2: Ensure time-series table exists
             * This table stores all domain events in JSON form.
             */
            var targetBuilder = new NpgsqlConnectionStringBuilder(_connectionString)
            {
                Database = targetDb
            };

            await using var conn = new NpgsqlConnection(targetBuilder.ConnectionString);
            await conn.OpenAsync();

            var ddl = @"
                CREATE TABLE IF NOT EXISTS timeseries (
                    id uuid PRIMARY KEY,
                    event_id text NOT NULL,
                    event_type text NOT NULL,
                    payload jsonb,
                    created_utc timestamp without time zone
                );
            ";

            await using var cmd = new NpgsqlCommand(ddl, conn);
            await cmd.ExecuteNonQueryAsync();
        }

        /*
         * Inserts a domain event into PostgreSQL time-series table
         */
        public async Task InsertAsync(DomainEvent evt)
        {
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = @"
                INSERT INTO timeseries
                    (id, event_id, event_type, payload, created_utc)
                VALUES
                    (@id, @event_id, @event_type, @payload, @created_utc)
                ON CONFLICT DO NOTHING;
            ";

            await using var cmd = new NpgsqlCommand(sql, conn);

            /*
             * Map DomainEvent → database row
             */
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@event_id", evt.Id);
            cmd.Parameters.AddWithValue("@event_type", evt.Type);

            /*
             * Store payload as JSONB (flexible schema storage)
             */
            cmd.Parameters.AddWithValue(
                "@payload",
                JsonSerializer.SerializeToElement(evt.Payload)
            );

            cmd.Parameters.AddWithValue("@created_utc", evt.CreatedUtc);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}