using MediatR;
using HostelManagementSystem.Application.DTOs;
using System.Collections.Generic;

namespace HostelManagementSystem.Application.Complaints;


public record GetAllComplaintQuery():IRequest<List<ComplaintDto>>;