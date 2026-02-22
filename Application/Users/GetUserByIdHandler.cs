using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Application.Users;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IUserRepository _userRepo;
    private readonly IMapper _mapper;
    public GetUserByIdHandler(IUserRepository userRepo, IMapper mapper)
    {
        _userRepo = userRepo;
        _mapper = mapper;
    }
    public async Task<UserDto?> Handle(GetUserByIdQuery request,CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByIdAsync(request.Id);
        return user == null ? null : _mapper.Map<UserDto>(user); 
    }
}