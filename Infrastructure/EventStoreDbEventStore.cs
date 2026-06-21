// This file switches between a real EventStoreDB implementation and a dummy fallback using compile-time flags.
// It serializes domain events into JSON, stores them in a stream, and can replay them back into objects.

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure
{

    
#if EVENTSTORE
    using EventStore.Client;

    public class EventStoreDbEventStore : IEventStore
    {
        private readonly EventStoreClient _client;

        public EventStoreDbEventStore(EventStoreClient client)
        {
            _client = client;
        }

        public async Task AppendEventAsync(DomainEvent evt)
        {
            var json = JsonSerializer.Serialize(evt);
            var data = new EventData(Uuid.FromGuid(Guid.NewGuid()), evt.Type, Encoding.UTF8.GetBytes(json));
            await _client.AppendToStreamAsync("sample-stream", StreamState.Any, new[] { data });
        }

        public async Task<IReadOnlyList<DomainEvent>> ReadAllAsync()
        {
            var list = new List<DomainEvent>();
            await foreach (var res in _client.ReadAllAsync(Direction.Forwards, Position.Start))
            {
                if (res.Event == null) continue;
                try
                {
                    var json = Encoding.UTF8.GetString(res.Event.Data.ToArray());
                    var evt = JsonSerializer.Deserialize<DomainEvent>(json);
                    if (evt != null) list.Add(evt);
                }
                catch { }
            }

            return list;
        }
    }
#else
    // Fallback stub when EventStore client is not available at compile/runtime.
    public class EventStoreDbEventStore : IEventStore
    {
        public Task AppendEventAsync(DomainEvent evt)
        {
            throw new NotSupportedException("EventStoreDB integration is disabled. Define EVENTSTORE compilation symbol and reference EventStore.Client package to enable.");
        }

        public Task<IReadOnlyList<DomainEvent>> ReadAllAsync()
        {
            return Task.FromResult((IReadOnlyList<DomainEvent>)Array.Empty<DomainEvent>());
        }
    }
#endif
}
