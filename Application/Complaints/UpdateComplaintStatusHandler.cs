using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.Complaints;

namespace HostelManagementSystem.Application.Interfaces;


public class UpdateComplaintStatusHandler : IRequestHandler<UpdateComplaintStatusCommand, ComplaintDto?>
{
    private readonly IComplaintRepository _complaintRepo;
    private readonly IMapper _mapper;
    public UpdateComplaintStatusHandler(IComplaintRepository complaintRepository, IMapper mapper)
    {
        _complaintRepo = complaintRepository;
        _mapper = mapper;
    }
    public async Task<ComplaintDto?> Handle(UpdateComplaintStatusCommand request, CancellationToken cancellationToken)
    {
        var complaint = await _complaintRepo.GetByIdAsync(request.Id);
        if (complaint == null)
        {
            return null;
        }
        if (Enum.TryParse(request.Status, true, out ComplaintStatus newStatus))
        {
            complaint.Status = newStatus;
            if (newStatus == ComplaintStatus.Resolved)
                complaint.ResolvedDate = DateTime.UtcNow;

        }

        await _complaintRepo.UpdateAsync(complaint);
        await _complaintRepo.SaveChangesAsync();
        return _mapper.Map<ComplaintDto>(complaint);
    }
}
