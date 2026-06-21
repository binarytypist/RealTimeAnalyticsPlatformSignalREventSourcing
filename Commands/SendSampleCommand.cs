using MediatR;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Commands
{
    /*
     * This is a MediatR COMMAND (CQRS pattern).
     * 
     * What it does:
     * - Represents a request to perform an action (not a query)
     * - Carries data (Payload) from API/controller to handler
     * - Does NOT return data (returns Unit = void equivalent)
     *
     * Flow:
     * Controller → Command → Pipeline Behaviors → Handler → Business Logic
     */
    public record SendSampleCommand(string Payload) : IRequest<MediatR.Unit>;
}