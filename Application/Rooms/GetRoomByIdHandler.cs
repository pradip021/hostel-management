using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;


namespace HostelManagementSystem.Application.Rooms;

public class GetRoomByIdHandler : IRequestHandler<GetRoomByIdQuery, RoomDto?>
{
    private readonly IRoomRepository _roomRepo;
    private readonly IMapper _mapper;
    public GetRoomByIdHandler(IRoomRepository roomRepo, IMapper mapper)
    {
        _roomRepo = roomRepo;
        _mapper = mapper;
    }

 public async Task<RoomDto?> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
    {
        var room = await _roomRepo.GetByIdAsync(request.Id);
        if (room == null) return null;
        return _mapper.Map<RoomDto>(room);
    }
}