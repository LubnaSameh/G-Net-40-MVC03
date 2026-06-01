using GymManagementSystem.BLL.Services;
using GymManagementSystem.PL.Mapping;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class MemberPlanController : Controller
{
    private readonly IMembershipService _membershipService;
    private readonly ISelectListService _selectListService;

    public MemberPlanController(IMembershipService membershipService, ISelectListService selectListService)
    {
        _membershipService = membershipService;
        _selectListService = selectListService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _membershipService.GetAllAsync());
    }

    public async Task<IActionResult> Create()
    {
        await SetLookupsAsync();
        return View(new MembershipCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MembershipCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await SetLookupsAsync();
            return View(model);
        }

        var result = await _membershipService.CreateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await SetLookupsAsync();
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _membershipService.CancelAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private async Task SetLookupsAsync()
    {
        var lists = await _selectListService.GetAsync();
        ViewBag.Members = lists.Members.ToSelectList();
        ViewBag.Plans = lists.Plans.ToSelectList();
    }
}
