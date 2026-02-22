using MediatR;
using HostelManagementSystem.Application.Interfaces;
using HostelManagementSystem.Domain.Entities;
// using Microsoft.EntityFrameworkCore;

namespace HostelManagementSystem.Application.Rooms;


    public class VacateStudentHandler : IRequestHandler<VacateStudentCommand, bool>
{
    private readonly IRoomRepository _roomRepo;
    private readonly IStudentRepository _studentRepo;
    public VacateStudentHandler(IRoomRepository roomRepo, IStudentRepository studentRepo)
    {
        _roomRepo = roomRepo;
        _studentRepo = studentRepo;
    }

   public async Task<bool> Handle(VacateStudentCommand request, CancellationToken cancellationToken)
        {
            // Fetch room with occupants
            var room = await _roomRepo.GetRoomWithOccupantsAsync(request.RoomId);
            if (room == null) return false;

            // Fetch student
            var student = await _studentRepo.GetByIdAsync(request.StudentId);
            if (student == null) return false;

            // Check if student actually belongs to this room
            if (student.RoomId != room.Id)
                return false;

            // Remove student
            student.RoomId = null;
            room.Occupants.RemoveAll(s => s.Id == student.Id);

            // Update room status based on new occupant count
            int newCount = room.Occupants.Count;

            if (newCount == 0)
                room.Status = RoomStatus.Vacant;
            else if (newCount < room.Capacity)
                room.Status = RoomStatus.PartiallyOccupied;
            else
                room.Status = RoomStatus.FullyOccupied;

            // Update color accordingly
            room.ColorCode = room.Status switch
            {
                RoomStatus.Vacant => "#D3D3D3",
                RoomStatus.PartiallyOccupied => "#FFFFE0",
                RoomStatus.FullyOccupied => "#800080",
                _ => "#D3D3D3"
            };

            await _studentRepo.UpdateAsync(student);
            await _roomRepo.UpdateAsync(room);
            await _studentRepo.SaveChangesAsync();
            await _roomRepo.SaveChangesAsync();

            return true;
        }

}