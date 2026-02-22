namespace HostelManagementSystem.Domain.Entities;



/*
*       @Id
*       @UserId
*       @User
*       @TokenHash
*       @Expires
*       @Created
*       @Revoked
*       @IsActive
*/
public class RefreshToken
{


    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string TokenHash { get; set; } = null!;
    public DateTime Expires { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime? Revoked { get; set; }
    public bool IsActive => Revoked == null && DateTime.UtcNow < Expires;
}