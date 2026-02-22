using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Infrastructure.Repositories;


public class GenericRepository<T>:IGenericRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();

    }

    public virtual async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();
    public virtual async Task<T?> GetByIdAsync(int id ) => await _dbSet.FindAsync(id);
    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
    public async Task UpdateAsync(T entity)  { _dbSet.Update(entity);}
    public async Task DeleteAsync(T entity) { _dbSet.Remove(entity);}
    public async Task SaveChangesAsync()=> await _context.SaveChangesAsync();
 
}