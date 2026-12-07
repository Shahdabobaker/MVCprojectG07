using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCprojectG02.Services;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Controllers;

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

    private void LoadSelectLists()
    {
        ViewBag.Members = new SelectList(_membershipService.GetMembersForSelect(), "Id", "Name");
        ViewBag.Plans = new SelectList(_membershipService.GetPlansForSelect(), "Id", "Name");
    }
}