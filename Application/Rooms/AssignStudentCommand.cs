using MediatR;

namespace HostelManagementSystem.Application.Rooms;

public record AssignStudentCommand(int RoomId,int StudentId):IRequest<bool>;