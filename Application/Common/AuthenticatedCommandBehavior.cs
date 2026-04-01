using ApplicationLayer.Auth;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Common;

public sealed class AuthenticatedCommandBehavior<TRequest, TResponse>(
    ICurrentUser currentUser
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is IAuthenticatedRequest && !currentUser.IsAuthenticated)
        {
            if (typeof(TResponse) == typeof(Result))
                return (TResponse)(object)Result.Failure("Unauthorized");
            if (typeof(TResponse).IsGenericType &&
                typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
            {
                var tArg = typeof(TResponse).GetGenericArguments()[0];
                var failureMethod = typeof(Result<>)
                    .MakeGenericType(tArg)
                    .GetMethod("Failure", [typeof(string)])!;
                return (TResponse)failureMethod.Invoke(null, ["Unauthorized"])!;
            }
            throw new UnauthorizedAccessException("Unauthorized");
        }
        return await next(cancellationToken);
    }
}