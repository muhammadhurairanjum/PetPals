using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Controllers;

[Authorize]
public class CartController(ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var cart = await GetCartAsync(includeItems: true);

        return View(new CartViewModel
        {
            Cart = cart
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(
        int productId,
        int quantity = 1,
        string? customerNote = null)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(item =>
                item.Id == productId &&
                item.IsActive);

        if (product is null)
        {
            TempData["Error"] = "Product not found.";
            return RedirectToAction("Index", "Shop");
        }

        if (product.IsExpired)
        {
            TempData["Error"] = "This product is expired and cannot be ordered.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        if (!product.IsInStock)
        {
            TempData["Error"] = "This product is out of stock.";
            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        quantity = Math.Clamp(
            quantity,
            product.MinimumOrderQuantity,
            product.MaximumOrderQuantity);

        var cart = await GetOrCreateCartAsync();

        var existingItem = await context.CartItems
            .FirstOrDefaultAsync(item =>
                item.CartId == cart.Id &&
                item.ProductId == productId);

        var finalQuantity = quantity +
            (existingItem?.Quantity ?? 0);

        if (finalQuantity > product.StockQuantity)
        {
            TempData["Error"] =
                $"Only {product.StockQuantity} item(s) are available in stock.";

            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        if (finalQuantity > product.MaximumOrderQuantity)
        {
            TempData["Error"] =
                $"Maximum {product.MaximumOrderQuantity} item(s) can be ordered.";

            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        if (existingItem is null)
        {
            context.CartItems.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = product.SellingPrice,
                CustomerNote = customerNote?.Trim(),
                AddedAt = DateTime.UtcNow
            });
        }
        else
        {
            existingItem.Quantity = finalQuantity;
            existingItem.UnitPrice = product.SellingPrice;
            existingItem.CustomerNote =
                customerNote?.Trim() ?? existingItem.CustomerNote;
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Product added to cart.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int id,
        int quantity,
        string? customerNote)
    {
        var item = await context.CartItems
            .Include(cartItem => cartItem.Cart)
            .Include(cartItem => cartItem.Product)
            .FirstOrDefaultAsync(cartItem =>
                cartItem.Id == id &&
                cartItem.Cart.UserId == UserId);

        if (item is null)
        {
            TempData["Error"] = "Cart item not found.";
            return RedirectToAction(nameof(Index));
        }

        if (quantity < item.Product.MinimumOrderQuantity ||
            quantity > item.Product.MaximumOrderQuantity)
        {
            TempData["Error"] =
                $"Quantity must be between {item.Product.MinimumOrderQuantity} and {item.Product.MaximumOrderQuantity}.";

            return RedirectToAction(nameof(Index));
        }

        if (quantity > item.Product.StockQuantity)
        {
            TempData["Error"] =
                $"Only {item.Product.StockQuantity} item(s) are available in stock.";

            return RedirectToAction(nameof(Index));
        }

        item.Quantity = quantity;
        item.UnitPrice = item.Product.SellingPrice;
        item.CustomerNote = customerNote?.Trim();
        item.Cart.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Cart updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await context.CartItems
            .Include(cartItem => cartItem.Cart)
            .FirstOrDefaultAsync(cartItem =>
                cartItem.Id == id &&
                cartItem.Cart.UserId == UserId);

        if (item is not null)
        {
            context.CartItems.Remove(item);
            item.Cart.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }

        TempData["Success"] = "Product removed from cart.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        var cart = await GetCartAsync(includeItems: true);

        if (cart is not null && cart.Items.Count > 0)
        {
            context.CartItems.RemoveRange(cart.Items);
            cart.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }

        TempData["Success"] = "Cart cleared successfully.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<Cart?> GetCartAsync(bool includeItems)
    {
        var query = context.Carts
            .Where(cart => cart.UserId == UserId);

        if (includeItems)
        {
            query = query
                .Include(cart => cart.Items)
                    .ThenInclude(item => item.Product)
                        .ThenInclude(product => product.Category);
        }

        return await query.FirstOrDefaultAsync();
    }

    private async Task<Cart> GetOrCreateCartAsync()
    {
        var cart = await context.Carts
            .FirstOrDefaultAsync(item => item.UserId == UserId);

        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart
        {
            UserId = UserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Carts.Add(cart);
        await context.SaveChangesAsync();

        return cart;
    }
}