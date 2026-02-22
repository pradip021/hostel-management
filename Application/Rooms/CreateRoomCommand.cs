using MediatR;
using HostelManagementSystem.Domain.Entities;

namespace HostelManagementSystem.Application.Rooms;

public record CreateRoomCommand(
        string Number,
        RoomType Type,
        int Capacity,
        RoomStatus Status = RoomStatus.Vacant,
        string ColorCode="#D3D3D3"
    ) : IRequest<int>; 