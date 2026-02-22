using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }
}