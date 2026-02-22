using System.Collections.Generic;

namespace HostelManagementSystem.Application.DTOs;


public class RoomDto
{
    public int Id { get; set; }
    public string Number { get; set; } = null!;
    public string Type { get; set; } = null!;
    public int Capacity { get; set; }
    public string Status { get; set; } = null!;
    public string? ColorCode { get; set; } = null!;
    public int OccupiedCount { get; set; }
    public List<StudentDto>? Occupants { get; set; }

}