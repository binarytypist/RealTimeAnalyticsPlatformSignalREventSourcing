using MediatR;
using RealTimeAnalyticsPlatformSignalREventSourcing.Commands;
using RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Handlers
{
    /*
     * This is a MediatR COMMAND HANDLER.
     *
     * What it does:
     * - Receives a SendSampleCommand from MediatR pipeline
     * - Transforms it into a DomainEvent
     * - Persists the event into the Event Store
     *
     * This is part of CQRS + Event Sourcing pattern:
     * Command → Handler → Event Store
     */
    public class SendSampleCommandHandler : IRequestHandler<SendSampleCommand, MediatR.Unit>
    {
        // Event store abstraction (used to persist domain events)
        private readonly IEventStore _store;

        // Dependency injection of event store
        public SendSampleCommandHandler(IEventStore store)
        {
            _store = store;
        }

        /*
         * Handle method:
         * This is executed automatically by MediatR when SendSampleCommand is sent.
         */
        public async Task<MediatR.Unit> Handle(SendSampleCommand request, CancellationToken cancellationToken)
        {
            /*
             * STEP 1: Create a Domain Event
             * We convert the command into an event that represents something that happened in the system
             */
            var evt = new DomainEvent
            {
                Id = Guid.NewGuid().ToString(),          // Unique event ID
                Type = "SampleEvent",                    // Event type identifier
                Payload = request.Payload,              // Data coming from command
                CreatedUtc = DateTime.UtcNow            // Timestamp of event creation
            };

            /*
             * STEP 2: Persist event in Event Store
             * This ensures the event is stored for future replay / analytics / audit
             */
            await _store.AppendEventAsync(evt);

            /*
             * STEP 3: Return Unit (void equivalent in MediatR)
             * Indicates command completed successfully
             */
            return MediatR.Unit.Value;
        }
    }
}