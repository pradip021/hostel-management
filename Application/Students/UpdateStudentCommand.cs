using MediatR;
using HostelManagementSystem.Application.DTOs;

namespace HostelManagementSystem.Application.Students;

public record UpdateStudentCommand(int Id, string Name, string EnrollmentNumber, int? RoomId) : IRequest<StudentDto?>;
