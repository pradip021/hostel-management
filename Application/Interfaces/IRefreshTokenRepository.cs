using HostelManagementSystem.Domain.Entities;

namespace HostelManagementSystem.Application.Interfaces;


public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token);
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
    Task<List<RefreshToken>> GetByUserIdAsync(int userId);
    Task UpdateAsync(RefreshToken token);
    Task SaveChangesAsync();
}