using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;


namespace HostelManagementSystem.Application.Users;


public class GetAllUserHandler : IRequestHandler<GetAllUserQuery, List<UserDto>>
{
    public readonly IUserRepository _userRepo;
    private readonly IMapper _mapper;

    public GetAllUserHandler(IUserRepository userRepo, IMapper mapper)
    {
        _userRepo = userRepo;
        _mapper = mapper;
    }
    public async Task<List<UserDto>> Handle(GetAllUserQuery request,CancellationToken cancellationToken)
    {
        var users = await _userRepo.GetAllAsync();
        return _mapper.Map<List<UserDto>>(users);
    }
}