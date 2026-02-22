using MediatR;
using AutoMapper;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace HostelManagementSystem.Application.Students;

public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, StudentDto?>
{
    private readonly IStudentRepository _studentRepo;
    private readonly IMapper _mapper;

    public UpdateStudentHandler(IStudentRepository studentRepo, IMapper mapper)
    {
        _studentRepo = studentRepo;
        _mapper = mapper;
    }

    public async Task<StudentDto?> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepo.GetByIdAsync(request.Id);
        if (student == null)
            return null;

        student.Name = request.Name;
        student.EnrollmentNumber = request.EnrollmentNumber;
        student.RoomId = request.RoomId;

        await _studentRepo.UpdateAsync(student);
        await _studentRepo.SaveChangesAsync();

        return _mapper.Map<StudentDto>(student);
    }
}
