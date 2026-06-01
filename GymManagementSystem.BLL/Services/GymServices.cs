using AutoMapper;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories;
using GymManagementSystem.BLL.DTOs;

using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services;

public record OperationResult(bool Succeeded, string Message)
{
    public static OperationResult Ok(string message) => new(true, message);
    public static OperationResult Fail(string message) => new(false, message);
}

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}

public interface ISelectListService
{
    Task<SelectListDataDto> GetAsync();
}

public interface IMemberService
{
    Task<List<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<MemberFormDto?> GetFormAsync(int id);
    Task<OperationResult> CreateAsync(MemberFormDto model);
    Task<OperationResult> UpdateAsync(MemberFormDto model);
    Task<OperationResult> DeleteAsync(int id);
}

public interface ITrainerService
{
    Task<List<Trainer>> GetAllAsync();
    Task<Trainer?> GetByIdAsync(int id);
    Task<TrainerFormDto?> GetFormAsync(int id);
    Task<OperationResult> CreateAsync(TrainerFormDto model);
    Task<OperationResult> UpdateAsync(TrainerFormDto model);
    Task<OperationResult> DeleteAsync(int id);
}

public interface IPlanService
{
    Task<List<Plan>> GetAllAsync();
    Task<Plan?> GetByIdAsync(int id);
    Task<PlanEditDto?> GetEditAsync(int id);
    Task<OperationResult> UpdateAsync(PlanEditDto model);
    Task<OperationResult> ToggleActiveAsync(int id);
}

public interface ISessionService
{
    Task<List<Session>> GetAllAsync();
    Task<Session?> GetByIdAsync(int id);
    Task<SessionFormDto?> GetFormAsync(int id);
    Task<List<Session>> GetUpcomingAsync();
    Task<List<Session>> GetOngoingAsync();
    Task<OperationResult> CreateAsync(SessionFormDto model);
    Task<OperationResult> UpdateAsync(SessionFormDto model);
    Task<OperationResult> DeleteAsync(int id);
}

public interface IMembershipService
{
    Task<List<Membership>> GetAllAsync();
    Task<OperationResult> CreateAsync(MembershipCreateDto model);
    Task<OperationResult> CancelAsync(int id);
}

public interface IBookingService
{
    Task<List<Booking>> GetAllAsync();
    Task<List<Booking>> GetSessionBookingsAsync(int sessionId);
    Task<OperationResult> CreateAsync(BookingCreateDto model);
    Task<OperationResult> CancelAsync(int id);
    Task<OperationResult> MarkAttendanceAsync(int id);
}

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;

    public DashboardService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var now = DateTime.Now;
        return new DashboardDto
        {
            MembersCount = await _uow.Members.Query().CountAsync(),
            TrainersCount = await _uow.Trainers.Query().CountAsync(),
            ActivePlansCount = await _uow.Plans.Query().CountAsync(x => x.IsActive),
            UpcomingSessionsCount = await _uow.Sessions.Query().CountAsync(x => x.StartDate > now),
            ActiveMembershipsCount = await _uow.Memberships.Query().CountAsync(x => x.EndDate > now),
            BookingsCount = await _uow.Bookings.Query().CountAsync()
        };
    }
}

public class SelectListService : ISelectListService
{
    private readonly IUnitOfWork _uow;

    public SelectListService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<SelectListDataDto> GetAsync()
    {
        var now = DateTime.Now;
        return new SelectListDataDto
        {
            Members = await _uow.Members.Query()
                .OrderBy(x => x.Name)
                .Select(x => new SelectItemDto(x.Name, x.Id.ToString()))
                .ToListAsync(),
            Plans = await _uow.Plans.Query()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new SelectItemDto($"{x.Name} ({x.DurationDays} days)", x.Id.ToString()))
                .ToListAsync(),
            Sessions = await _uow.Sessions.Query()
                .Where(x => x.StartDate > now)
                .OrderBy(x => x.StartDate)
                .Select(x => new SelectItemDto($"{x.Description} - {x.StartDate:g}", x.Id.ToString()))
                .ToListAsync(),
            Trainers = await _uow.Trainers.Query()
                .OrderBy(x => x.Name)
                .Select(x => new SelectItemDto(x.Name, x.Id.ToString()))
                .ToListAsync(),
            Categories = await _uow.Categories.Query()
                .OrderBy(x => x.CategoryName)
                .Select(x => new SelectItemDto(x.CategoryName, x.Id.ToString()))
                .ToListAsync()
        };
    }
}

