using System.ComponentModel.DataAnnotations;
using PetPals.Models;

namespace PetPals.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }

    public int TotalProducts { get; set; }

    public int TotalCategories { get; set; }

    public int TotalPets { get; set; }

    public int TotalOrders { get; set; }

    public int PendingOrders { get; set; }

    public int DeliveredOrders { get; set; }

    public decimal TotalSales { get; set; }

    public decimal TodaySales { get; set; }

    public List<Order> RecentOrders { get; set; } = [];

    public List<Product> LowStockProducts { get; set; } = [];

    public List<Product> NearExpiryProducts { get; set; } = [];

    public List<TopProductViewModel> TopProducts { get; set; } = [];

    public List<OrderStatusReportViewModel> StatusReport { get; set; } = [];
}

public class TopProductViewModel
{
    public string ProductName { get; set; } = string.Empty;

    public int QuantitySold { get; set; }

    public decimal Revenue { get; set; }
}

public class OrderStatusReportViewModel
{
    public OrderStatus Status { get; set; }

    public int OrderCount { get; set; }

    public decimal TotalAmount { get; set; }
}

public class AdminProductListViewModel
{
    public List<Product> Products { get; set; } = [];

    public List<Category> Categories { get; set; } = [];

    public string? Search { get; set; }

    public int? CategoryId { get; set; }
}

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(180, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Brand { get; set; }

    [StringLength(300)]
    [Display(Name = "Short Description")]
    public string? ShortDescription { get; set; }

    [StringLength(3000)]
    public string? Description { get; set; }

    [Range(0, 10000000)]
    public decimal Price { get; set; }

    [Range(0, 10000000)]
    [Display(Name = "Discount Price")]
    public decimal? DiscountPrice { get; set; }

    [Range(0, 100000)]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Choose Product Image")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Pet Type")]
    public PetType PetType { get; set; } = PetType.AllPets;

    [Display(Name = "Life Stage")]
    public PetLifeStage LifeStage { get; set; } =
        PetLifeStage.AllAges;

    [Display(Name = "Breed Size")]
    public BreedSize BreedSize { get; set; } =
        BreedSize.AllSizes;

    [Display(Name = "Product Type")]
    public PetProductType ProductType { get; set; } =
        PetProductType.Accessory;

    [StringLength(100)]
    public string? Flavor { get; set; }

    [StringLength(100)]
    [Display(Name = "Weight or Size")]
    public string? WeightOrSize { get; set; }

    [StringLength(2000)]
    public string? Ingredients { get; set; }

    [StringLength(2000)]
    [Display(Name = "Feeding Guide")]
    public string? FeedingGuide { get; set; }

    [StringLength(2000)]
    [Display(Name = "Care Instructions")]
    public string? CareInstructions { get; set; }

    [Display(Name = "Vet Approved")]
    public bool IsVetApproved { get; set; }

    [Display(Name = "Organic")]
    public bool IsOrganic { get; set; }

    [Display(Name = "Grain Free")]
    public bool IsGrainFree { get; set; }

    [Display(Name = "Deal of the Day")]
    public bool IsDealOfTheDay { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Deal Ends At")]
    public DateTime? DealEndsAt { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Expiry Date")]
    public DateTime? ExpiryDate { get; set; }

    [Range(1, 100)]
    [Display(Name = "Minimum Order Quantity")]
    public int MinimumOrderQuantity { get; set; } = 1;

    [Range(1, 100)]
    [Display(Name = "Maximum Order Quantity")]
    public int MaximumOrderQuantity { get; set; } = 10;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Featured")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public List<Category> Categories { get; set; } = [];
}

public class AdminCategoryListViewModel
{
    public List<Category> Categories { get; set; } = [];

    public Dictionary<int, int> ProductCounts { get; set; } = [];
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    [Display(Name = "Choose Category Image")]
    public IFormFile? ImageFile { get; set; }

    [StringLength(100)]
    [Display(Name = "Icon Class")]
    public string IconClass { get; set; } = "bi-heart";

    [StringLength(20)]
    [Display(Name = "Theme Color")]
    public string ThemeColor { get; set; } = "#7c3aed";

    [Display(Name = "Pet Type")]
    public PetType PetType { get; set; } = PetType.AllPets;

    [Display(Name = "Display Order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class AdminOrderListViewModel
{
    public List<Order> Orders { get; set; } = [];

    public string? Search { get; set; }

    public OrderStatus? Status { get; set; }
}

public class AdminCustomerViewModel
{
    public ApplicationUser User { get; set; } = null!;

    public bool IsAdmin { get; set; }

    public bool IsLocked { get; set; }

    public int OrderCount { get; set; }

    public int PetCount { get; set; }

    public decimal TotalSpent { get; set; }

    public DateTime? LastOrderAt { get; set; }
}

public class AdminCustomerListViewModel
{
    public List<AdminCustomerViewModel> Customers { get; set; } = [];

    public string? Search { get; set; }
}

public class AdminReviewListViewModel
{
    public List<Review> Reviews { get; set; } = [];

    public string Filter { get; set; } = "pending";
}

public class AdminReportViewModel
{
    public int TotalOrders { get; set; }

    public decimal TotalSales { get; set; }

    public decimal AverageOrderValue { get; set; }

    public List<TopProductViewModel> ProductSales { get; set; } = [];

    public List<CategorySalesViewModel> CategorySales { get; set; } = [];

    public List<OrderStatusReportViewModel> StatusReport { get; set; } = [];
}

public class CategorySalesViewModel
{
    public string CategoryName { get; set; } = string.Empty;

    public int QuantitySold { get; set; }

    public decimal Revenue { get; set; }
}