namespace HostelManagementSystem.Application.DTOs;

public class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? EnrollmentNumber { get; set; }
    public int? RoomId { get; set; }
}