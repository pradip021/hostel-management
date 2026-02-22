using Microsoft.EntityFrameworkCore;
// using HostelManagementSystem.Application.Interfaces;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.Interfaces;
namespace HostelManagementSystem.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _db;
    public RefreshTokenRepository(AppDbContext db){ _db = db; }
    public async Task AddAsync(RefreshToken token) => await _db.RefreshTokens.AddAsync(token);
 
    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash) =>
    await _db.RefreshTokens.Include(rt => rt.User).FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

    public async Task<List<RefreshToken>> GetByUserIdAsync(int userId) =>
        await _db.RefreshTokens.Where(rt => rt.UserId == userId).ToListAsync();
    public async Task UpdateAsync(RefreshToken token) => _db.RefreshTokens.Update(token);
    public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
}