using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DAL.Models;

public enum Gender
{
    Male = 1,
    Female = 2
}

public enum TrainerSpecialty
{
    GeneralFitness = 1,
    Yoga = 2,
    Boxing = 3,
    CrossFit = 4
}

public class Address
{
    public string BuildingNumber { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

public abstract class GymUser
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();
}

public class Member : GymUser
{
    public DateTime JoinDate { get; set; } = DateTime.Now;
    public string? Photo { get; set; }
    public HealthRecord HealthRecord { get; set; } = new();
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class HealthRecord
{
    public int Id { get; set; }
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string BloodType { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime LastUpdate { get; set; } = DateTime.Now;
    public int MemberId { get; set; }
    public Member? Member { get; set; }
}

public class Trainer : GymUser
{
    public TrainerSpecialty Specialties { get; set; }
    public DateTime HireDate { get; set; } = DateTime.Now;
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}

public class Plan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}

public class Category
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}

public class Session
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class Booking
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public int SessionId { get; set; }
    public Session? Session { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.Now;
    public bool IsAttended { get; set; }
}

public class Membership
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public int PlanId { get; set; }
    public Plan? Plan { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime EndDate { get; set; }
    public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
}

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
