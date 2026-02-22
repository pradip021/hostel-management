using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Application.Complaints;


public class GetAllComplaintHandler : IRequestHandler<GetAllComplaintQuery, List<ComplaintDto>>{
    private readonly IComplaintRepository _complaintRepo;
    private readonly IMapper _mapper;
    public GetAllComplaintHandler(IComplaintRepository complaintRepo, IMapper mapper)
    {
        _complaintRepo = complaintRepo;
        _mapper = mapper;
    }   
    
    public async Task<List<ComplaintDto>> Handle(GetAllComplaintQuery request,CancellationToken cancellationToken)
    {
        var complaints = await _complaintRepo.GetAllAsync();
        return _mapper.Map<List<ComplaintDto>>(complaints);
    }
}