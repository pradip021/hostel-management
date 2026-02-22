using MediatR;
using AutoMapper;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HostelManagementSystem.Application.Rooms;

public class GetAllRoomsHandler : IRequestHandler<GetAllRoomsQuery, List<RoomDto>>
{
       private readonly IRoomRepository _roomRepo;
    private readonly IMapper _mapper;

    public GetAllRoomsHandler(IRoomRepository roomRepo, IMapper mapper)
    {
        _roomRepo = roomRepo;
        _mapper = mapper;
    }
    public async Task<List<RoomDto>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
    {
        var rooms = await _roomRepo.GetAllAsync();
        return _mapper.Map<List<RoomDto>>(rooms);
    }
}