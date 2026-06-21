using MediatR;

#if EVENTSTORE
using EventStore.Client;
#endif

/*
 * ============================================
 * APPLICATION BOOTSTRAP (Program.cs)
 * ============================================
 *
 * This is the entry point of the application.
 *
 * Responsibilities:
 * ------------------
 * 1. Configure dependency injection (services)
 * 2. Configure infrastructure (SignalR, EventStore, Postgres)
 * 3. Setup MediatR (CQRS command pipeline)
 * 4. Map HTTP endpoints and SignalR hubs
 * 5. Start the ASP.NET Core app
 *
 * Architecture Style:
 * --------------------
 * - CQRS (Command Query Responsibility Segregation)
 * - Event Sourcing (optional via EventStoreDB)
 * - Real-time streaming via SignalR
 */

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// CORE FRAMEWORK SERVICES
// =====================================================

// Enables Razor Pages (used for default UI / error pages)
builder.Services.AddRazorPages();

// Enables SignalR (real-time WebSocket communication)
builder.Services.AddSignalR();

// Application configuration (appsettings.json, env vars)
var configuration = builder.Configuration;

// =====================================================
// EVENT STORE CONFIGURATION (CONDITIONAL)
// =====================================================

#if EVENTSTORE

/*
 * REAL EVENT STORE MODE (EventStoreDB)
 *
 * This block is compiled ONLY when EVENTSTORE symbol is defined.
 *
 * Used for:
 * - Production-grade event sourcing
 * - Distributed event streaming
 */

var esConn = configuration.GetSection("EventStore")["ConnectionString"]
              ?? "esdb://localhost:2113?tls=false";

// Register EventStoreDB client
builder.Services.AddSingleton(sp =>
    new EventStoreClient(EventStoreClientSettings.Create(esConn))
);

// Register EventStore-based implementation of IEventStore
builder.Services.AddSingleton<
    RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure.IEventStore,
    RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure.EventStoreDbEventStore>();

// Register PostgreSQL projection store (for analytics / read models)
builder.Services.AddSingleton<
    RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure.PostgresTimeSeriesStore>();

// Background worker that subscribes to EventStoreDB stream
builder.Services.AddHostedService<
    RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure.EventStoreSubscriptionWorker>();

#else

/*
 * DEVELOPMENT / FALLBACK MODE
 *
 * Uses in-memory event store instead of EventStoreDB.
 * Suitable for local development and testing.
 */

// In-memory event store (no persistence)
builder.Services.AddSingleton<
    RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure.IEventStore,
    RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure.InMemoryEventStore>();

// PostgreSQL projection store still active for analytics storage
builder.Services.AddSingleton<
    RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure.PostgresTimeSeriesStore>();

// Background worker that polls events and builds projections
builder.Services.AddHostedService<
    RealTimeAnalyticsPlatformSignalREventSourcing.Projections.TimeSeriesProjectionWorker>();

#endif

// =====================================================
// MEDIATR (CQRS PIPELINE)
// =====================================================

// Registers all MediatR handlers (commands, queries)
builder.Services.AddMediatR(
    typeof(RealTimeAnalyticsPlatformSignalREventSourcing.Commands.SendSampleCommand).Assembly
);

// Pipeline behavior (middleware for commands)
// Example: validation, logging, authorization, etc.
builder.Services.AddTransient(
    typeof(MediatR.IPipelineBehavior<,>),
    typeof(RealTimeAnalyticsPlatformSignalREventSourcing.Behaviors.ValidationBehavior<,>)
);

// =====================================================
// BUILD APPLICATION
// =====================================================

var app = builder.Build();

// =====================================================
// HTTP PIPELINE CONFIGURATION
// =====================================================

// Error handling (production only)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// HTTPS redirection middleware
app.UseHttpsRedirection();

// Static files (wwwroot)
app.UseStaticFiles();

// Routing middleware
app.UseRouting();

// Authorization middleware (no authentication shown here yet)
app.UseAuthorization();

// =====================================================
// SIGNALR HUB MAPPING
// =====================================================

/*
 * Real-time analytics hub endpoint
 * Clients connect here via WebSocket/SignalR
 */
app.MapHub<RealTimeAnalyticsPlatformSignalREventSourcing.Hubs.AnalyticsHub>(
    "/hubs/analytics"
);

// =====================================================
// MINIMAL API ENDPOINT (COMMAND ENTRY POINT)
// =====================================================

/*
 * This endpoint acts as the COMMAND entry point (CQRS).
 *
 * Flow:
 * -----
 * HTTP Request → MediatR Command → Handler → Event Store → SignalR
 */
app.MapPost("/api/events", async (HttpContext http, MediatR.IMediator mediator) =>
{
    // Read raw request body
    using var sr = new StreamReader(http.Request.Body);
    var body = await sr.ReadToEndAsync();

    // Validate input
    if (string.IsNullOrWhiteSpace(body))
        return Results.BadRequest();

    // Send command into MediatR pipeline
    await mediator.Send(
        new RealTimeAnalyticsPlatformSignalREventSourcing.Commands.SendSampleCommand(body)
    );

    return Results.Accepted();
});

// =====================================================
// RAZOR PAGES
// =====================================================

// Enables Razor page endpoints (error pages, etc.)
app.MapRazorPages();

// =====================================================
// START APPLICATION
// =====================================================

app.Run();