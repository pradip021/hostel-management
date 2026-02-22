using MediatR;
using HostelManagementSystem.Application.DTOs;

namespace HostelManagementSystem.Application.Students;

public record GetStudentByIdQuery(int Id) : IRequest<StudentDto?>;