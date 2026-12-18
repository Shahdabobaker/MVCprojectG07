using System.ComponentModel.DataAnnotations;

namespace MVCprojectG02.ViewModels;

public class ForgetPasswordViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}