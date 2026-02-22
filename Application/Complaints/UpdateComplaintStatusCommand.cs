using MediatR;
using HostelManagementSystem.Application.DTOs;

namespace HostelManagementSystem.Application.Complaints;

public record UpdateComplaintStatusCommand(int Id ,string Status):IRequest<ComplaintDto?>;



