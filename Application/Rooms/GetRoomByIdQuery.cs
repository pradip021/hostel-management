using MediatR;
using HostelManagementSystem.Application.DTOs;


namespace HostelManagementSystem.Application.Rooms;


public record GetRoomByIdQuery(int Id):IRequest<RoomDto?>;