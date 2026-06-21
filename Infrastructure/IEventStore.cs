namespace RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure
{
    /*
     * IEventStore Interface
     * ---------------------
     * This is the abstraction layer for the Event Store system.
     *
     * What is an Event Store?
     * -----------------------
     * An Event Store is a storage system designed to persist events
     * instead of only storing current state.
     *
     * It is used in:
     * - Event Sourcing architectures
     * - CQRS systems
     * - Audit logging systems
     * - Real-time analytics pipelines
     *
     * Why an interface?
     * ------------------
     * This allows the system to:
     * - Swap implementations (e.g., EventStoreDB, in-memory, SQL, Kafka)
     * - Improve testability (mock implementations)
     * - Keep business logic independent from infrastructure
     */
    public interface IEventStore
    {
        /*
         * Stores (appends) a domain event into the event store.
         *
         * This method is responsible for:
         * - Persisting an immutable event
         * - Ensuring events are recorded in order
         * - Making events available for replay or projections
         */
        Task AppendEventAsync(DomainEvent evt);

        /*
         * Reads all stored domain events from the event store.
         *
         * Important notes:
         * - Used for rebuilding state (event replay)
         * - Can be used for analytics or projections
         * - In production systems, this is often replaced by
         *   stream-based or filtered queries instead of full reads
         */
        Task<IReadOnlyList<DomainEvent>> ReadAllAsync();
    }
}w