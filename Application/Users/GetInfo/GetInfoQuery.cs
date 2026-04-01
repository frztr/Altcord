using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Users.GetInfo;

public sealed record GetInfoQuery() : IRequest<Result<UserInfoDto>>, IAuthenticatedRequest;