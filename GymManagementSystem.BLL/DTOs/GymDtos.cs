using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.BLL.DTOs;

public class DashboardDto
{
    public int MembersCount { get; set; }
    public int TrainersCount { get; set; }
    public int ActivePlansCount { get; set; }
    public int UpcomingSessionsCount { get; set; }
    public int ActiveMembershipsCount { get; set; }
    public int BookingsCount { get; set; }
}

public abstract class GymUserFormDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string BuildingNumber { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

public class MemberFormDto : GymUserFormDto
{
    public int Id { get; set; }
    public string? Photo { get; set; }
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string BloodType { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public class TrainerFormDto : GymUserFormDto
{
    public int Id { get; set; }
    public TrainerSpecialty Specialties { get; set; }
}

public class PlanEditDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
}

public class SessionFormDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; } = 10;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TrainerId { get; set; }
    public int CategoryId { get; set; }
}

public class MembershipCreateDto
{
    public int MemberId { get; set; }
    public int PlanId { get; set; }
}

public class BookingCreateDto
{
    public int MemberId { get; set; }
    public int SessionId { get; set; }
}

public class SelectItemDto
{
    public SelectItemDto()
    {
    }

    public SelectItemDto(string text, string value)
    {
        Text = text;
        Value = value;
    }

    public string Text { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class SelectListDataDto
{
    public IEnumerable<SelectItemDto> Members { get; set; } = Array.Empty<SelectItemDto>();
    public IEnumerable<SelectItemDto> Plans { get; set; } = Array.Empty<SelectItemDto>();
    public IEnumerable<SelectItemDto> Sessions { get; set; } = Array.Empty<SelectItemDto>();
    public IEnumerable<SelectItemDto> Trainers { get; set; } = Array.Empty<SelectItemDto>();
    public IEnumerable<SelectItemDto> Categories { get; set; } = Array.Empty<SelectItemDto>();
}
