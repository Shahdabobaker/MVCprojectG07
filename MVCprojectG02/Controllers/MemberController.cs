using Microsoft.AspNetCore.Mvc;
using MVCprojectG02.Services;
using MVCprojectG02.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace MVCprojectG02.Controllers;

[Authorize]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IAttachmentService _attachmentService;

    public MemberController(IMemberService memberService, IAttachmentService attachmentService)
    {
        _memberService = memberService;
        _attachmentService = attachmentService;
    }

    public IActionResult Index()
    {
        var members = _memberService.GetAllMembers();
        return View(members);
    }

    public IActionResult Details(int id)
    {
        var member = _memberService.GetMemberDetails(id);

        if (member is null)
        {
            TempData["ErrorMessage"] = "Member was not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }

    [HttpGet]
    public IActionResult Picture(string name)
    {
        var file = _attachmentService.GetFile(name, "members");

        if (file is null)
            return NotFound();

        return File(file.Value.Stream, file.Value.ContentType);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateMemberViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (created, error) = await _memberService.CreateMemberAsync(model, ct);

        if (!created)
        {
            ModelState.AddModelError(string.Empty, error ?? "Failed to create the member.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var member = _memberService.GetMemberForEdit(id);

        if (member is null)
        {
            TempData["ErrorMessage"] = "Member was not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, EditMemberViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
            return View(model);

        var result = _memberService.UpdateMember(id, model, out var error);

        if (result is null)
        {
            TempData["ErrorMessage"] = "Member was not found.";
            return RedirectToAction(nameof(Index));
        }

        if (result == false)
        {
            ModelState.AddModelError(string.Empty, error ?? "Failed to update the member.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Index));
    } 

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var member = _memberService.GetMemberDetails(id);

        if (member is null)
        {
            TempData["ErrorMessage"] = "Member was not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var deleted = _memberService.DeleteMember(id, out var error);

        if (deleted)
            TempData["SuccessMessage"] = "Member deleted successfully.";
        else
            TempData["ErrorMessage"] = error ?? "Failed to delete the member.";

        return RedirectToAction(nameof(Index));
    }
}