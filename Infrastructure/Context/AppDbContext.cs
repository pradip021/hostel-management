 using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Domain.Entities;
using HostelManagementSystem.Infrastructure.Context;
// using Microsoft.Identity.Client;

namespace HostelManagementSystem.Infrastructure;

/*
*
*   AppDbContext
*
*
*/


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }
     public DbSet<User> Users => Set<User>();
     public DbSet<Student> Students => Set<Student>();
     public DbSet<Room> Rooms => Set<Room>();
     public DbSet<Complaint> Complaints => Set<Complaint>();
     public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();


    //  Configure entity relationships and rules
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        #region Entity Configuration
        // User Table
        modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

        // Room -> Student (1-to-many)
        modelBuilder.Entity<Student>()
        .HasOne(s => s.Room)
        .WithMany(r => r.Occupants)
        .HasForeignKey(s => s.RoomId)
        .OnDelete(DeleteBehavior.SetNull);

        //  Complaints -> Stundent (many-to-one)
        modelBuilder.Entity<Complaint>()
        .HasOne(c => c.Student)
        .WithMany()
        .HasForeignKey(c => c.StudentId)
        .OnDelete(DeleteBehavior.Cascade);

        //  Complaint -> Romm (many-to-one optional)
        modelBuilder.Entity<Complaint>()
        .HasOne(c => c.Room)
        .WithMany()
        .HasForeignKey(c => c.RoomId)
        .OnDelete(DeleteBehavior.SetNull);

        //  room Number Required
        modelBuilder.Entity<Room>()
        .Property(r => r.Number)
        .IsRequired();

        // Refresh token
        modelBuilder.Entity<RefreshToken>()
        .HasOne(rt => rt.User)
        .WithMany()
        .HasForeignKey(rt => rt.UserId)
        .OnDelete(DeleteBehavior.Cascade);
        // SeedInitialData(modelBuilder);
        modelBuilder.Seed();
    }
 
    #endregion
}