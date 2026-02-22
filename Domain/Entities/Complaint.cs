using System;

namespace HostelManagementSystem.Domain.Entities;


/*
*   Complaint
*   @Open
*   @InProgress
*   @Resolved
*/

public enum ComplaintStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2

}


public class Complaint
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student ? Student{ get; set; }
    public int? RoomId { get; set; }
    public Room ? Room{ get; set; }
    public string Title {get;set;}=null!;
    public string? Description {get;set;}
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Open;
    public DateTime CreatedDate{ get; set; }=DateTime.UtcNow;
    public DateTime? ResolvedDate{ get; set; }

}