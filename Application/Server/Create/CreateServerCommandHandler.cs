using ApplicationLayer.Auth;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.ServerManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.Create;

public class CreateServerCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    ServerManagementService serverManagementService
) : IRequestHandler<CreateServerCommand, Result<CreatedServerDto>>
{
    public Task<Result<CreatedServerDto>> Handle(CreateServerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId userId = currentUser.GetRequiredUserId();
        User? user = userRepository.FindById(userId);
        if (user is null)
            throw new EntityNotFoundException(typeof(User), userId);
        Result<Domain.Aggregates.Server.Server> result = serverManagementService.CreateServer(user, request.Name);
        if (result.IsFailure)
            return Task.FromResult(Result<CreatedServerDto>.Failure(result.Error));
        Domain.Aggregates.Server.Server server = result.Value!;
        serverRepository.Add(server);
        userRepository.Save(user);
        return Task.FromResult(Result<CreatedServerDto>.Success(new CreatedServerDto(server.Id.Value, server.Name)));
    }
}