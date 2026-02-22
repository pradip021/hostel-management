namespace HostelManagementSystem.Domain.Entities;

/*
*Types of rooms 
*   @Single
*   @AC
*   @Sharing
*/

public enum RoomType
{
    Single = 0,
    AC = 1,
    Sharing = 2
}
/*
*Types of Occupancy Status 
*   @Vacant 
*   @Partially Occupied
*   @FullyOccupied
*/

public enum RoomStatus
{
    Vacant = 0,
    PartiallyOccupied= 1,
    FullyOccupied = 2
}

/*
* Room With capacity and occupants
*    
*    
*    
*/
public class Room
{
    public int Id { get; set; }
    // Unique room number, like "101"
    public string Number { get; set; } = null!;
     // Enum: Single / AC / Sharing
    public RoomType Type { get; set; }  
    
    // Max number of students that can stay
    public int Capacity { get; set; }
    // Collection of students currently living in this room
    public List<Student> Occupants { get; set; } = new();
    // Status (Vacant ,PartiallyOccupied ,FullyOccupied)
    public RoomStatus Status { get; set; }
    // Color romms for status
    public string ColorCode { get; set; }= "#D3D3D3";
}