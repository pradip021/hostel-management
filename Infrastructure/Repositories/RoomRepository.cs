using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace HostelManagementSystem.Infrastructure.Repositories;


public class RoomRepository : GenericRepository<Room>, IRoomRepository
{

      private readonly AppDbContext _context;
    public RoomRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }


   public override async Task<List<Room>> GetAllAsync()
    {
        
         return await _context.Rooms
                .Include(r => r.Occupants)
                .AsNoTracking()
                .ToListAsync();
    }

    public override async Task<Room?> GetByIdAsync(int id)
    {
        return await _context.Rooms
        .Include(r => r.Occupants)
        .FirstOrDefaultAsync(r => r.Id == id);
    }
    
    public  async Task<Room?> GetRoomWithOccupantsAsync(int roomId)
    {
        return await _context.Rooms
            .Include(r => r.Occupants)
            .FirstOrDefaultAsync(r => r.Id == roomId);
    }
}