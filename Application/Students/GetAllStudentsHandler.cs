using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HostelManagementSystem.Application.Students;

public class GetAllStudentsHandler : IRequestHandler<GetAllStudentQuery, List<StudentDto>>
{
      private readonly IStudentRepository _studentRepo;
    private readonly IMapper _mapper;

    public GetAllStudentsHandler(IStudentRepository studentRepo, IMapper mapper)
    {
        _studentRepo = studentRepo;
        _mapper = mapper;
    }
    public async Task<List<StudentDto>> Handle(GetAllStudentQuery request,CancellationToken cancellationToken)
    {
        var students = await _studentRepo.GetAllAsync();
        return _mapper.Map<List<StudentDto>>(students);
    }
}