public class MemberService : IMemberService
{
    private readonly IUnitOfWork _uow;

    public MemberService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<List<Member>> GetAllAsync() =>
        _uow.Members.Query()
            .Include(x => x.HealthRecord)
            .OrderBy(x => x.Name)
            .ToListAsync();

    public Task<Member?> GetByIdAsync(int id) =>
        _uow.Members.Query()
            .Include(x => x.HealthRecord)
            .Include(x => x.Memberships).ThenInclude(x => x.Plan)
            .Include(x => x.Bookings).ThenInclude(x => x.Session)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MemberFormDto?> GetFormAsync(int id)
    {
        var member = await GetByIdAsync(id);
        if (member is null)
        {
            return null;
        }

        return new MemberFormDto
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            BuildingNumber = member.Address.BuildingNumber,
            Street = member.Address.Street,
            City = member.Address.City,
            Photo = member.Photo,
            Height = member.HealthRecord.Height,
            Weight = member.HealthRecord.Weight,
            BloodType = member.HealthRecord.BloodType,
            Note = member.HealthRecord.Note
        };
    }

    public async Task<OperationResult> CreateAsync(MemberFormDto model)
    {
        var duplicate = await _uow.Members.Query()
            .AnyAsync(x => x.Email == model.Email || x.Phone == model.Phone);
        if (duplicate)
        {
            return OperationResult.Fail("Email or phone already exists for another member.");
        }

        var member = new Member();
        Apply(model, member);
        member.JoinDate = DateTime.Now;
        member.HealthRecord.LastUpdate = DateTime.Now;
        await _uow.Members.AddAsync(member);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Member created successfully.");
    }

    public async Task<OperationResult> UpdateAsync(MemberFormDto model)
    {
        var member = await _uow.Members.Query()
            .Include(x => x.HealthRecord)
            .FirstOrDefaultAsync(x => x.Id == model.Id);
        if (member is null)
        {
            return OperationResult.Fail("Member was not found.");
        }

        var duplicate = await _uow.Members.Query()
            .AnyAsync(x => x.Id != model.Id && (x.Email == model.Email || x.Phone == model.Phone));
        if (duplicate)
        {
            return OperationResult.Fail("Email or phone already exists for another member.");
        }

        Apply(model, member);
        member.HealthRecord.LastUpdate = DateTime.Now;
        await _uow.CompleteAsync();
        return OperationResult.Ok("Member updated successfully.");
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var member = await _uow.Members.Query()
            .Include(x => x.Bookings).ThenInclude(x => x.Session)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (member is null)
        {
            return OperationResult.Fail("Member was not found.");
        }

        if (member.Bookings.Any(x => x.Session != null && x.Session.EndDate > DateTime.Now))
        {
            return OperationResult.Fail("Cannot delete a member with active or future bookings.");
        }

        _uow.Members.Remove(member);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Member deleted successfully.");
    }

    private static void Apply(MemberFormDto model, Member member)
    {
        member.Name = model.Name;
        member.Email = model.Email;
        member.Phone = model.Phone;
        member.DateOfBirth = model.DateOfBirth;
        member.Gender = model.Gender;
        member.Photo = model.Photo;
        member.Address = new Address
        {
            BuildingNumber = model.BuildingNumber,
            Street = model.Street,
            City = model.City
        };
        member.HealthRecord ??= new HealthRecord();
        member.HealthRecord.Height = model.Height;
        member.HealthRecord.Weight = model.Weight;
        member.HealthRecord.BloodType = model.BloodType;
        member.HealthRecord.Note = model.Note;
    }
}

public class TrainerService : ITrainerService
{
    private readonly IUnitOfWork _uow;

    public TrainerService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<List<Trainer>> GetAllAsync() =>
        _uow.Trainers.Query().OrderBy(x => x.Name).ToListAsync();

