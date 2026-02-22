using MediatR;

namespace HostelManagementSystem.Application.Rooms
{
    public record DeleteRoomCommand(int Id) : IRequest<bool>;
}