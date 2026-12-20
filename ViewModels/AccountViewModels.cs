using System.ComponentModel.DataAnnotations;
using PetPals.Models;

namespace PetPals.ViewModels;

public class ProfileViewModel
{
    public ApplicationUser User { get; set; } = null!;

    public CustomerProfile? Profile { get; set; }

    public List<Address> Addresses { get; set; } = [];

    public List<PetProfile> Pets { get; set; } = [];

    public int OrderCount { get; set; }

    public int WishlistCount { get; set; }

    public int RepeatListItemCount { get; set; }

    public bool IsAdmin { get; set; }
}

public class EditProfileViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Phone]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Phone]
    [Display(Name = "Alternate Phone")]
    public string? AlternatePhone { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    [Display(Name = "Pet Care Alerts")]
    public bool WantsPetCareAlerts { get; set; } = true;

    [Display(Name = "Deal Alerts")]
    public bool WantsDealAlerts { get; set; } = true;

    public string? ProfileImageUrl { get; set; }

    [Display(Name = "Choose Profile Picture")]
    public IFormFile? ProfileImageFile { get; set; }
}

public class AddressFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(250, MinimumLength = 5)]
    [Display(Name = "Address Line 1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Address Line 2")]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [StringLength(150)]
    public string? Landmark { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string City { get; set; } = "Burewala";

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Province { get; set; } = "Punjab";

    [StringLength(20)]
    [Display(Name = "Postal Code")]
    public string? PostalCode { get; set; }

    [StringLength(100)]
    public string Country { get; set; } = "Pakistan";

    [StringLength(500)]
    [Display(Name = "Delivery Instructions")]
    public string? DeliveryInstructions { get; set; }

    [Display(Name = "Set as Default Address")]
    public bool IsDefault { get; set; }
}

public class PetFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Pet Name")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Pet Type")]
    public PetType PetType { get; set; } = PetType.Dog;

    [StringLength(100)]
    public string? Breed { get; set; }

    [Display(Name = "Life Stage")]
    public PetLifeStage LifeStage { get; set; } =
        PetLifeStage.Adult;

    [Display(Name = "Breed Size")]
    public BreedSize BreedSize { get; set; } =
        BreedSize.Medium;

    [Range(0, 200)]
    [Display(Name = "Weight (kg)")]
    public decimal? WeightKg { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    [StringLength(100)]
    [Display(Name = "Favorite Flavor")]
    public string? FavoriteFlavor { get; set; }

    [StringLength(1000)]
    [Display(Name = "Health Notes")]
    public string? HealthNotes { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Choose Pet Picture")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Primary Pet")]
    public bool IsPrimary { get; set; }
}

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(
        100,
        ErrorMessage = "The {0} must be at least {2} characters long.",
        MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare(
        nameof(NewPassword),
        ErrorMessage = "The new password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}