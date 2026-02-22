using MediatR;
using HostelManagementSystem.Application.DTOs;

namespace HostelManagementSystem.Application.Complaints;

public record GetComplaintsByStudentIdQuery(int StudentId) : IRequest<List<ComplaintDto>>;