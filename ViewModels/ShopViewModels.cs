using PetPals.Models;

namespace PetPals.ViewModels;

public class ShopViewModel
{
    public List<Product> Products { get; set; } = [];

    public List<Category> Categories { get; set; } = [];

    public string? Search { get; set; }

    public string? Category { get; set; }

    public PetType? PetType { get; set; }

    public PetLifeStage? LifeStage { get; set; }

    public BreedSize? BreedSize { get; set; }

    public PetProductType? ProductType { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool InStockOnly { get; set; }

    public bool DealsOnly { get; set; }

    public bool VetApprovedOnly { get; set; }

    public bool OrganicOnly { get; set; }

    public bool GrainFreeOnly { get; set; }

    public string Sort { get; set; } = "featured";

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 12;

    public int TotalProducts { get; set; }

    public int TotalPages =>
        Math.Max(1, (int)Math.Ceiling(
            TotalProducts / (double)PageSize));
}

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;

    public List<Product> RelatedProducts { get; set; } = [];

    public List<Review> Reviews { get; set; } = [];

    public bool CanReview { get; set; }

    public bool HasReviewed { get; set; }

    public double AverageRating { get; set; }

    public double AveragePetAcceptanceRating { get; set; }
}