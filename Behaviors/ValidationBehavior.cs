using MediatR;
using System.Reflection;

namespace RealTimeAnalyticsPlatformSignalREventSourcing.Behaviors
{
    /*
     * This is a MEDIATR Pipeline Behavior.
     * 
     * What does that mean?
     * ----------------------
     * MediatR works like a pipeline:
     * Request → Behaviors (middlewares) → Handler → Response
     * 
     * This class runs BEFORE every request handler.
     */

    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : MediatR.IRequest<TResponse>
    {
        /*
         * This method intercepts every request going through MediatR.
         * Think of it like middleware in ASP.NET Core.
         */
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            /*
             * STEP 1: Safety check
             * If request is null → just continue pipeline
             */
            if (request == null)
                return await next();

            /*
             * STEP 2: Reflection (runtime inspection of the object)
             * We look for a property named "Payload" (case-insensitive)
             */
            var type = request.GetType();
            var payloadProp = type.GetProperty(
                "Payload",
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            /*
             * STEP 3: If Payload exists AND is a string
             */
            if (payloadProp != null && payloadProp.PropertyType == typeof(string))
            {
                // Read value of Payload property
                var value = payloadProp.GetValue(request) as string;

                /*
                 * STEP 4: Validation rule
                 * Payload must NOT be null, empty, or whitespace
                 */
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Payload must not be empty.");
                }
            }

            /*
             * STEP 5: Continue pipeline
             * If validation passes, forward request to next handler
             */
            return await next();
        }
    }
}