using Microsoft.AspNetCore.SignalR;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Hubs
{
    /*
     * This is a SignalR Hub.
     *
     * What is SignalR?
     * - A real-time communication framework in ASP.NET Core
     * - Enables server ↔ client live updates (WebSockets, fallback transports)
     *
     * What this Hub does:
     * - Acts as a communication endpoint between backend and frontend clients
     * - Clients can connect, listen, and receive real-time analytics updates
     *
     * In an event-sourcing / analytics system:
     * - Events can be pushed here after being stored
     * - Clients can subscribe to live data streams
     */
    public class AnalyticsHub : Hub
    {
        /*
         * Currently empty on purpose.
         *
         * Why?
         * - Hubs are often kept minimal
         * - Business logic should NOT live here
         * - Instead, services / event handlers push messages to clients
         *
         * Example future extensions:
         * - JoinGroup("agency-1")
         * - SubscribeToAnalytics()
         * - SendLiveMetricUpdate()
         */
    }
}