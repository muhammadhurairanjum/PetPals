using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetPals.Models;

public enum RepeatFrequency
{
    Weekly,
    EveryTwoWeeks,
    Monthly,
    EveryTwoMonths
}

public class Cart
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CartItem> Items { get; set; } = [];

    [NotMapped]
    public decimal Subtotal => Items.Sum(item => item.LineTotal);

    [NotMapped]
    public int TotalQuantity => Items.Sum(item => item.Quantity);
}

public class CartItem
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public Cart Cart { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [StringLength(500)]
    public string? CustomerNote { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public decimal LineTotal => Quantity * UnitPrice;
}

public class WishlistItem
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    public bool NotifyWhenOnSale { get; set; } = true;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}

public class RepeatOrderList
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string Name { get; set; } = "My Pet Essentials";

    public RepeatFrequency Frequency { get; set; } =
        RepeatFrequency.Monthly;

    public DateTime? NextReminderDate { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RepeatOrderListItem> Items { get; set; } = [];

    [NotMapped]
    public decimal EstimatedTotal =>
        Items.Sum(item =>
            item.Quantity * item.Product.SellingPrice);
}

public class RepeatOrderListItem
{
    public int Id { get; set; }

    public int RepeatOrderListId { get; set; }

    public RepeatOrderList RepeatOrderList { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;

    [StringLength(500)]
    public string? Note { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}

public class Review
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Range(1, 5)]
    public int PetAcceptanceRating { get; set; } = 5;

    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 5)]
    public string Comment { get; set; } = string.Empty;

    [StringLength(100)]
    public string? PetName { get; set; }

    public bool WouldBuyAgain { get; set; } = true;

    public bool IsApproved { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}