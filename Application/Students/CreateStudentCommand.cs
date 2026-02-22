using MediatR;
using HostelManagementSystem.Application.DTOs;

namespace HostelManagementSystem.Application.Students;

public record CreateStudentCommand(string Name, string? EnrollmentNumber, int? RoomId) : IRequest<StudentDto>;
