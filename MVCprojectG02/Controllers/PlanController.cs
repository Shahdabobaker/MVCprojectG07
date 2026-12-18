using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCprojectG02.Services;
using MVCprojectG02.ViewModels;


namespace MVCprojectG02.Controllers;

[Authorize]
public class PlanController : Controller
{
    private readonly IPlanService _planService;
    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }
    public IActionResult Index()
    {
        var plans = _planService.GetAllPlans();
        return View(plans);
    }
    public IActionResult Edit(int id)
    {
        var model = _planService.GetPlanToUpdate(id);
        if (model is null)
            return NotFound();

        if (_planService.HasActiveMemberships(id))
        {
            TempData["ErrorMessage"] = $"'{model.PlanName}' has active memberships, so it can't be edited until they end.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.MaxDays = 365;
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
    {
        var current = _planService.GetPlanToUpdate(id);
        if (current is null)
            return NotFound();

        if (_planService.HasActiveMemberships(id))
        {
            TempData["ErrorMessage"] = $"'{current.PlanName}' has active memberships, so it can't be edited until they end.";
            return RedirectToAction(nameof(Index));
        }
        if (model.DurationDays > 0)
        {
            decimal pricePerDay = model.Price / model.DurationDays;
            if (pricePerDay > 100)
            {
                ModelState.AddModelError(nameof(model.Price),
                    $"One day costs {pricePerDay:0.00} EGP, it can't be more than 100 EGP per day.");
            }
        }
        if (model.Description?.Trim() == current.Description &&
            model.DurationDays == current.DurationDays &&
            model.Price == current.Price)
        {
            ModelState.AddModelError(string.Empty, "No changes were made. Change at least one field before saving.");
        }

        if (!ModelState.IsValid)
        {
            model.PlanName = current.PlanName;  
            ViewBag.MaxDays = 365;
            return View(model);
        }

        bool updated = _planService.UpdatePlan(id, model);
        if (!updated)
        {
            TempData["ErrorMessage"] = $"'{current.PlanName}' could not be updated.";
            return RedirectToAction(nameof(Index));
        }
        TempData["SuccessMessage"] = $"Plan '{current.PlanName}' was updated successfully.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleStatus([FromRoute] int id)
    {
        bool toggled = _planService.ToggleStatus(id);

        if (toggled)
            TempData["SuccessMessage"] = "The plan status was changed successfully.";
        else
            TempData["ErrorMessage"] = "The plan status could not be changed. The plan may not exist, or it has active memberships.";
        return RedirectToAction(nameof(Index));
    }
}