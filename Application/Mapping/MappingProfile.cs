using AutoMapper;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.DTOs;


namespace HostelManagementSystem.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<Room, RoomDto>()
        .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.ToString()))
        .ForMember(d => d.Status, o => o.MapFrom(s => CalculateStatusString(s)))
        .ForMember(d => d.Occupants, o => o.MapFrom(s => s.Occupants))
        .ForMember(d => d.OccupiedCount, o => o.MapFrom(s => s.Occupants != null ? s.Occupants.Count : 0));
        CreateMap<User, UserDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));

        CreateMap<Complaint, ComplaintDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
    }
}

    private static string CalculateStatusString(Room room)
    {
        var count = room.Occupants?.Count ?? 0;
        if (count <= 0) return RoomStatus.Vacant.ToString();
        if (count < room.Capacity) return RoomStatus.PartiallyOccupied.ToString();
        return RoomStatus.FullyOccupied.ToString();
    }