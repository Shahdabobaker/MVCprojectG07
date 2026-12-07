using System.ComponentModel.DataAnnotations;

namespace MVCprojectG02.ViewModels;

public class CreateMemberShipViewModel
{
    [Display(Name = "Member")]
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a member")]
    public int MemberId { get; set; }

    [Display(Name = "Plan")]
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a plan")]
    public int PlanId { get; set; }

    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }
}