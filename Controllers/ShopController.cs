using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Controllers;

public class ShopController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(
        string? search,
        string? category,
        PetType? petType,
        PetLifeStage? lifeStage,
        BreedSize? breedSize,
        PetProductType? productType,
        decimal? minPrice,
        decimal? maxPrice,
        bool inStockOnly = false,
        bool dealsOnly = false,
        bool vetApprovedOnly = false,
        bool organicOnly = false,
        bool grainFreeOnly = false,
        string sort = "featured",
        int page = 1)
    {
        const int pageSize = 12;
        page = Math.Max(1, page);

        var query = context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product =>
                product.IsActive &&
                (product.ExpiryDate == null ||
                 product.ExpiryDate >= DateTime.Today));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(product =>
                product.Name.ToLower().Contains(term) ||
                product.Sku.ToLower().Contains(term) ||
                (product.Brand != null &&
                 product.Brand.ToLower().Contains(term)) ||
                product.Category.Name.ToLower().Contains(term) ||
                (product.ShortDescription != null &&
                 product.ShortDescription.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(product =>
                product.Category.Slug == category);
        }

        if (petType.HasValue)
        {
            query = query.Where(product =>
                product.PetType == petType.Value ||
                product.PetType == PetType.AllPets);
        }

        if (lifeStage.HasValue)
        {
            query = query.Where(product =>
                product.LifeStage == lifeStage.Value ||
                product.LifeStage == PetLifeStage.AllAges);
        }

        if (breedSize.HasValue)
        {
            query = query.Where(product =>
                product.BreedSize == breedSize.Value ||
                product.BreedSize == BreedSize.AllSizes);
        }

        if (productType.HasValue)
        {
            query = query.Where(product =>
                product.ProductType == productType.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(product =>
                (product.DiscountPrice ?? product.Price) >=
                minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(product =>
                (product.DiscountPrice ?? product.Price) <=
                maxPrice.Value);
        }

        if (inStockOnly)
        {
            query = query.Where(product =>
                product.StockQuantity > 0);
        }

        if (dealsOnly)
        {
            query = query.Where(product =>
                product.IsDealOfTheDay);
        }

        if (vetApprovedOnly)
        {
            query = query.Where(product =>
                product.IsVetApproved);
        }

        if (organicOnly)
        {
            query = query.Where(product => product.IsOrganic);
        }

        if (grainFreeOnly)
        {
            query = query.Where(product => product.IsGrainFree);
        }

        query = sort switch
        {
            "newest" => query
                .OrderByDescending(product => product.CreatedAt),

            "price-low" => query
                .OrderBy(product =>
                    product.DiscountPrice ?? product.Price),

            "price-high" => query
                .OrderByDescending(product =>
                    product.DiscountPrice ?? product.Price),

            "name" => query
                .OrderBy(product => product.Name),

            "expiry" => query
                .OrderBy(product => product.ExpiryDate),

            _ => query
                .OrderByDescending(product => product.IsFeatured)
                .ThenByDescending(product => product.CreatedAt)
        };

        var totalProducts = await query.CountAsync();

        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new ShopViewModel
        {
            Products = products,
            Categories = await context.Categories
                .AsNoTracking()
                .Where(item => item.IsActive)
                .OrderBy(item => item.DisplayOrder)
                .ToListAsync(),
            Search = search,
            Category = category,
            PetType = petType,
            LifeStage = lifeStage,
            BreedSize = breedSize,
            ProductType = productType,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            InStockOnly = inStockOnly,
            DealsOnly = dealsOnly,
            VetApprovedOnly = vetApprovedOnly,
            OrganicOnly = organicOnly,
            GrainFreeOnly = grainFreeOnly,
            Sort = sort,
            Page = page,
            PageSize = pageSize,
            TotalProducts = totalProducts
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.IsActive);

        if (product is null)
        {
            return NotFound();
        }

        var reviews = await context.Reviews
            .AsNoTracking()
            .Include(review => review.User)
            .Where(review =>
                review.ProductId == id &&
                review.IsApproved)
            .OrderByDescending(review => review.CreatedAt)
            .ToListAsync();

        var relatedProducts = await context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .Where(item =>
                item.Id != id &&
                item.IsActive &&
                (item.CategoryId == product.CategoryId ||
                 item.PetType == product.PetType) &&
                (item.ExpiryDate == null ||
                 item.ExpiryDate >= DateTime.Today))
            .OrderByDescending(item => item.IsFeatured)
            .Take(4)
            .ToListAsync();

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        var hasReviewed = false;
        var canReview = false;

        if (!string.IsNullOrWhiteSpace(userId))
        {
            hasReviewed = await context.Reviews.AnyAsync(review =>
                review.ProductId == id &&
                review.UserId == userId);

            canReview = !hasReviewed &&
                await context.Orders.AnyAsync(order =>
                    order.UserId == userId &&
                    order.Status == OrderStatus.Delivered &&
                    order.Items.Any(item =>
                        item.ProductId == id));
        }

        var model = new ProductDetailsViewModel
        {
            Product = product,
            RelatedProducts = relatedProducts,
            Reviews = reviews,
            CanReview = canReview,
            HasReviewed = hasReviewed,
            AverageRating = reviews.Count == 0
                ? 0
                : reviews.Average(review => review.Rating),
            AveragePetAcceptanceRating = reviews.Count == 0
                ? 0
                : reviews.Average(review =>
                    review.PetAcceptanceRating)
        };

        return View(model);
    }
}