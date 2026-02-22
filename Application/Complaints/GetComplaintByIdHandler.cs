using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;


namespace HostelManagementSystem.Application.Complaints;

public class GetComplaintByIdHandler : IRequestHandler<GetComplaintByIdQuery, ComplaintDto?>
{
    private readonly IComplaintRepository _complaintRepo;
    private readonly IMapper _mapper;
    public GetComplaintByIdHandler(IComplaintRepository complaintRepo, IMapper mapper)
    {
        _complaintRepo = complaintRepo;
        _mapper = mapper;
    }

 public async Task<ComplaintDto?> Handle(GetComplaintByIdQuery request, CancellationToken cancellationToken)
    {
        var complaint = await _complaintRepo.GetByIdAsync(request.Id);
        if (complaint == null) return null;
        return _mapper.Map<ComplaintDto>(complaint);
    }
}