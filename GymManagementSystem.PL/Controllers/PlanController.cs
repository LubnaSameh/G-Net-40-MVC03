using GymManagementSystem.BLL.Services;
using GymManagementSystem.PL.Mapping;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _planService.GetAllAsync();
        return View(plans.Select(x => x.ToViewModel()));
    }

    public async Task<IActionResult> Details(int id)
    {
        var plan = await _planService.GetByIdAsync(id);
        return plan is null ? NotFound() : View(plan.ToViewModel());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _planService.GetEditAsync(id);
        return model is null ? NotFound() : View(model.ToUpdateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdatePlanViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _planService.UpdateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var result = await _planService.ToggleActiveAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
