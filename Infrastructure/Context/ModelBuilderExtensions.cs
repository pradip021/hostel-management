using Microsoft.EntityFrameworkCore;
using HostelManagementSystem.Domain.Entities;


namespace HostelManagementSystem.Infrastructure.Context;

public static class ModelBuilderExtension
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
         // Users
        //  admin123
        //  trainer123
        //  student123
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Admin", Email = "admin@hostel.local", PasswordHash = "$2a$12$iV1NgsFSR8UYPoOyZvQJ3.6Lpa12k8QExe6A.14ZOh5t6o.7l2gca", Role = UserRole.Admin },
            new User { Id = 2, Name = "Trainer", Email = "trainer@hostel.local", PasswordHash = "$2a$12$4pJZfMzguIwdMCWXJEJY7OMo0V6JfPtxZ8KdVPGnDKTOcwCT4IZg.", Role = UserRole.Trainer },
            new User { Id = 3, Name = "Student", Email = "student1@hostel.local", PasswordHash = "$2a$12$0e5GX5psRGG4dZ9g8iDy1eLpBBE7fwP3S8LS06pO6vhbeRAsvZ6MC", Role = UserRole.Student }
        );

        // Rooms
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Number = "101", Type = RoomType.AC, Capacity = 1, Status = RoomStatus.Vacant, ColorCode = "#E0FFFF" },
            new Room { Id = 2, Number = "102", Type = RoomType.Sharing, Capacity = 2, Status = RoomStatus.PartiallyOccupied, ColorCode = "#FFFFE0" },
            new Room { Id = 3, Number = "103", Type = RoomType.Sharing, Capacity = 2, Status = RoomStatus.FullyOccupied, ColorCode = "#800080" }
        );

        // Students
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "Aman", EnrollmentNumber = "ENR001", RoomId = 1 },
            new Student { Id = 2, Name = "Vikram", EnrollmentNumber = "ENR002", RoomId = 3 }
        );

        // Complaints
        modelBuilder.Entity<Complaint>().HasData(
            new Complaint { Id = 1, StudentId = 1, RoomId = 1, Title = "Light not working", Description = "Bulb fused in room", Status = ComplaintStatus.Open, CreatedDate = new DateTime(2025, 1, 1) }
        );
    }
}