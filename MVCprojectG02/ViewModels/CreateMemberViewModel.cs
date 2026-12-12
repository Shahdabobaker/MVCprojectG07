using Microsoft.AspNetCore.Http;
using MVCprojectG02.Entities;
using MVCprojectG02.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace MVCprojectG02.ViewModels;

public class CreateMemberViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
    [Display(Name = "Full name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email format is not valid")]
    [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Gender is required")]
    public Gender? Gender { get; set; }

    [Range(1, 9999, ErrorMessage = "Building number must be between 1 and 9999")]
    [Display(Name = "Building No.")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required")]
    [StringLength(30, ErrorMessage = "Street can't be longer than 30 characters")]
    [RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(30, ErrorMessage = "City can't be longer than 30 characters")]
    [RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "Letters, numbers and spaces only")]
    public string City { get; set; } = string.Empty;

    [Display(Name = "Photo")]
    public IFormFile? PhotoFile { get; set; }
}