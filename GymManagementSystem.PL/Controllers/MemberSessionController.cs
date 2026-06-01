using GymManagementSystem.BLL.Services;
using GymManagementSystem.PL.Mapping;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class MemberSessionController : Controller
{
    private readonly ISessionService _sessionService;
    private readonly IBookingService _bookingService;
    private readonly ISelectListService _selectListService;

    public MemberSessionController(
        ISessionService sessionService,
        IBookingService bookingService,
        ISelectListService selectListService)
    {
        _sessionService = sessionService;
        _bookingService = bookingService;
        _selectListService = selectListService;
    }

    public async Task<IActionResult> Index()
    {
        return View(new MemberSessionIndexViewModel
        {
            UpcomingSessions = await _sessionService.GetUpcomingAsync(),
            OngoingSessions = await _sessionService.GetOngoingAsync(),
            Bookings = await _bookingService.GetAllAsync()
        });
    }

    public async Task<IActionResult> Create(int? sessionId = null)
    {
        await SetLookupsAsync();
        return View(new BookingCreateViewModel { SessionId = sessionId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await SetLookupsAsync();
            return View(model);
        }

        var result = await _bookingService.CreateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await SetLookupsAsync();
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> GetMembersForUpcomingSession(int id)
    {
        return await SessionMembers(id, canMarkAttendance: false);
    }

    public async Task<IActionResult> GetMembersForOngoingSessions(int id)
    {
        return await SessionMembers(id, canMarkAttendance: true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _bookingService.CancelAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAttendance(int id, int sessionId)
    {
        var result = await _bookingService.MarkAttendanceAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(GetMembersForOngoingSessions), new { id = sessionId });
    }

    private async Task<IActionResult> SessionMembers(int id, bool canMarkAttendance)
    {
        var session = await _sessionService.GetByIdAsync(id);
        if (session is null)
        {
            return NotFound();
        }

        return View("SessionMembers", new SessionMembersViewModel
        {
            Session = session,
            Bookings = await _bookingService.GetSessionBookingsAsync(id),
            CanMarkAttendance = canMarkAttendance
        });
    }

    private async Task SetLookupsAsync()
    {
        var lists = await _selectListService.GetAsync();
        ViewBag.Members = lists.Members.ToSelectList();
        ViewBag.Sessions = lists.Sessions.ToSelectList();
    }
}
