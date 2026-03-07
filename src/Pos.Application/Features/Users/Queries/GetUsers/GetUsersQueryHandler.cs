using Pos.Application.Abstractions.Messaging;
using Pos.Application.Abstractions.Persistence;
using Pos.Application.DTOs;

namespace Pos.Application.Features.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    public async Task<IReadOnlyList<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.ListAsync(cancellationToken);
        return users.Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role)).ToList();
    }
}
