using MediatR;
using HostelManagementSystem.Application.Interfaces;
using HostelManagementSystem.Domain.Entities;


namespace HostelManagementSystem.Application.Rooms;


public class UpdateRoomHandler : IRequestHandler<UpdateRoomCommand, bool>
{
  private readonly IRoomRepository _roomRepo;

    public UpdateRoomHandler(IRoomRepository roomRepo)
    {
        _roomRepo = roomRepo;
    }   
         public async Task<bool> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
        {
            var room = await _roomRepo.GetByIdAsync(request.Id);
            if (room == null) return false;

            room.Number = request.Number;
            room.Type = request.Type;
            room.Capacity = request.Capacity;
            room.Status = request.Status;
            room.ColorCode = request.ColorCode;

            await _roomRepo.UpdateAsync(room);
            await _roomRepo.SaveChangesAsync();
            return true;
        }
}