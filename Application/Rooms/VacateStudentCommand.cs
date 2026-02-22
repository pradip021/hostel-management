using MediatR;
namespace HostelManagementSystem.Application.Rooms;


public record VacateStudentCommand(int RoomId, int StudentId) : IRequest<bool>;