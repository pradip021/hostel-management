using MediatR;

namespace HostelManagementSystem.Application.Users;
 
 public record DeleteUserCommand(int Id):IRequest<bool>;