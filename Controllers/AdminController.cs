using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.Services;
using PetPals.ViewModels;

namespace PetPals.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    NotificationService notificationService,
    IWebHostEnvironment environment) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;

        var model = new AdminDashboardViewModel
        {
            TotalUsers = await context.Users.CountAsync(),
            TotalProducts = await context.Products.CountAsync(),
            TotalCategories = await context.Categories.CountAsync(),
            TotalPets = await context.PetProfiles.CountAsync(),
            TotalOrders = await context.Orders.CountAsync(),
            PendingOrders = await context.Orders.CountAsync(order =>
                order.Status == OrderStatus.Pending),
            DeliveredOrders = await context.Orders.CountAsync(order =>
                order.Status == OrderStatus.Delivered),
            TotalSales = await context.Orders
                .Where(order =>
                    order.Status == OrderStatus.Delivered)
                .SumAsync(order => (decimal?)order.TotalAmount) ?? 0,
            TodaySales = await context.Orders
                .Where(order =>
                    order.Status == OrderStatus.Delivered &&
                    order.DeliveredAt.HasValue &&
                    order.DeliveredAt.Value.Date == today)
                .SumAsync(order => (decimal?)order.TotalAmount) ?? 0,
            RecentOrders = await context.Orders
                .AsNoTracking()
                .Include(order => order.User)
                .Include(order => order.Items)
                .OrderByDescending(order => order.PlacedAt)
                .Take(8)
                .ToListAsync(),
            LowStockProducts = await context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product =>
                    product.IsActive &&
                    product.StockQuantity <= 10)
                .OrderBy(product => product.StockQuantity)
                .Take(8)
                .ToListAsync(),
            NearExpiryProducts = await context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product =>
                    product.IsActive &&
                    product.ExpiryDate.HasValue &&
                    product.ExpiryDate.Value.Date >= DateTime.Today &&
                    product.ExpiryDate.Value.Date <=
                        DateTime.Today.AddDays(14))
                .OrderBy(product => product.ExpiryDate)
                .Take(8)
                .ToListAsync(),
            TopProducts = await GetTopProductsAsync(5),
            StatusReport = await GetStatusReportAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Products(
        string? search,
        int? categoryId)
    {
        var query = context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(product =>
                product.Name.ToLower().Contains(term) ||
                product.Sku.ToLower().Contains(term) ||
                (product.Brand != null &&
                 product.Brand.ToLower().Contains(term)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(product =>
                product.CategoryId == categoryId.Value);
        }

        var model = new AdminProductListViewModel
        {
            Products = await query
                .OrderByDescending(product => product.CreatedAt)
                .ToListAsync(),
            Categories = await context.Categories
                .AsNoTracking()
                .OrderBy(category => category.DisplayOrder)
                .ToListAsync(),
            Search = search,
            CategoryId = categoryId
        };

        return View(model);
    }

    public async Task<IActionResult> CreateProduct()
    {
        return View("ProductForm", new ProductFormViewModel
        {
            Categories = await GetCategoriesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(
        ProductFormViewModel model)
    {
        model.Categories = await GetCategoriesAsync();

        await ValidateProductAsync(model);

        if (!ModelState.IsValid)
        {
            return View("ProductForm", model);
        }

        string? imageUrl;

        try
        {
            imageUrl = await SaveImageAsync(
                model.ImageFile,
                model.ImageUrl,
                "products");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                nameof(model.ImageFile),
                exception.Message);

            return View("ProductForm", model);
        }

        var product = new Product
        {
            Sku = model.Sku.Trim(),
            Name = model.Name.Trim(),
            Slug = await CreateUniqueProductSlugAsync(
                model.Name),
            Brand = model.Brand?.Trim(),
            ShortDescription = model.ShortDescription?.Trim(),
            Description = model.Description?.Trim(),
            Price = model.Price,
            DiscountPrice = model.DiscountPrice,
            StockQuantity = model.StockQuantity,
            ImageUrl = imageUrl,
            PetType = model.PetType,
            LifeStage = model.LifeStage,
            BreedSize = model.BreedSize,
            ProductType = model.ProductType,
            Flavor = model.Flavor?.Trim(),
            WeightOrSize = model.WeightOrSize?.Trim(),
            Ingredients = model.Ingredients?.Trim(),
            FeedingGuide = model.FeedingGuide?.Trim(),
            CareInstructions = model.CareInstructions?.Trim(),
            IsVetApproved = model.IsVetApproved,
            IsOrganic = model.IsOrganic,
            IsGrainFree = model.IsGrainFree,
            IsDealOfTheDay = model.IsDealOfTheDay,
            DealEndsAt = model.DealEndsAt,
            ExpiryDate = model.ExpiryDate,
            MinimumOrderQuantity =
                model.MinimumOrderQuantity,
            MaximumOrderQuantity =
                model.MaximumOrderQuantity,
            IsActive = model.IsActive,
            IsFeatured = model.IsFeatured,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CategoryId = model.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        TempData["Success"] = "Product created successfully.";

        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View("ProductForm", new ProductFormViewModel
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            Brand = product.Brand,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            PetType = product.PetType,
            LifeStage = product.LifeStage,
            BreedSize = product.BreedSize,
            ProductType = product.ProductType,
            Flavor = product.Flavor,
            WeightOrSize = product.WeightOrSize,
            Ingredients = product.Ingredients,
            FeedingGuide = product.FeedingGuide,
            CareInstructions = product.CareInstructions,
            IsVetApproved = product.IsVetApproved,
            IsOrganic = product.IsOrganic,
            IsGrainFree = product.IsGrainFree,
            IsDealOfTheDay = product.IsDealOfTheDay,
            DealEndsAt = product.DealEndsAt,
            ExpiryDate = product.ExpiryDate,
            MinimumOrderQuantity =
                product.MinimumOrderQuantity,
            MaximumOrderQuantity =
                product.MaximumOrderQuantity,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            CategoryId = product.CategoryId,
            Categories = await GetCategoriesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(
        ProductFormViewModel model)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(item => item.Id == model.Id);

        if (product is null)
        {
            return NotFound();
        }

        model.Categories = await GetCategoriesAsync();

        await ValidateProductAsync(model);

        if (!ModelState.IsValid)
        {
            model.ImageUrl = product.ImageUrl;
            return View("ProductForm", model);
        }

        string? imageUrl;

        try
        {
            imageUrl = await SaveImageAsync(
                model.ImageFile,
                string.IsNullOrWhiteSpace(model.ImageUrl)
                    ? product.ImageUrl
                    : model.ImageUrl,
                "products");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                nameof(model.ImageFile),
                exception.Message);

            model.ImageUrl = product.ImageUrl;
            return View("ProductForm", model);
        }

        product.Sku = model.Sku.Trim();
        product.Name = model.Name.Trim();
        product.Brand = model.Brand?.Trim();
        product.ShortDescription =
            model.ShortDescription?.Trim();
        product.Description = model.Description?.Trim();
        product.Price = model.Price;
        product.DiscountPrice = model.DiscountPrice;
        product.StockQuantity = model.StockQuantity;
        product.ImageUrl = imageUrl;
        product.PetType = model.PetType;
        product.LifeStage = model.LifeStage;
        product.BreedSize = model.BreedSize;
        product.ProductType = model.ProductType;
        product.Flavor = model.Flavor?.Trim();
        product.WeightOrSize = model.WeightOrSize?.Trim();
        product.Ingredients = model.Ingredients?.Trim();
        product.FeedingGuide = model.FeedingGuide?.Trim();
        product.CareInstructions =
            model.CareInstructions?.Trim();
        product.IsVetApproved = model.IsVetApproved;
        product.IsOrganic = model.IsOrganic;
        product.IsGrainFree = model.IsGrainFree;
        product.IsDealOfTheDay = model.IsDealOfTheDay;
        product.DealEndsAt = model.DealEndsAt;
        product.ExpiryDate = model.ExpiryDate;
        product.MinimumOrderQuantity =
            model.MinimumOrderQuantity;
        product.MaximumOrderQuantity =
            model.MaximumOrderQuantity;
        product.IsActive = model.IsActive;
        product.IsFeatured = model.IsFeatured;
        product.CategoryId = model.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Product updated successfully.";

        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            TempData["Error"] = "Product not found.";
            return RedirectToAction(nameof(Products));
        }

        var hasOrderHistory = await context.OrderItems
            .AnyAsync(item => item.ProductId == id);

        if (hasOrderHistory)
        {
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            TempData["Success"] =
                "Product has order history, so it was deactivated instead of deleted.";
        }
        else
        {
            context.Products.Remove(product);

            TempData["Success"] =
                "Product deleted successfully.";
        }

        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> Categories()
    {
        var categories = await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .ToListAsync();

        var productCounts = await context.Products
            .GroupBy(product => product.CategoryId)
            .Select(group => new
            {
                CategoryId = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(
                item => item.CategoryId,
                item => item.Count);

        return View(new AdminCategoryListViewModel
        {
            Categories = categories,
            ProductCounts = productCounts
        });
    }

    public IActionResult CreateCategory()
    {
        return View(
            "CategoryForm",
            new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(
        CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("CategoryForm", model);
        }

        string? imageUrl;

        try
        {
            imageUrl = await SaveImageAsync(
                model.ImageFile,
                model.ImageUrl,
                "categories");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                nameof(model.ImageFile),
                exception.Message);

            return View("CategoryForm", model);
        }

        context.Categories.Add(new Category
        {
            Name = model.Name.Trim(),
            Slug = await CreateUniqueCategorySlugAsync(
                model.Name),
            Description = model.Description?.Trim(),
            ImageUrl = imageUrl,
            IconClass = model.IconClass.Trim(),
            ThemeColor = model.ThemeColor.Trim(),
            PetType = model.PetType,
            DisplayOrder = model.DisplayOrder,
            IsActive = model.IsActive
        });

        await context.SaveChangesAsync();

        TempData["Success"] = "Category created successfully.";

        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        return View("CategoryForm", new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            IconClass = category.IconClass,
            ThemeColor = category.ThemeColor,
            PetType = category.PetType,
            DisplayOrder = category.DisplayOrder,
            IsActive = category.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(
        CategoryFormViewModel model)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(item => item.Id == model.Id);

        if (category is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.ImageUrl = category.ImageUrl;
            return View("CategoryForm", model);
        }

        string? imageUrl;

        try
        {
            imageUrl = await SaveImageAsync(
                model.ImageFile,
                string.IsNullOrWhiteSpace(model.ImageUrl)
                    ? category.ImageUrl
                    : model.ImageUrl,
                "categories");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                nameof(model.ImageFile),
                exception.Message);

            model.ImageUrl = category.ImageUrl;
            return View("CategoryForm", model);
        }

        category.Name = model.Name.Trim();
        category.Description = model.Description?.Trim();
        category.ImageUrl = imageUrl;
        category.IconClass = model.IconClass.Trim();
        category.ThemeColor = model.ThemeColor.Trim();
        category.PetType = model.PetType;
        category.DisplayOrder = model.DisplayOrder;
        category.IsActive = model.IsActive;

        await context.SaveChangesAsync();

        TempData["Success"] = "Category updated successfully.";

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(item => item.Id == id);

        if (category is null)
        {
            TempData["Error"] = "Category not found.";
            return RedirectToAction(nameof(Categories));
        }

        var hasProducts = await context.Products
            .AnyAsync(product => product.CategoryId == id);

        if (hasProducts)
        {
            TempData["Error"] =
                "Category cannot be deleted because products belong to it.";

            return RedirectToAction(nameof(Categories));
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();

        TempData["Success"] = "Category deleted successfully.";

        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> Orders(
        string? search,
        OrderStatus? status)
    {
        var query = context.Orders
            .AsNoTracking()
            .Include(order => order.User)
            .Include(order => order.Items)
            .Include(order => order.Payment)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(order =>
                order.OrderNumber.ToLower().Contains(term) ||
                order.CustomerName.ToLower().Contains(term) ||
                order.CustomerPhone.Contains(term) ||
                order.User.Email!.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(order =>
                order.Status == status.Value);
        }

        return View(new AdminOrderListViewModel
        {
            Orders = await query
                .OrderByDescending(order => order.PlacedAt)
                .ToListAsync(),
            Search = search,
            Status = status
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(
        int id,
        OrderStatus status)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        var order = await context.Orders
            .Include(item => item.Items)
            .Include(item => item.Payment)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (order is null)
        {
            TempData["Error"] = "Order not found.";
            return RedirectToAction(nameof(Orders));
        }

        if (order.Status == OrderStatus.Cancelled &&
            status != OrderStatus.Cancelled)
        {
            TempData["Error"] =
                "Cancelled orders cannot be reopened.";

            return RedirectToAction(nameof(Orders));
        }

        if (order.Status == OrderStatus.Delivered &&
            status != OrderStatus.Delivered)
        {
            TempData["Error"] =
                "Delivered orders cannot be changed.";

            return RedirectToAction(nameof(Orders));
        }

        if (status == OrderStatus.Cancelled &&
            order.Status != OrderStatus.Cancelled)
        {
            foreach (var item in order.Items)
            {
                var product = await context.Products
                    .FirstOrDefaultAsync(productItem =>
                        productItem.Id == item.ProductId);

                if (product is not null)
                {
                    product.StockQuantity += item.Quantity;
                    product.UpdatedAt = DateTime.UtcNow;
                }
            }

            order.CancelledAt = DateTime.UtcNow;

            if (order.Payment is not null)
            {
                order.Payment.Status =
                    order.Payment.Status == PaymentStatus.Paid
                        ? PaymentStatus.Refunded
                        : PaymentStatus.Failed;
            }
        }

        if (status == OrderStatus.Packed &&
            order.PackedAt is null)
        {
            order.PackedAt = DateTime.UtcNow;
        }

        if (status == OrderStatus.Delivered)
        {
            order.DeliveredAt = DateTime.UtcNow;

            if (order.Payment is not null)
            {
                order.Payment.Status = PaymentStatus.Paid;
                order.Payment.PaidAt = DateTime.UtcNow;
                order.Payment.UpdatedAt = DateTime.UtcNow;
            }
        }

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        await notificationService.NotifyUserAsync(
            order.UserId,
            status == OrderStatus.Cancelled
                ? NotificationType.OrderCancelled
                : NotificationType.OrderStatusChanged,
            "Order Status Updated",
            $"Your order {order.OrderNumber} is now {status}.",
            $"/Orders/Details/{order.Id}");

        TempData["Success"] =
            $"Order {order.OrderNumber} updated to {status}.";

        return RedirectToAction(nameof(Orders));
    }

    public async Task<IActionResult> Customers(
        string? search)
    {
        var query = context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(user =>
                user.FullName.ToLower().Contains(term) ||
                user.Email!.ToLower().Contains(term));
        }

        var users = await query
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync();

        var customers = new List<AdminCustomerViewModel>();

        foreach (var user in users)
        {
            var orders = await context.Orders
                .AsNoTracking()
                .Where(order => order.UserId == user.Id)
                .ToListAsync();

            customers.Add(new AdminCustomerViewModel
            {
                User = user,
                IsAdmin = await userManager.IsInRoleAsync(
                    user,
                    "Admin"),
                IsLocked = user.LockoutEnd.HasValue &&
                           user.LockoutEnd.Value >
                           DateTimeOffset.UtcNow,
                OrderCount = orders.Count,
                PetCount = await context.PetProfiles
                    .CountAsync(pet => pet.UserId == user.Id),
                TotalSpent = orders
                    .Where(order =>
                        order.Status == OrderStatus.Delivered)
                    .Sum(order => order.TotalAmount),
                LastOrderAt = orders.Count == 0
                    ? null
                    : orders.Max(order => order.PlacedAt)
            });
        }

        return View(new AdminCustomerListViewModel
        {
            Customers = customers,
            Search = search
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCustomerLock(
        string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user is null)
        {
            TempData["Error"] = "Customer not found.";
            return RedirectToAction(nameof(Customers));
        }

        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] =
                "Admin accounts cannot be locked from this screen.";

            return RedirectToAction(nameof(Customers));
        }

        var isLocked = user.LockoutEnd.HasValue &&
                       user.LockoutEnd.Value >
                       DateTimeOffset.UtcNow;

        await userManager.SetLockoutEnabledAsync(user, true);

        await userManager.SetLockoutEndDateAsync(
            user,
            isLocked
                ? null
                : DateTimeOffset.UtcNow.AddYears(100));

        TempData["Success"] = isLocked
            ? "Customer account unlocked."
            : "Customer account locked.";

        return RedirectToAction(nameof(Customers));
    }

    public async Task<IActionResult> Reviews(
        string filter = "pending")
    {
        var query = context.Reviews
            .AsNoTracking()
            .Include(review => review.Product)
            .Include(review => review.User)
            .AsQueryable();

        query = filter switch
        {
            "approved" => query.Where(review =>
                review.IsApproved),
            "all" => query,
            _ => query.Where(review => !review.IsApproved)
        };

        return View(new AdminReviewListViewModel
        {
            Reviews = await query
                .OrderByDescending(review => review.CreatedAt)
                .ToListAsync(),
            Filter = filter
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveReview(int id)
    {
        var review = await context.Reviews
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (review is null)
        {
            TempData["Error"] = "Review not found.";
            return RedirectToAction(nameof(Reviews));
        }

        review.IsApproved = true;
        review.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        await notificationService.NotifyUserAsync(
            review.UserId,
            NotificationType.ReviewApproved,
            "Review Approved",
            $"Your review for {review.Product.Name} is now visible.",
            $"/Shop/Details/{review.ProductId}");

        TempData["Success"] = "Review approved successfully.";

        return RedirectToAction(nameof(Reviews));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await context.Reviews
            .FirstOrDefaultAsync(item => item.Id == id);

        if (review is not null)
        {
            context.Reviews.Remove(review);
            await context.SaveChangesAsync();
        }

        TempData["Success"] = "Review deleted successfully.";

        return RedirectToAction(nameof(Reviews));
    }

    public async Task<IActionResult> Reports()
    {
        var deliveredOrders = await context.Orders
            .AsNoTracking()
            .Where(order =>
                order.Status == OrderStatus.Delivered)
            .ToListAsync();

        var categorySales = await context.OrderItems
            .AsNoTracking()
            .Where(item =>
                item.Order.Status == OrderStatus.Delivered)
            .GroupBy(item => item.Product.Category.Name)
            .Select(group => new CategorySalesViewModel
            {
                CategoryName = group.Key,
                QuantitySold = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item =>
                    item.Quantity * item.UnitPrice)
            })
            .OrderByDescending(item => item.Revenue)
            .ToListAsync();

        return View(new AdminReportViewModel
        {
            TotalOrders = await context.Orders.CountAsync(),
            TotalSales = deliveredOrders
                .Sum(order => order.TotalAmount),
            AverageOrderValue = deliveredOrders.Count == 0
                ? 0
                : deliveredOrders.Average(order =>
                    order.TotalAmount),
            ProductSales = await GetTopProductsAsync(20),
            CategorySales = categorySales,
            StatusReport = await GetStatusReportAsync()
        });
    }

    private async Task<List<Category>> GetCategoriesAsync()
    {
        return await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .ToListAsync();
    }

    private async Task<List<TopProductViewModel>>
        GetTopProductsAsync(int take)
    {
        return await context.OrderItems
            .AsNoTracking()
            .Where(item =>
                item.Order.Status == OrderStatus.Delivered)
            .GroupBy(item => item.ProductName)
            .Select(group => new TopProductViewModel
            {
                ProductName = group.Key,
                QuantitySold = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item =>
                    item.Quantity * item.UnitPrice)
            })
            .OrderByDescending(item => item.QuantitySold)
            .Take(take)
            .ToListAsync();
    }

    private async Task<List<OrderStatusReportViewModel>>
        GetStatusReportAsync()
    {
        return await context.Orders
            .AsNoTracking()
            .GroupBy(order => order.Status)
            .Select(group => new OrderStatusReportViewModel
            {
                Status = group.Key,
                OrderCount = group.Count(),
                TotalAmount = group.Sum(order =>
                    order.TotalAmount)
            })
            .OrderBy(item => item.Status)
            .ToListAsync();
    }

    private async Task ValidateProductAsync(
        ProductFormViewModel model)
    {
        var skuExists = await context.Products
            .AnyAsync(product =>
                product.Sku == model.Sku.Trim() &&
                product.Id != model.Id);

        if (skuExists)
        {
            ModelState.AddModelError(
                nameof(model.Sku),
                "This SKU already exists.");
        }

        if (model.DiscountPrice.HasValue &&
            model.DiscountPrice.Value >= model.Price)
        {
            ModelState.AddModelError(
                nameof(model.DiscountPrice),
                "Discount price must be lower than regular price.");
        }

        if (model.MaximumOrderQuantity <
            model.MinimumOrderQuantity)
        {
            ModelState.AddModelError(
                nameof(model.MaximumOrderQuantity),
                "Maximum quantity cannot be lower than minimum quantity.");
        }

        var categoryExists = await context.Categories
            .AnyAsync(category =>
                category.Id == model.CategoryId);

        if (!categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "Please select a valid category.");
        }
    }

    private async Task<string>
        CreateUniqueProductSlugAsync(string name)
    {
        var baseSlug = CreateSlug(name);
        var slug = baseSlug;
        var counter = 2;

        while (await context.Products
                   .AnyAsync(product => product.Slug == slug))
        {
            slug = $"{baseSlug}-{counter}";
            counter++;
        }

        return slug;
    }

    private async Task<string>
        CreateUniqueCategorySlugAsync(string name)
    {
        var baseSlug = CreateSlug(name);
        var slug = baseSlug;
        var counter = 2;

        while (await context.Categories
                   .AnyAsync(category => category.Slug == slug))
        {
            slug = $"{baseSlug}-{counter}";
            counter++;
        }

        return slug;
    }

    private static string CreateSlug(string value)
    {
        var normalized = value
            .Trim()
            .ToLowerInvariant()
            .Normalize(NormalizationForm.FormD);

        var builder = new StringBuilder();
        var previousWasDash = false;

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) ==
                UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                previousWasDash = false;
            }
            else if (!previousWasDash &&
                     builder.Length > 0)
            {
                builder.Append('-');
                previousWasDash = true;
            }
        }

        var slug = builder.ToString().Trim('-');

        return string.IsNullOrWhiteSpace(slug)
            ? "item"
            : slug;
    }

    private async Task<string?> SaveImageAsync(
        IFormFile? imageFile,
        string? existingImageUrl,
        string folderName)
    {
        if (imageFile is null || imageFile.Length == 0)
        {
            return existingImageUrl;
        }

        var allowedExtensions = new[]
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        var extension = Path.GetExtension(imageFile.FileName)
            .ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException(
                "Only JPG, JPEG, PNG, and WEBP images are allowed.");
        }

        if (imageFile.Length > 5 * 1024 * 1024)
        {
            throw new InvalidOperationException(
                "Image size cannot exceed 5 MB.");
        }

        var uploadsFolder = Path.Combine(
            environment.WebRootPath,
            "images",
            folderName);

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.Create);

        await imageFile.CopyToAsync(stream);

        return $"/images/{folderName}/{fileName}";
    }
}