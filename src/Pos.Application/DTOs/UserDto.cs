using Pos.Domain.Enums;

namespace Pos.Application.DTOs;

public sealed record UserDto(Guid Id, string Name, string Email, UserRole Role);
