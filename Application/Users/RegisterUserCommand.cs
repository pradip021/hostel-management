using MediatR;
using HostelManagementSystem.Application.DTOs;

namespace HostelManagementSystem.Application.Users;

public record RegisterUserCommand(
            string Name,
            string Email,
            string Password,
            string Role
) :IRequest<UserDto>;