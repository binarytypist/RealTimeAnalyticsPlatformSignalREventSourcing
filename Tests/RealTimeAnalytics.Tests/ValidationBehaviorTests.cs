using Moq;
using MediatR;
using RealTimeAnalyticsPlatformSignalREventSourcing.Behaviors;
using RealTimeAnalyticsPlatformSignalREventSourcing.Commands;
using System.Threading.Tasks;
using Xunit;

namespace RealTimeAnalytics.Tests
{
    public class ValidationBehaviorTests
    {
        [Fact]
        public async Task Validation_Fails_On_Empty_Payload()
        {
            var behavior = new ValidationBehavior<SendSampleCommand, MediatR.Unit>();
            var request = new SendSampleCommand("");

            var ex = await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await behavior.Handle(request, () => Task.FromResult(MediatR.Unit.Value), CancellationToken.None);
            });

            Assert.Contains("Payload must not be empty", ex.Message);
        }
    }
}
