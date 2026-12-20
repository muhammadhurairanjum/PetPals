using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Controllers;

public class CareBundlesController(
    ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var bundles = await context.CareBundles
            .AsNoTracking()
            .Include(bundle => bundle.Items)
                .ThenInclude(item => item.Product)
            .Where(bundle => bundle.IsActive)
            .OrderByDescending(bundle => bundle.IsFeatured)
            .ThenByDescending(bundle => bundle.CreatedAt)
            .ToListAsync();

        return View(new CareBundleListViewModel
        {
            Bundles = bundles
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var bundle = await context.CareBundles
            .AsNoTracking()
            .Include(item => item.Items)
                .ThenInclude(bundleItem => bundleItem.Product)
                    .ThenInclude(product => product.Category)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.IsActive);

        if (bundle is null)
        {
            return NotFound();
        }

        return View(new CareBundleDetailsViewModel
        {
            Bundle = bundle
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAllToCart(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var bundle = await context.CareBundles
            .Include(item => item.Items)
                .ThenInclude(bundleItem => bundleItem.Product)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.IsActive);

        if (bundle is null)
        {
            TempData["Error"] = "Care bundle not found.";
            return RedirectToAction(nameof(Index));
        }

        var cart = await context.Carts
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.UserId == userId);

        if (cart is null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Carts.Add(cart);
            await context.SaveChangesAsync();
        }

        var addedCount = 0;
        var skippedCount = 0;

        foreach (var bundleItem in bundle.Items)
        {
            var product = bundleItem.Product;

            if (product.IsExpired || !product.IsInStock)
            {
                skippedCount++;
                continue;
            }

            var cartItem = cart.Items
                .FirstOrDefault(item =>
                    item.ProductId == product.Id);

            var requestedQuantity = bundleItem.Quantity +
                (cartItem?.Quantity ?? 0);

            var finalQuantity = Math.Min(
                requestedQuantity,
                Math.Min(
                    product.MaximumOrderQuantity,
                    product.StockQuantity));

            if (finalQuantity <= 0)
            {
                skippedCount++;
                continue;
            }

            if (cartItem is null)
            {
                cart.Items.Add(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = finalQuantity,
                    UnitPrice = product.SellingPrice,
                    AddedAt = DateTime.UtcNow
                });
            }
            else
            {
                cartItem.Quantity = finalQuantity;
                cartItem.UnitPrice = product.SellingPrice;
            }

            addedCount++;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        TempData[skippedCount > 0 ? "Error" : "Success"] =
            skippedCount > 0
                ? $"{addedCount} bundle product(s) added to cart. {skippedCount} unavailable product(s) were skipped."
                : "Complete care bundle added to cart.";

        return RedirectToAction("Index", "Cart");
    }
}