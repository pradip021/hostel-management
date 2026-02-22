using MediatR;
using HostelManagementSystem.Application.Interfaces;
using HostelManagementSystem.Domain.Entities;

namespace HostelManagementSystem.Application.Users;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, bool>
{
     private readonly IUserRepository _userRepo;

    public UpdateUserHandler(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }
        
         public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepo.GetByIdAsync(request.Id);
            if (user == null) return false;

            user.Name = request.Name;
            user.Email = request.Email;
            user.Role = Enum.Parse<UserRole>(request.Role, true);

            await _userRepo.UpdateAsync(user);
            await _userRepo.SaveChangesAsync();
            return true;
        }
}