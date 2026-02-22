namespace HostelManagementSystem.Domain.Entities;


/*
* Student Fields
*   @Id
*   @Name
*   @EnrollmentNumber
*   @RoomId
*   @RoomId
*   @Room
*/


public class Student
{
    public int Id{ get; set; }
    public string Name { get; set; } = null!;
    public string? EnrollmentNumber{ get; set; }
    public int? RoomId{ get; set; }
    public Room? Room{ get; set; }


 
}
