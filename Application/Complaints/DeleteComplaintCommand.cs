using MediatR;
using HostelManagementSystem.Application.DTOs;
namespace HostelManagementSystem.Application.Complaints;

public record DeleteComplaintCommand(int Id ):IRequest<bool>;