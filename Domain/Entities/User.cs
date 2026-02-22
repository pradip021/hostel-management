namespace HostelManagementSystem.Domain.Entities;

/*
* UserRole
* @Admin=0,
* @Trainer=1,
* @Studnet=2,
*
*Admin → Full access
*Trainer → View & monitor
*Student → Self-service (complaints, own info)
*/
public enum UserRole
{
    Admin = 0,
    Trainer = 1,
    Student = 2
}



/*
* Represents an User
* @Id
* @Name
* @Email
* @PassswordHash
* @public Role
*/

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public UserRole Role { get; set; } 
}