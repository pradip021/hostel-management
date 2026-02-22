using MediatR;
using HostelManagementSystem.Application.Interfaces;
using HostelManagementSystem.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace HostelManagementSystem.Application.Rooms;

public class AssignStudentHandler : IRequestHandler<AssignStudentCommand, bool>
{
      private readonly IRoomRepository _roomRepo;
    private readonly IStudentRepository _studentRepo;

    public AssignStudentHandler(IRoomRepository roomRepo, IStudentRepository studentRepo)
    {
        _roomRepo = roomRepo;
        _studentRepo = studentRepo;
    }
    public async Task<bool> Handle(AssignStudentCommand request,CancellationToken cancellationToken)
    {
        var room = await _roomRepo.GetByIdAsync(request.RoomId);
        if (room == null) return false;

        var student = await _studentRepo.GetByIdAsync(request.StudentId);
        if (student == null) return false;



        if (student.RoomId == room.Id)
            return false;


        int currentCount = room.Occupants?.Count ?? 0;
        if (currentCount >= room.Capacity)
            return false;
        // if (room.Occupants.Count >= room.Capacity) return false;

        // Assign
        student.RoomId = room.Id;
            room.Occupants ??= new List<Student>();
        room.Occupants.Add(student);


   // Calculate new count and status after adding
    int updatedCount = room.Occupants.Count;
// update room status and color
room.Status = updatedCount == 0 ? RoomStatus.Vacant
        : updatedCount < room.Capacity ? RoomStatus.PartiallyOccupied
        : RoomStatus.FullyOccupied;

        // room.Status = currentCount + 1 == 0 ? RoomStatus.Vacant : currentCount + 1 < room.Capacity
        //                                 ? RoomStatus.PartiallyOccupied
        //                                 : RoomStatus.FullyOccupied;
        // room.Status = room.Occupants.Count == 0 ? RoomStatus.Vacant : room.Occupants.Count < room.Capacity ? RoomStatus.PartiallyOccupied : RoomStatus.FullyOccupied;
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