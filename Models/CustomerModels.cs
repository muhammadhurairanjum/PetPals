using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PetPals.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public CustomerProfile? CustomerProfile { get; set; }

    public ICollection<Address> Addresses { get; set; } = [];

    public ICollection<PetProfile> PetProfiles { get; set; } = [];
}

public class CustomerProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Phone]
    [StringLength(30)]
    public string? AlternatePhone { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    [StringLength(1000)]
    public string? ProfileImageUrl { get; set; }

    public bool WantsPetCareAlerts { get; set; } = true;

    public bool WantsDealAlerts { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class PetProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    public PetType PetType { get; set; } = PetType.Dog;

    [StringLength(100)]
    public string? Breed { get; set; }

    public PetLifeStage LifeStage { get; set; } =
        PetLifeStage.Adult;

    public BreedSize BreedSize { get; set; } =
        BreedSize.Medium;

    [Range(0, 200)]
    public decimal? WeightKg { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    [StringLength(100)]
    public string? FavoriteFlavor { get; set; }

    [StringLength(1000)]
    public string? HealthNotes { get; set; }

    [StringLength(1000)]
    public string? ImageUrl { get; set; }

    public bool IsPrimary { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Address
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(250, MinimumLength = 5)]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(250)]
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
    public string? PostalCode { get; set; }

    [StringLength(100)]
    public string Country { get; set; } = "Pakistan";

    [StringLength(500)]
    public string? DeliveryInstructions { get; set; }

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}