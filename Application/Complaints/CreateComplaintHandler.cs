using MediatR;
using AutoMapper;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;


namespace HostelManagementSystem.Application.Complaints;


public class CreateComplaintHandler : IRequestHandler<CreateComplaintCommand, ComplaintDto>
{
    private readonly IComplaintRepository _complaintRepo;
    private readonly IMapper _mapper;

    public CreateComplaintHandler(IComplaintRepository complaintRepo, IMapper mapper)
    {
        _complaintRepo = complaintRepo;
        _mapper = mapper;
    }

    public async Task<ComplaintDto> Handle(CreateComplaintCommand request, CancellationToken cancellationToken)
    {
        var complaint = new Complaint
        {
            StudentId = request.StudentId,
            RoomId = request.RoomId,
            Title = request.Title,
            Description = request.Description,
            Status = ComplaintStatus.Open,
            CreatedDate = DateTime.UtcNow
        };

        await _complaintRepo.AddAsync(complaint);
        await _complaintRepo.SaveChangesAsync();

        return _mapper.Map<ComplaintDto>(complaint);
    }
}