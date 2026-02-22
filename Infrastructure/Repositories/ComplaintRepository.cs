using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Infrastructure.Repositories;

public class ComplaintRepository : GenericRepository<Complaint>, IComplaintRepository
{
    public ComplaintRepository(AppDbContext context) : base(context) { }
}
