using Microsoft.Extensions.Hosting;
using RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Projections
{
    public class TimeSeriesProjectionWorker : BackgroundService
    {
        private readonly IEventStore _store;
        private readonly PostgresTimeSeriesStore _tsStore;
        private readonly ILogger<TimeSeriesProjectionWorker> _logger;
        private readonly HashSet<string> _processed = new();

        public TimeSeriesProjectionWorker(IEventStore store, PostgresTimeSeriesStore tsStore, ILogger<TimeSeriesProjectionWorker> logger)
        {
            _store = store;
            _tsStore = tsStore;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("TimeSeriesProjectionWorker started");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var events = await _store.ReadAllAsync();
                    foreach (var evt in events)
                    {
                        if (_processed.Contains(evt.Id)) continue;
                        await _tsStore.InsertAsync(evt);
                        _processed.Add(evt.Id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Projection worker error");
                }

                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }
    }
}
