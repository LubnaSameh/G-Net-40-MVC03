using System.ComponentModel.DataAnnotations;
using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.ViewModels;

public class DashboardViewModel
{
    public int MembersCount { get; set; }
    public int TrainersCount { get; set; }
    public int ActivePlansCount { get; set; }
    public int UpcomingSessionsCount { get; set; }
    public int ActiveMembershipsCount { get; set; }
    public int BookingsCount { get; set; }
}

public abstract class GymUserFormViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50)]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(100)]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Invalid phone number")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);

    [Range(1, int.MaxValue, ErrorMessage = "Gender is required")]
    public Gender Gender { get; set; }

    [Required(ErrorMessage = "Building number is required")]
    [Display(Name = "Building Number")]
    [RegularExpression(@"^[1-9]\d{0,9}$", ErrorMessage = "Building number must be greater than 0")]
    public string BuildingNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Street is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 characters")]
    [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
    public string City { get; set; } = string.Empty;
}

public class MemberFormViewModel : GymUserFormViewModel
{
    public int Id { get; set; }

    [StringLength(250)]
    public string? Photo { get; set; }

    [Range(0.1, 300, ErrorMessage = "Height must be greater than 0")]
    public decimal Height { get; set; }

    [Range(0.1, 500, ErrorMessage = "Weight must be greater than 0")]
    public decimal Weight { get; set; }

    [Required(ErrorMessage = "Blood type is required")]
    [StringLength(3, ErrorMessage = "Blood type must be 3 characters or less")]
    public string BloodType { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Note { get; set; }
}

public class TrainerFormViewModel : GymUserFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Specialty is required")]
    public TrainerSpecialty Specialties { get; set; }
}

public class PlanViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}

public class UpdatePlanViewModel
{
    public int Id { get; set; }

    [Display(Name = "Plan Name")]
    [Required, StringLength(50)]
    public string PlanName { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Range(1, 99999999)]
    public decimal Price { get; set; }
}

public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public TrainerSpecialty Specialties { get; set; }
    public DateTime HireDate { get; set; }
}

public class CreateTrainerViewModel : GymUserFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Specialty is required")]
    public TrainerSpecialty Specialties { get; set; }
}

public class TrainerToUpdateViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Invalid phone number")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Building number is required")]
    [Display(Name = "Building Number")]
    [RegularExpression(@"^[1-9]\d{0,9}$", ErrorMessage = "Building number must be greater than 0")]
    public string BuildingNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Street is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 characters")]
    [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces")]
    public string Street { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Specialty is required")]
    public TrainerSpecialty Specialties { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Range(1, int.MaxValue)]
    public Gender Gender { get; set; }
}

public class SessionFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 25)]
    public int Capacity { get; set; } = 10;

    [Required]
    public DateTime StartDate { get; set; } = DateTime.Now.AddDays(1);

    [Required]
    public DateTime EndDate { get; set; } = DateTime.Now.AddDays(1).AddHours(1);

    [Required]
    public int TrainerId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}

public class MembershipCreateViewModel
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int PlanId { get; set; }
}

public class BookingCreateViewModel
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int SessionId { get; set; }
}

public class MemberSessionIndexViewModel
{
    public IEnumerable<Session> UpcomingSessions { get; set; } = Array.Empty<Session>();
    public IEnumerable<Session> OngoingSessions { get; set; } = Array.Empty<Session>();
    public IEnumerable<Booking> Bookings { get; set; } = Array.Empty<Booking>();
}

public class SessionMembersViewModel
{
    public Session Session { get; set; } = new();
    public IEnumerable<Booking> Bookings { get; set; } = Array.Empty<Booking>();
    public bool CanMarkAttendance { get; set; }
}

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class SelectListData
{
    public IEnumerable<SelectListItem> Members { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Plans { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Sessions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Trainers { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Categories { get; set; } = Array.Empty<SelectListItem>();
}
