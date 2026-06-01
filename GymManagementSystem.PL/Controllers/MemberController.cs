using GymManagementSystem.BLL.Services;
using GymManagementSystem.PL.Mapping;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _memberService.GetAllAsync());
    }

    public IActionResult Create()
    {
        return View(new MemberFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMember(MemberFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", model);
        }

        var result = await _memberService.CreateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View("Create", model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> MemberDetails(int id)
    {
        var member = await _memberService.GetByIdAsync(id);
        return member is null ? NotFound() : View(member);
    }

    public async Task<IActionResult> HealthRecordDetails(int id)
    {
        var member = await _memberService.GetByIdAsync(id);
        return member?.HealthRecord is null ? NotFound() : View(member);
    }

    public async Task<IActionResult> MemberEdit(int id)
    {
        var model = await _memberService.GetFormAsync(id);
        return model is null ? NotFound() : View(model.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MemberEdit(MemberFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _memberService.UpdateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(MemberDetails), new { id = model.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var member = await _memberService.GetByIdAsync(id);
        return member is null ? NotFound() : View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _memberService.DeleteAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
