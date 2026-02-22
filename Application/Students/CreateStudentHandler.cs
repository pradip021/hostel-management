using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Application.DTOs;
using HostelManagementSystem.Application.Interfaces;

namespace HostelManagementSystem.Application.Students;

public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, StudentDto>
{
    private readonly IStudentRepository _studentRepo;
    private readonly IRoomRepository _roomRepo;
    private readonly IMapper _mapper;

    public CreateStudentHandler(IStudentRepository studentRepo, IRoomRepository roomRepo, IMapper mapper)
    {
        _studentRepo = studentRepo;
        _roomRepo = roomRepo;
        _mapper = mapper;
    }

    public async Task<StudentDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ValidationException("Name is required.");
        }

        Room? room = null;
        if (request.RoomId.HasValue)
        {
            room = await _roomRepo.GetRoomWithOccupantsAsync(request.RoomId.Value);
            if (room == null)
            {
                throw new ValidationException($"Room with Id {request.RoomId.Value} does not exist.");
            }

            var currentOccupants = room.Occupants?.Count ?? 0;
            if (currentOccupants >= room.Capacity)
            {
                throw new ValidationException("Room is already fully occupied.");
            }
        }

        var student = new Student
        {
            Name = request.Name.Trim(),
            EnrollmentNumber = !string.IsNullOrWhiteSpace(request.EnrollmentNumber)
                ? request.EnrollmentNumber
                : GenerateEnrollmentNumber(),
            RoomId = room?.Id
        };

        await _studentRepo.AddAsync(student);

        if (room != null)
        {
            room.Occupants ??= new List<Student>();
            room.Occupants.Add(student);

            room.Status = CalculateStatus(room.Occupants.Count, room.Capacity);
            room.ColorCode = GetColorForStatus(room.Status);

            await _roomRepo.UpdateAsync(room);
            await _roomRepo.SaveChangesAsync();
        }
        else
        {
            await _studentRepo.SaveChangesAsync();
        }

        return _mapper.Map<StudentDto>(student);
    }

    private static RoomStatus CalculateStatus(int occupantCount, int capacity)
    {
        if (occupantCount <= 0) return RoomStatus.Vacant;
        if (occupantCount < capacity) return RoomStatus.PartiallyOccupied;
        return RoomStatus.FullyOccupied;
    }

    private static string GetColorForStatus(RoomStatus status) =>
        status switch
        {
            RoomStatus.Vacant => "#D3D3D3",
            RoomStatus.PartiallyOccupied => "#FFFFE0",
            RoomStatus.FullyOccupied => "#800080",
            _ => "#D3D3D3"
        };

    private static string GenerateEnrollmentNumber()
    {
        var random = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        return $"ENR{DateTime.UtcNow:yyMMdd}{random}";
    }
}
