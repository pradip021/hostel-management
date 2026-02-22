using MediatR;
using HostelManagementSystem.Application.DTOs;
using System.Collections.Generic;

namespace HostelManagementSystem.Application.Students;

public record GetAllStudentQuery():IRequest<List<StudentDto>>;
