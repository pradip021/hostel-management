using MediatR;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.Interfaces;
namespace HostelManagementSystem.Application.Rooms;


public class CreateRoomHandler : IRequestHandler<CreateRoomCommand, int>
{
     private readonly IRoomRepository _roomRepo;

        public CreateRoomHandler(IRoomRepository roomRepo)
        {
            _roomRepo = roomRepo;
        }
        public async Task<int> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            var room = new Room
            {
                Number = request.Number,
                Type = request.Type,
                Capacity = request.Capacity,
                Status = RoomStatus.Vacant,
                ColorCode = "#D3D3D3"
            };

            await _roomRepo.AddAsync(room);
            await _roomRepo.SaveChangesAsync();
            return room.Id;
        }
}