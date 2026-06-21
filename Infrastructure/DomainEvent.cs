namespace RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure
{
    /*
     * This is a DOMAIN EVENT model used in Event Sourcing architecture.
     *
     * What is a Domain Event?
     * ------------------------
     * A Domain Event represents something that HAS HAPPENED in the system.
     * It is immutable and stored for:
     * - audit history
     * - replaying system state
     * - analytics
     * - real-time updates (e.g., SignalR)
     *
     * Example:
     * "UserCreated", "OrderPlaced", "SampleEvent"
     */
    public class DomainEvent
    {
        /*
         * Unique identifier for the event
         * Used for tracking and deduplication
         */
        public string Id { get; set; } = string.Empty;

        /*
         * Type of event (used for routing / filtering)
         * Example: "SampleEvent", "UserCreated"
         */
        public string Type { get; set; } = string.Empty;

        /*
         * Event data payload (usually JSON string)
         * Contains actual business data related to the event
         */
        public string Payload { get; set; } = string.Empty;

        /*
         * Timestamp when the event was created (UTC time)
         * Important for ordering and replaying events correctly
         */
        public DateTime CreatedUtc { get; set; }
    }
}