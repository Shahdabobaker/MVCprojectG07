using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMembers();
    MemberDetailsViewModel? GetMemberDetails(int id);
    Task<(bool Success, string? Error)> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
    EditMemberViewModel? GetMemberForEdit(int id);
    bool? UpdateMember(int id, EditMemberViewModel model, out string? error);
    bool DeleteMember(int id, out string? error);
}