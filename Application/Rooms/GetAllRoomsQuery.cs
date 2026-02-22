using MediatR;
using HostelManagementSystem.Application.DTOs;
using System.Collections.Generic;

namespace HostelManagementSystem.Application.Rooms;



public record GetAllRoomsQuery():IRequest<List<RoomDto>>;