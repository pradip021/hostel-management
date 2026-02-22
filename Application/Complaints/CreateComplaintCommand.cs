using MediatR;
using HostelManagementSystem.Application.DTOs;

namespace HostelManagementSystem.Application.Complaints;

public record CreateComplaintCommand(int StudentId,int? RoomId,string Title,string Description):IRequest<ComplaintDto>;