    public Task<Trainer?> GetByIdAsync(int id) =>
        _uow.Trainers.Query()
            .Include(x => x.Sessions)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<TrainerFormDto?> GetFormAsync(int id)
    {
        var trainer = await GetByIdAsync(id);
        if (trainer is null)
        {
            return null;
        }

        return new TrainerFormDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            DateOfBirth = trainer.DateOfBirth,
            Gender = trainer.Gender,
            BuildingNumber = trainer.Address.BuildingNumber,
            Street = trainer.Address.Street,
            City = trainer.Address.City,
            Specialties = trainer.Specialties
        };
    }

    public async Task<OperationResult> CreateAsync(TrainerFormDto model)
    {
        var duplicate = await _uow.Trainers.Query()
            .AnyAsync(x => x.Email == model.Email || x.Phone == model.Phone);
        if (duplicate)
        {
            return OperationResult.Fail("Email or phone already exists for another trainer.");
        }

        var trainer = new Trainer();
        Apply(model, trainer);
        trainer.HireDate = DateTime.Now;
        await _uow.Trainers.AddAsync(trainer);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Trainer created successfully.");
    }

    public async Task<OperationResult> UpdateAsync(TrainerFormDto model)
    {
        var trainer = await _uow.Trainers.GetByIdAsync(model.Id);
        if (trainer is null)
        {
            return OperationResult.Fail("Trainer was not found.");
        }

        var duplicate = await _uow.Trainers.Query()
            .AnyAsync(x => x.Id != model.Id && (x.Email == model.Email || x.Phone == model.Phone));
        if (duplicate)
        {
            return OperationResult.Fail("Email or phone already exists for another trainer.");
        }

        Apply(model, trainer);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Trainer updated successfully.");
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var trainer = await GetByIdAsync(id);
        if (trainer is null)
        {
            return OperationResult.Fail("Trainer was not found.");
        }

        if (trainer.Sessions.Any(x => x.StartDate > DateTime.Now))
        {
            return OperationResult.Fail("Cannot delete a trainer with future sessions.");
        }

        _uow.Trainers.Remove(trainer);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Trainer deleted successfully.");
    }

    private static void Apply(TrainerFormDto model, Trainer trainer)
    {
        trainer.Name = model.Name;
        trainer.Email = model.Email;
        trainer.Phone = model.Phone;
        trainer.DateOfBirth = model.DateOfBirth;
        trainer.Gender = model.Gender;
        trainer.Specialties = model.Specialties;
        trainer.Address = new Address
        {
            BuildingNumber = model.BuildingNumber,
            Street = model.Street,
            City = model.City
        };
    }
}

public class PlanService : IPlanService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PlanService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public Task<List<Plan>> GetAllAsync() =>
        _uow.Plans.Query().OrderBy(x => x.Name).ToListAsync();

    public Task<Plan?> GetByIdAsync(int id) =>
        _uow.Plans.Query()
            .Include(x => x.Memberships)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PlanEditDto?> GetEditAsync(int id)
    {
        var plan = await _uow.Plans.GetByIdAsync(id);
        if (plan is null)
        {
            return null;
        }

        return _mapper.Map<PlanEditDto>(plan);
    }

    public async Task<OperationResult> UpdateAsync(PlanEditDto model)
    {
        var plan = await GetByIdAsync(model.Id);
        if (plan is null)
        {
            return OperationResult.Fail("Plan was not found.");
        }

        if (plan.Memberships.Any(x => x.EndDate > DateTime.Now))
        {
            return OperationResult.Fail("Cannot update a plan that has active memberships.");
        }

        _mapper.Map(model, plan);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Plan updated successfully.");
    }

    public async Task<OperationResult> ToggleActiveAsync(int id)
    {
        var plan = await GetByIdAsync(id);
        if (plan is null)
        {
            return OperationResult.Fail("Plan was not found.");
        }

        if (plan.Memberships.Any(x => x.EndDate > DateTime.Now))
        {
            return OperationResult.Fail("Cannot activate/deactivate a plan that has active memberships.");
        }

        plan.IsActive = !plan.IsActive;
        await _uow.CompleteAsync();
        return OperationResult.Ok(plan.IsActive ? "Plan activated." : "Plan deactivated.");
    }
}

