using RealTimeAnalyticsPlatformSignalREventSourcing.Commands;
using RealTimeAnalyticsPlatformSignalREventSourcing.Handlers;
using RealTimeAnalyticsPlatformSignalREventSourcing.Infrastructure;
using Xunit;

namespace RealTimeAnalytics.Tests
{
    public class SendSampleCommandHandlerTests
    {
        private class TestStore : IEventStore
        {
            public List<DomainEvent> Events { get; } = new();
            public Task AppendEventAsync(DomainEvent evt)
            {
                Events.Add(evt);
                return Task.CompletedTask;
            }

            public Task<IReadOnlyList<DomainEvent>> ReadAllAsync()
            {
                return Task.FromResult((IReadOnlyList<DomainEvent>)Events);
            }
        }

        [Fact]
        public async Task Handler_Appends_Event_To_Store()
        {
            var store = new TestStore();
            var handler = new SendSampleCommandHandler(store);

            await handler.Handle(new SendSampleCommand("{\"msg\":\"x\"}"), CancellationToken.None);

            Assert.Single(store.Events);
            Assert.Equal("SampleEvent", store.Events[0].Type);
        }
    }
}
