using MediatR;
using HostelManagementSystem.Domain.Entities;

namespace HostelManagementSystem.Application.Rooms;


  public record UpdateRoomCommand(
        int Id,
        RoomType Type,
        int Capacity,
        RoomStatus Status,
        string Number = null!,
        string ColorCode = "#D3D3D3"
    ) : IRequest<bool>;