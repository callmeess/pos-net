using Pos.Application.Abstractions.Messaging;
using Pos.Application.Abstractions.Persistence;
using Pos.Application.DTOs;
using Pos.Domain.Entities;

namespace Pos.Application.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("A user with the same email already exists.");
        }

        var user = new User(request.Name, request.Email, request.Role);
        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Name, user.Email, user.Role);
    }
}
