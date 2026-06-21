#if EVENTSTORE
using EventStore.Client;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using RealTimeAnalyticsPlatformSignalREventSourcing.Hubs;
using System.Text;
using System.Text.Json;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure
{
    public class EventStoreSubscriptionWorker : BackgroundService
    {
        private readonly EventStoreClient _client;
        private readonly PostgresTimeSeriesStore _tsStore;
        private readonly IHubContext<AnalyticsHub> _hub;
        private readonly ILogger<EventStoreSubscriptionWorker> _logger;

        public EventStoreSubscriptionWorker(EventStoreClient client, PostgresTimeSeriesStore tsStore, IHubContext<AnalyticsHub> hub, ILogger<EventStoreSubscriptionWorker> logger)
        {
            _client = client;
            _tsStore = tsStore;
            _hub = hub;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Starting EventStore subscription worker");

            await _client.SubscribeToAllAsync(Position.Start, async (subscription, resolvedEvent, ct) =>
            {
                try
                {
                    if (resolvedEvent.Event == null) return;
                    var json = Encoding.UTF8.GetString(resolvedEvent.Event.Data.ToArray());
                    var evt = JsonSerializer.Deserialize<DomainEvent>(json);
                    if (evt == null) return;

                    // persist to time-series store
                    try { await _tsStore.InsertAsync(evt); } catch (Exception ex) { _logger.LogError(ex, "Error inserting into timeseries"); }

                    // broadcast via SignalR
                    try { await _hub.Clients.All.SendAsync("eventReceived", evt); } catch (Exception ex) { _logger.LogError(ex, "Error broadcasting event"); }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error handling event");
                }
            }, cancellationToken: stoppingToken);

            // Keep task alive while subscription runs
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
#else
// EventStore subscription worker is only available when EVENTSTORE compilation symbol is defined and
// EventStore.Client package is restored. Leave a stub so that the file exists but is ignored by the compiler.
namespace RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure
{
    public class EventStoreSubscriptionWorker { }
}
#endif

