using Microsoft.Extensions.DependencyInjection;

namespace Pos.Application.Abstractions.Messaging;

public sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        var handler = serviceProvider.GetRequiredService(handlerType);

        var behaviorsType = typeof(IEnumerable<>).MakeGenericType(
            typeof(IPipelineBehavior<,>).MakeGenericType(requestType, typeof(TResponse)));
        var behaviors = (IEnumerable<object>)serviceProvider.GetService(behaviorsType)!;

        // Build the pipeline: innermost is the actual handler, wrapped by behaviors
        RequestHandlerDelegate<TResponse> pipeline = () =>
        {
            var method = handlerType.GetMethod("Handle")!;
            return (Task<TResponse>)method.Invoke(handler, [request, cancellationToken])!;
        };

        foreach (var behavior in behaviors.Reverse())
        {
            var current = pipeline;
            var behaviorMethod = behavior.GetType().GetMethod("Handle")!;
            pipeline = () => (Task<TResponse>)behaviorMethod.Invoke(behavior, [request, current, cancellationToken])!;
        }

        return pipeline();
    }
}
