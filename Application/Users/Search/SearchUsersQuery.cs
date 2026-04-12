using ApplicationLayer.Common;
using ApplicationLayer.DTO;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Users.Search;

public record SearchUsersQuery(string Username, int Skip = 0, int Take = 100)
    : IRequest<Result<ResultSet<SimpleUserDto>>>, IAuthenticatedRequest;