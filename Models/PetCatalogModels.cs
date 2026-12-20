using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetPals.Models;

public enum PetType
{
    Dog,
    Cat,
    Bird,
    Fish,
    Rabbit,
    SmallPet,
    AllPets
}

public enum PetLifeStage
{
    Puppy,
    Kitten,
    Young,
    Adult,
    Senior,
    AllAges
}

public enum BreedSize
{
    Small,
    Medium,
    Large,
    ExtraLarge,
    AllSizes
}

public enum PetProductType
{
    Food,
    Treat,
    Toy,
    Grooming,
    Health,
    Bedding,
    Cage,
    Aquarium,
    LeashAndCollar,
    Litter,
    Training,
    Accessory
}

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(1000)]
    public string? ImageUrl { get; set; }

    [StringLength(100)]
    public string IconClass { get; set; } = "bi-heart";

    [StringLength(20)]
    public string ThemeColor { get; set; } = "#7c3aed";

    public PetType PetType { get; set; } = PetType.AllPets;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(180, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Brand { get; set; }

    [StringLength(300)]
    public string? ShortDescription { get; set; }

    [StringLength(3000)]
    public string? Description { get; set; }

    [Range(0, 10000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(0, 10000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal? DiscountPrice { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [StringLength(1000)]
    public string? ImageUrl { get; set; }

    public PetType PetType { get; set; } = PetType.AllPets;

    public PetLifeStage LifeStage { get; set; } =
        PetLifeStage.AllAges;

    public BreedSize BreedSize { get; set; } =
        BreedSize.AllSizes;

    public PetProductType ProductType { get; set; } =
        PetProductType.Accessory;

    [StringLength(100)]
    public string? Flavor { get; set; }

    [StringLength(100)]
    public string? WeightOrSize { get; set; }

    [StringLength(2000)]
    public string? Ingredients { get; set; }

    [StringLength(2000)]
    public string? FeedingGuide { get; set; }

    [StringLength(2000)]
    public string? CareInstructions { get; set; }

    public bool IsVetApproved { get; set; }

    public bool IsOrganic { get; set; }

    public bool IsGrainFree { get; set; }

    public bool IsDealOfTheDay { get; set; }

    public DateTime? DealEndsAt { get; set; }

    public DateTime? ExpiryDate { get; set; }

    [Range(1, 100)]
    public int MinimumOrderQuantity { get; set; } = 1;

    [Range(1, 100)]
    public int MaximumOrderQuantity { get; set; } = 10;

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    [NotMapped]
    public decimal SellingPrice =>
        DiscountPrice.HasValue &&
        DiscountPrice.Value > 0 &&
        DiscountPrice.Value < Price
            ? DiscountPrice.Value
            : Price;

    [NotMapped]
    public bool IsInStock => StockQuantity > 0;

    [NotMapped]
    public bool IsExpired =>
        ExpiryDate.HasValue &&
        ExpiryDate.Value.Date < DateTime.Today;

    [NotMapped]
    public bool IsNearExpiry =>
        ExpiryDate.HasValue &&
        !IsExpired &&
        ExpiryDate.Value.Date <= DateTime.Today.AddDays(14);

    [NotMapped]
    public string PetTypeLabel => PetType switch
    {
        PetType.Dog => "Dogs",
        PetType.Cat => "Cats",
        PetType.Bird => "Birds",
        PetType.Fish => "Fish",
        PetType.Rabbit => "Rabbits",
        PetType.SmallPet => "Small Pets",
        _ => "All Pets"
    };

    [NotMapped]
    public string LifeStageLabel => LifeStage switch
    {
        PetLifeStage.Puppy => "Puppy",
        PetLifeStage.Kitten => "Kitten",
        PetLifeStage.Young => "Young",
        PetLifeStage.Adult => "Adult",
        PetLifeStage.Senior => "Senior",
        _ => "All Ages"
    };
}