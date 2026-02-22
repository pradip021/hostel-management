using System;
namespace HostelManagementSystem.Application.DTOs;

public class ComplaintDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int? RoomId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; } 
    public string Status { get; set; } = null!;

    public DateTime CreatedDate{ get; set; }
    public DateTime? ResolvedDate{ get; set; }
}