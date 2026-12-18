using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCprojectG02.Services;
using MVCprojectG02.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace MVCprojectG02.Controllers;

[Authorize]
public class MembershipController : Controller
{
    private readonly IMembershipService _membershipService;

    public MembershipController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    public IActionResult Index()
    {
        var memberships = _membershipService.GetAllMemberships();
        return View(memberships);
    }

    [HttpGet]
    public IActionResult Create()
    {
        LoadSelectLists();
        return View(new CreateMemberShipViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberShipViewModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadSelectLists();
            return View(model);
        }

        var created = _membershipService.CreateMembership(model, out var error);

        if (!created)
        {
            ModelState.AddModelError(string.Empty, error ?? "Failed to create the membership.");
            LoadSelectLists();
            return View(model);
        }

        TempData["SuccessMessage"] = "Membership created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int memberId)
    {
        var cancelled = _membershipService.CancelMembership(memberId, out var error);

        if (cancelled)
            TempData["SuccessMessage"] = "Membership cancelled successfully.";
        else
            TempData["ErrorMessage"] = error ?? "Failed to cancel the membership.";

        return RedirectToAction(nameof(Index));
    }

    private void LoadSelectLists()
    {
        ViewBag.Members = new SelectList(_membershipService.GetMembersForSelect(), "Id", "Name");
        ViewBag.Plans = new SelectList(_membershipService.GetPlansForSelect(), "Id", "Name");
    }
}