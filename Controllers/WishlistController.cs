using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Controllers;

[Authorize]
public class WishlistController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var items = await context.WishlistItems
            .AsNoTracking()
            .Include(item => item.Product)
                .ThenInclude(product => product.Category)
            .Where(item => item.UserId == UserId)
            .OrderByDescending(item => item.Priority)
            .ThenByDescending(item => item.AddedAt)
            .ToListAsync();

        return View(new WishlistViewModel
        {
            Items = items
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId)
    {
        var productExists = await context.Products
            .AnyAsync(product =>
                product.Id == productId &&
                product.IsActive);

        if (!productExists)
        {
            TempData["Error"] = "Product not found.";
            return RedirectToAction("Index", "Shop");
        }

        var alreadyExists = await context.WishlistItems
            .AnyAsync(item =>
                item.UserId == UserId &&
                item.ProductId == productId);

        if (!alreadyExists)
        {
            context.WishlistItems.Add(new WishlistItem
            {
                UserId = UserId,
                ProductId = productId,
                Priority = 3,
                NotifyWhenOnSale = true,
                AddedAt = DateTime.UtcNow
            });

            await context.SaveChangesAsync();
        }

        TempData["Success"] = alreadyExists
            ? "Product is already in your wishlist."
            : "Product added to wishlist.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int id,
        int priority,
        bool notifyWhenOnSale)
    {
        var item = await context.WishlistItems
            .FirstOrDefaultAsync(wishlistItem =>
                wishlistItem.Id == id &&
                wishlistItem.UserId == UserId);

        if (item is null)
        {
            TempData["Error"] = "Wishlist item not found.";
            return RedirectToAction(nameof(Index));
        }

        item.Priority = Math.Clamp(priority, 1, 5);
        item.NotifyWhenOnSale = notifyWhenOnSale;

        await context.SaveChangesAsync();

        TempData["Success"] = "Wishlist updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await context.WishlistItems
            .FirstOrDefaultAsync(wishlistItem =>
                wishlistItem.Id == id &&
                wishlistItem.UserId == UserId);

        if (item is not null)
        {
            context.WishlistItems.Remove(item);
            await context.SaveChangesAsync();
        }

        TempData["Success"] = "Product removed from wishlist.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveToCart(int id)
    {
        var item = await context.WishlistItems
            .Include(wishlistItem => wishlistItem.Product)
            .FirstOrDefaultAsync(wishlistItem =>
                wishlistItem.Id == id &&
                wishlistItem.UserId == UserId);

        if (item is null)
        {
            TempData["Error"] = "Wishlist item not found.";
            return RedirectToAction(nameof(Index));
        }

        if (item.Product.IsExpired || !item.Product.IsInStock)
        {
            TempData["Error"] =
                "This product is expired or out of stock.";

            return RedirectToAction(nameof(Index));
        }

        var cart = await context.Carts
            .FirstOrDefaultAsync(cartItem =>
                cartItem.UserId == UserId);

        if (cart is null)
        {
            cart = new Cart
            {
                UserId = UserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Carts.Add(cart);
            await context.SaveChangesAsync();
        }

        var cartItem = await context.CartItems
            .FirstOrDefaultAsync(existing =>
                existing.CartId == cart.Id &&
                existing.ProductId == item.ProductId);

        if (cartItem is null)
        {
            context.CartItems.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = item.ProductId,
                Quantity = 1,
                UnitPrice = item.Product.SellingPrice,
                AddedAt = DateTime.UtcNow
            });
        }
        else
        {
            if (cartItem.Quantity >=
                item.Product.MaximumOrderQuantity ||
                cartItem.Quantity >= item.Product.StockQuantity)
            {
                TempData["Error"] =
                    "Maximum available quantity is already in your cart.";

                return RedirectToAction(nameof(Index));
            }

            cartItem.Quantity++;
            cartItem.UnitPrice = item.Product.SellingPrice;
        }

        context.WishlistItems.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Product moved to cart.";

        return RedirectToAction("Index", "Cart");
    }
}