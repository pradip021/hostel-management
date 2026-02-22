using HostelManagementSystem.Domain.Entities;

namespace HostelManagementSystem.Application.Interfaces;

public interface IRoomRepository : IGenericRepository<Room>
{
     Task<Room?> GetRoomWithOccupantsAsync(int roomId);
}