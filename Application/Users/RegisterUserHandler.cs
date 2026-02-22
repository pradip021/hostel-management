using MediatR;
using AutoMapper;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;



namespace HostelManagementSystem.Application.Users;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, UserDto>
{
    private readonly IUserRepository _userRepo;
    private readonly IMapper _mapper;
    public RegisterUserHandler(IUserRepository userRepo, IMapper mapper)
    {
        _userRepo = userRepo;
        _mapper = mapper;
    }
    public async Task<UserDto> Handle(RegisterUserCommand request,CancellationToken cancellationToken)
    {
        var user =new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = Enum.Parse<UserRole>(request.Role, true)
        };

        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync();

        return _mapper.Map<UserDto>(user);
    }
}