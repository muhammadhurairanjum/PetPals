using System.ComponentModel.DataAnnotations;
using PetPals.Models;

namespace PetPals.ViewModels;

public class CheckoutItemViewModel
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? ProductImageUrl { get; set; }

    public string? WeightOrSize { get; set; }

    public string? Flavor { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public string? CustomerNote { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}

public class CheckoutViewModel
{
    public List<CheckoutItemViewModel> Items { get; set; } = [];

    public List<Address> SavedAddresses { get; set; } = [];

    public bool IsBuyNow { get; set; }

    public int? BuyNowProductId { get; set; }

    public int BuyNowQuantity { get; set; } = 1;

    public string? BuyNowNote { get; set; }

    public int? SelectedAddressId { get; set; }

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

    [StringLength(500)]
    [Display(Name = "Delivery Instructions")]
    public string? DeliveryInstructions { get; set; }

    [Display(Name = "Save this address")]
    public bool SaveAddress { get; set; } = true;

    [StringLength(1000)]
    [Display(Name = "Order Notes")]
    public string? CustomerNotes { get; set; }

    public decimal Subtotal =>
        Items.Sum(item => item.LineTotal);

    public decimal DeliveryFee =>
        Subtotal == 0 || Subtotal >= 3000 ? 0 : 250;

    public decimal Discount => 0;

    public decimal Total =>
        Subtotal + DeliveryFee - Discount;
}