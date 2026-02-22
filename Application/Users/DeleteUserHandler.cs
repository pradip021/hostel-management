using MediatR;
using HostelManagementSystem.Application.Users;
using HostelManagementSystem.Application.Interfaces;
using AutoMapper;


namespace HostelManagementSystem.Application.Users;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUserRepository _userRepo;
     

    public DeleteUserHandler(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken){
        var user = await _userRepo.GetByIdAsync(request.Id);
        if (user == null) return false;
        await _userRepo.DeleteAsync(user);
        await _userRepo.SaveChangesAsync();
        return true;
    }
}