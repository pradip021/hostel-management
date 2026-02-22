using MediatR;
using HostelManagementSystem.Application.DTOs;


namespace HostelManagementSystem.Application.Complaints;


public record GetComplaintByIdQuery(int Id):IRequest<ComplaintDto?>;