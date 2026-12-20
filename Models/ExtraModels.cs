using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetPals.Models;

public class CareBundle
{
    public int Id { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(1000)]
    public string? ImageUrl { get; set; }

    public PetType PetType { get; set; } = PetType.AllPets;

    public PetLifeStage LifeStage { get; set; } =
        PetLifeStage.AllAges;

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CareBundleItem> Items { get; set; } = [];

    [NotMapped]
    public decimal TotalPrice =>
        Items.Sum(item =>
            item.Quantity * item.Product.SellingPrice);
}

public class CareBundleItem
{
    public int Id { get; set; }

    public int CareBundleId { get; set; }

    public CareBundle CareBundle { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;

    [StringLength(500)]
    public string? ItemNote { get; set; }
}

public enum NotificationType
{
    OrderPlaced,
    OrderStatusChanged,
    OrderCancelled,
    RepeatOrderReminder,
    PetCareTip,
    DealAlert,
    ReviewApproved,
    LowStock,
    NearExpiry,
    General
}

public class Notification
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public NotificationType Type { get; set; } =
        NotificationType.General;

    [Required]
    [StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? LinkUrl { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }
}