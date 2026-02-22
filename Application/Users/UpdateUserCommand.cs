using MediatR;

namespace HostelManagementSystem.Application.Users;


public record UpdateUserCommand(
        int Id,
        string Name,
        string Email,
        string Role
    ) : IRequest<bool>;