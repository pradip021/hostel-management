using MediatR;

namespace HostelManagementSystem.Application.Students;

public record DeleteStudentCommand(int Id) : IRequest<bool>;
