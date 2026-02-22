using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Infrastructure.Repositories;

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext context) :base(context){}
}