public class SessionService : ISessionService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public SessionService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public Task<List<Session>> GetAllAsync() =>
        BaseQuery().OrderBy(x => x.StartDate).ToListAsync();

    public Task<Session?> GetByIdAsync(int id) =>
        BaseQuery()
            .Include(x => x.Bookings).ThenInclude(x => x.Member)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<SessionFormDto?> GetFormAsync(int id)
    {
        var session = await _uow.Sessions.GetByIdAsync(id);
        if (session is null)
        {
            return null;
        }

        return _mapper.Map<SessionFormDto>(session);
    }

    public Task<List<Session>> GetUpcomingAsync()
    {
        var now = DateTime.Now;
        return BaseQuery().Where(x => x.StartDate > now).OrderBy(x => x.StartDate).ToListAsync();
    }

    public Task<List<Session>> GetOngoingAsync()
    {
        var now = DateTime.Now;
        return BaseQuery().Where(x => x.StartDate <= now && x.EndDate >= now).OrderBy(x => x.StartDate).ToListAsync();
    }

    public async Task<OperationResult> CreateAsync(SessionFormDto model)
    {
        var validation = await ValidateAsync(model);
        if (!validation.Succeeded)
        {
            return validation;
        }

        var session = _mapper.Map<Session>(model);
        await _uow.Sessions.AddAsync(session);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Session created successfully.");
    }

    public async Task<OperationResult> UpdateAsync(SessionFormDto model)
    {
        var session = await _uow.Sessions.GetByIdAsync(model.Id);
        if (session is null)
        {
            return OperationResult.Fail("Session was not found.");
        }

        var validation = await ValidateAsync(model);
        if (!validation.Succeeded)
        {
            return validation;
        }

        _mapper.Map(model, session);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Session updated successfully.");
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var session = await _uow.Sessions.GetByIdAsync(id);
        if (session is null)
        {
            return OperationResult.Fail("Session was not found.");
        }

        if (session.StartDate > DateTime.Now)
        {
            return OperationResult.Fail("Cannot delete sessions with future dates.");
        }

        _uow.Sessions.Remove(session);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Session deleted successfully.");
    }

    private IQueryable<Session> BaseQuery() =>
        _uow.Sessions.Query()
            .Include(x => x.Trainer)
            .Include(x => x.Category)
            .Include(x => x.Bookings);

    private async Task<OperationResult> ValidateAsync(SessionFormDto model)
    {
        if (model.EndDate <= model.StartDate)
        {
            return OperationResult.Fail("End date must be after start date.");
        }

        if (model.Capacity is < 1 or > 25)
        {
            return OperationResult.Fail("Capacity must be between 1 and 25.");
        }

        if (!await _uow.Trainers.Query().AnyAsync(x => x.Id == model.TrainerId))
        {
            return OperationResult.Fail("A valid trainer must be assigned.");
        }

        if (!await _uow.Categories.Query().AnyAsync(x => x.Id == model.CategoryId))
        {
            return OperationResult.Fail("A valid category must be assigned.");
        }

        return OperationResult.Ok("Valid session.");
    }

}

public class MembershipService : IMembershipService
{
    private readonly IUnitOfWork _uow;

    public MembershipService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<List<Membership>> GetAllAsync() =>
        _uow.Memberships.Query()
            .Include(x => x.Member)
            .Include(x => x.Plan)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync();

    public async Task<OperationResult> CreateAsync(MembershipCreateDto model)
    {
        var memberExists = await _uow.Members.Query().AnyAsync(x => x.Id == model.MemberId);
        if (!memberExists)
        {
            return OperationResult.Fail("Member does not exist.");
        }

        var plan = await _uow.Plans.GetByIdAsync(model.PlanId);
        if (plan is null)
        {
            return OperationResult.Fail("Plan does not exist.");
        }

        if (!plan.IsActive)
        {
            return OperationResult.Fail("Only active plans can be assigned.");
        }

        var hasActiveMembership = await _uow.Memberships.Query()
            .AnyAsync(x => x.MemberId == model.MemberId && x.EndDate > DateTime.Now);
        if (hasActiveMembership)
        {
            return OperationResult.Fail("Member already has an active membership.");
        }

        var startDate = DateTime.Now;
        await _uow.Memberships.AddAsync(new Membership
        {
            MemberId = model.MemberId,
            PlanId = model.PlanId,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationDays)
        });
        await _uow.CompleteAsync();
        return OperationResult.Ok("Membership created successfully.");
    }

    public async Task<OperationResult> CancelAsync(int id)
    {
        var membership = await _uow.Memberships.GetByIdAsync(id);
        if (membership is null)
        {
            return OperationResult.Fail("Membership was not found.");
        }

        if (membership.EndDate <= DateTime.Now)
        {
            return OperationResult.Fail("Only active memberships can be cancelled.");
        }

        _uow.Memberships.Remove(membership);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Membership cancelled successfully.");
    }
}

