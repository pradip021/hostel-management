using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace HostelManagementSystem.Application.Students;

public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, StudentDto?>
{
    private readonly IStudentRepository _studentRepo;
    private readonly IMapper _mapper;

    public GetStudentByIdHandler(IStudentRepository studentRepo, IMapper mapper)
    {
        _studentRepo = studentRepo;
        _mapper = mapper;
    }

    public async Task<StudentDto?> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var student = await _studentRepo.GetByIdAsync(request.Id);
        return student == null ? null : _mapper.Map<StudentDto>(student);
    }
}
