using GymManagementSystem.BLL.Services;
using GymManagementSystem.PL.Mapping;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class SessionController : Controller
{
    private readonly ISessionService _sessionService;
    private readonly ISelectListService _selectListService;

    public SessionController(ISessionService sessionService, ISelectListService selectListService)
    {
        _sessionService = sessionService;
        _selectListService = selectListService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _sessionService.GetAllAsync());
    }

    public async Task<IActionResult> Create()
    {
        await SetLookupsAsync();
        return View(new SessionFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SessionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await SetLookupsAsync();
            return View(model);
        }

        var result = await _sessionService.CreateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await SetLookupsAsync();
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var session = await _sessionService.GetByIdAsync(id);
        return session is null ? NotFound() : View(session);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _sessionService.GetFormAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        await SetLookupsAsync();
        return View(model.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SessionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await SetLookupsAsync();
            return View(model);
        }

        var result = await _sessionService.UpdateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await SetLookupsAsync();
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var session = await _sessionService.GetByIdAsync(id);
        return session is null ? NotFound() : View(session);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _sessionService.DeleteAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private async Task SetLookupsAsync()
    {
        var lists = await _selectListService.GetAsync();
        ViewBag.Trainers = lists.Trainers.ToSelectList();
        ViewBag.Categories = lists.Categories.ToSelectList();
    }
}