public class BookingService : IBookingService
{
    private readonly IUnitOfWork _uow;

    public BookingService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<List<Booking>> GetAllAsync() =>
        _uow.Bookings.Query()
            .Include(x => x.Member)
            .Include(x => x.Session).ThenInclude(x => x!.Trainer)
            .Include(x => x.Session).ThenInclude(x => x!.Category)
            .OrderByDescending(x => x.BookingDate)
            .ToListAsync();

    public Task<List<Booking>> GetSessionBookingsAsync(int sessionId) =>
        _uow.Bookings.Query()
            .Include(x => x.Member)
            .Include(x => x.Session)
            .Where(x => x.SessionId == sessionId)
            .OrderBy(x => x.Member!.Name)
            .ToListAsync();

    public async Task<OperationResult> CreateAsync(BookingCreateDto model)
    {
        var memberExists = await _uow.Members.Query().AnyAsync(x => x.Id == model.MemberId);
        if (!memberExists)
        {
            return OperationResult.Fail("Member does not exist.");
        }

        var session = await _uow.Sessions.Query()
            .Include(x => x.Bookings)
            .FirstOrDefaultAsync(x => x.Id == model.SessionId);
        if (session is null)
        {
            return OperationResult.Fail("Session does not exist.");
        }

        var now = DateTime.Now;
        if (session.StartDate <= now)
        {
            return OperationResult.Fail("Only future sessions can be booked.");
        }

        var hasActiveMembership = await _uow.Memberships.Query()
            .AnyAsync(x => x.MemberId == model.MemberId && x.EndDate > now);
        if (!hasActiveMembership)
        {
            return OperationResult.Fail("Member must have an active membership to book sessions.");
        }

        if (await _uow.Bookings.Query().AnyAsync(x => x.MemberId == model.MemberId && x.SessionId == model.SessionId))
        {
            return OperationResult.Fail("Member cannot book the same session twice.");
        }

        if (session.Bookings.Count >= session.Capacity)
        {
            return OperationResult.Fail("Session capacity is full.");
        }

        await _uow.Bookings.AddAsync(new Booking
        {
            MemberId = model.MemberId,
            SessionId = model.SessionId,
            BookingDate = now,
            IsAttended = false
        });
        await _uow.CompleteAsync();
        return OperationResult.Ok("Session booked successfully.");
    }

    public async Task<OperationResult> CancelAsync(int id)
    {
        var booking = await _uow.Bookings.Query()
            .Include(x => x.Session)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (booking is null || booking.Session is null)
        {
            return OperationResult.Fail("Booking or session does not exist.");
        }

        if (booking.Session.StartDate <= DateTime.Now)
        {
            return OperationResult.Fail("Only future bookings can be cancelled.");
        }

        _uow.Bookings.Remove(booking);
        await _uow.CompleteAsync();
        return OperationResult.Ok("Booking cancelled successfully.");
    }

    public async Task<OperationResult> MarkAttendanceAsync(int id)
    {
        var booking = await _uow.Bookings.Query()
            .Include(x => x.Session)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (booking is null || booking.Session is null)
        {
            return OperationResult.Fail("Booking or session does not exist.");
        }

        var now = DateTime.Now;
        if (booking.Session.StartDate > now || booking.Session.EndDate < now)
        {
            return OperationResult.Fail("Attendance can only be marked for ongoing sessions.");
        }

        booking.IsAttended = true;
        await _uow.CompleteAsync();
        return OperationResult.Ok("Attendance marked successfully.");
    }
}

