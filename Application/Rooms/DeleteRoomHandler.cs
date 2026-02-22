using MediatR;
using HostelManagementSystem.Application.Interfaces;


namespace HostelManagementSystem.Application.Rooms;


    public class DeleteRoomHandler : IRequestHandler<DeleteRoomCommand, bool>
{
      private readonly IRoomRepository _roomRepo;

    public DeleteRoomHandler(IRoomRepository roomRepo)
    {
        _roomRepo = roomRepo;
    }
        
         public async Task<bool> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
        {
            var room = await _roomRepo.GetByIdAsync(request.Id);
            if (room == null) return false;

            await _roomRepo.DeleteAsync(room);
            await _roomRepo.SaveChangesAsync();
            return true;
        }
}