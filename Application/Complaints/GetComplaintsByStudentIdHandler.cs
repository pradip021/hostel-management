using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace HostelManagementSystem.Application.Complaints;

public class GetComplaintsByStudentIdHandler : IRequestHandler<GetComplaintsByStudentIdQuery, List<ComplaintDto>>
{

    private readonly IComplaintRepository _complaintRepo;
    private readonly IMapper _mapper;

    public GetComplaintsByStudentIdHandler(IComplaintRepository complaintRepo, IMapper mapper)
    {
        _complaintRepo = complaintRepo;
        _mapper = mapper;
    }

    public async Task<List<ComplaintDto>> Handle(GetComplaintsByStudentIdQuery request, CancellationToken cancellationToken)
    {

        var allComplaints = await _complaintRepo.GetAllAsync();
        //    var complaints = await _complaintRepo.GetAllAsync(c => c.StudentId == request.StudentId);
        var complaints = allComplaints.Where(c => c.StudentId == request.StudentId).ToList();
        return _mapper.Map<List<ComplaintDto>>(complaints);
    }
}
