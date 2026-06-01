using GymManagementSystem.BLL.Services;
using GymManagementSystem.PL.Mapping;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index()
    {
        var trainers = await _trainerService.GetAllAsync();
        return View(trainers.Select(x => x.ToViewModel()));
    }

    public IActionResult Create()
    {
        return View(new CreateTrainerViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTrainer(CreateTrainerViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", model);
        }

        var result = await _trainerService.CreateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View("Create", model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var trainer = await _trainerService.GetByIdAsync(id);
        return trainer is null ? NotFound() : View(trainer.ToViewModel());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _trainerService.GetFormAsync(id);
        return model is null ? NotFound() : View(model.ToUpdateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TrainerToUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _trainerService.UpdateAsync(model.ToDto());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var trainer = await _trainerService.GetByIdAsync(id);
        return trainer is null ? NotFound() : View(trainer.ToViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _trainerService.DeleteAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
