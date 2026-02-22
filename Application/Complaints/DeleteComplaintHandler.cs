using MediatR;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Application.Complaints;


public class DeleteComplaintHandler : IRequestHandler<DeleteComplaintCommand, bool>
{
    private readonly IComplaintRepository _complaintRepo;
    public DeleteComplaintHandler(IComplaintRepository complaintRepository)
    {
        _complaintRepo = complaintRepository;
    }

    public async Task<bool> Handle(DeleteComplaintCommand request,CancellationToken cancellationToken)
    {
        var complaint = await _complaintRepo.GetByIdAsync(request.Id);
        if (complaint == null) return false;
         
        await _complaintRepo.DeleteAsync(complaint);
        await _complaintRepo.SaveChangesAsync();
        return true;
    }
}