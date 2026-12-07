namespace MVCprojectG02.ViewModels;

public class MembershipViewModel
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = default!;
    public string PlanName { get; set; } = default!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = default!;
    public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
}