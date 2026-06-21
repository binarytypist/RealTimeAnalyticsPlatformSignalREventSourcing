using Microsoft.AspNetCore.SignalR;
using RealTimeAnalyticsPlatformSignalREventSourcing.Hubs;
using System.Collections.Concurrent;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure
{
    /*
     * InMemoryEventStore
     * -------------------
     * This is a SIMPLE, in-memory implementation of IEventStore.
     *
     * Purpose:
     * ---------
     * - Used for development, testing, or demos
     * - NOT suitable for production (data is lost on restart)
     *
     * What it does:
     * -------------
     * - Stores events in memory (ConcurrentQueue)
     * - Immediately broadcasts events to SignalR clients
     * - Allows reading all stored events
     *
     * Architecture role:
     * ------------------
     * This acts as a lightweight replacement for:
     * - EventStoreDB
     * - Database-backed event store
     */
    public class InMemoryEventStore : IEventStore
    {
        /*
         * Thread-safe queue for storing events in memory.
         * ConcurrentQueue ensures safe access across multiple threads.
         */
        private readonly ConcurrentQueue<DomainEvent> _events = new();

        /*
         * SignalR hub context used to push real-time updates
         * to all connected clients.
         */
        private readonly IHubContext<AnalyticsHub> _hubContext;

        public InMemoryEventStore(IHubContext<AnalyticsHub> hubContext)
        {
            _hubContext = hubContext;
        }

        /*
         * Appends an event to the in-memory store.
         *
         * Steps:
         * 1. Store event in queue
         * 2. Immediately broadcast event to all connected clients via SignalR
         *
         * Note:
         * - Fire-and-forget SignalR send (_ = ...)
         * - No persistence (data lost if app restarts)
         */
        public Task AppendEventAsync(DomainEvent evt)
        {
            _events.Enqueue(evt);

            // Broadcast event to all connected real-time clients
            _ = _hubContext.Clients.All.SendAsync("eventReceived", evt);

            return Task.CompletedTask;
        }

        /*
         * Returns all events currently stored in memory.
         *
         * Note:
         * - Converts queue snapshot into array
         * - Safe but not durable (volatile storage)
         */
        public Task<IReadOnlyList<DomainEvent>> ReadAllAsync()
        {
            var arr = _events.ToArray();
            return Task.FromResult((IReadOnlyList<DomainEvent>)arr);
        }
    }
}