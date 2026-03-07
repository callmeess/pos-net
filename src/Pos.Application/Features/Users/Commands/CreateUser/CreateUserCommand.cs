using Pos.Application.Abstractions.Messaging;
using Pos.Application.DTOs;
using Pos.Domain.Enums;

namespace Pos.Application.Features.Users.Commands.CreateUser;

public sealed record CreateUserCommand(string Name, string Email, UserRole Role) : IRequest<UserDto>;
