using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Controllers;

[Authorize]
public class RepeatListController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var list = await GetOrCreateListAsync();

        var suggestedProducts = await context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product =>
                product.IsActive &&
                product.IsFeatured &&
                product.StockQuantity > 0 &&
                (product.ExpiryDate == null ||
                 product.ExpiryDate >= DateTime.Today))
            .OrderByDescending(product => product.CreatedAt)
            .Take(4)
            .ToListAsync();

        return View(new RepeatListViewModel
        {
            List = list,
            SuggestedProducts = suggestedProducts
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSettings(
        string name,
        RepeatFrequency frequency,
        DateTime? nextReminderDate)
    {
        var list = await GetOrCreateListAsync();

        if (!string.IsNullOrWhiteSpace(name))
        {
            list.Name = name.Trim();
        }

        list.Frequency = frequency;
        list.NextReminderDate = nextReminderDate;
        list.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Repeat-order settings updated.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProduct(
        int productId,
        int quantity = 1,
        string? note = null)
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

        quantity = Math.Clamp(
            quantity,
            product.MinimumOrderQuantity,
            product.MaximumOrderQuantity);

        var list = await GetOrCreateListAsync();

        var existingItem = await context.RepeatOrderListItems
            .FirstOrDefaultAsync(item =>
                item.RepeatOrderListId == list.Id &&
                item.ProductId == productId);

        if (existingItem is null)
        {
            context.RepeatOrderListItems.Add(
                new RepeatOrderListItem
                {
                    RepeatOrderListId = list.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    Note = note?.Trim(),
                    AddedAt = DateTime.UtcNow
                });
        }
        else
        {
            existingItem.Quantity = Math.Min(
                product.MaximumOrderQuantity,
                existingItem.Quantity + quantity);

            existingItem.Note =
                note?.Trim() ?? existingItem.Note;
        }

        list.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] =
            "Product added to repeat-order list.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateItem(
        int id,
        int quantity,
        string? note)
    {
        var item = await context.RepeatOrderListItems
            .Include(listItem => listItem.RepeatOrderList)
            .Include(listItem => listItem.Product)
            .FirstOrDefaultAsync(listItem =>
                listItem.Id == id &&
                listItem.RepeatOrderList.UserId == UserId);

        if (item is null)
        {
            TempData["Error"] = "Repeat-list item not found.";
            return RedirectToAction(nameof(Index));
        }

        item.Quantity = Math.Clamp(
            quantity,
            item.Product.MinimumOrderQuantity,
            item.Product.MaximumOrderQuantity);

        item.Note = note?.Trim();
        item.RepeatOrderList.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Repeat-list item updated.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int id)
    {
        var item = await context.RepeatOrderListItems
            .Include(listItem => listItem.RepeatOrderList)
            .FirstOrDefaultAsync(listItem =>
                listItem.Id == id &&
                listItem.RepeatOrderList.UserId == UserId);

        if (item is not null)
        {
            context.RepeatOrderListItems.Remove(item);
            item.RepeatOrderList.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }

        TempData["Success"] =
            "Product removed from repeat-order list.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAllToCart()
    {
        var list = await GetOrCreateListAsync();

        if (!list.Items.Any())
        {
            TempData["Error"] = "Your repeat-order list is empty.";
            return RedirectToAction(nameof(Index));
        }

        var cart = await context.Carts
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.UserId == UserId);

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

        var addedCount = 0;
        var skippedCount = 0;

        foreach (var listItem in list.Items)
        {
            var product = listItem.Product;

            if (product.IsExpired || !product.IsInStock)
            {
                skippedCount++;
                continue;
            }

            var cartItem = cart.Items
                .FirstOrDefault(item =>
                    item.ProductId == product.Id);

            var requestedQuantity = listItem.Quantity +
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
                    CustomerNote = listItem.Note,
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
                ? $"{addedCount} product(s) added to cart. {skippedCount} unavailable product(s) were skipped."
                : "All repeat-order products added to cart.";

        return RedirectToAction("Index", "Cart");
    }

    private async Task<RepeatOrderList> GetOrCreateListAsync()
    {
        var list = await context.RepeatOrderLists
            .Include(item => item.Items)
                .ThenInclude(listItem => listItem.Product)
                    .ThenInclude(product => product.Category)
            .FirstOrDefaultAsync(item =>
                item.UserId == UserId &&
                item.IsActive);

        if (list is not null)
        {
            return list;
        }

        list = new RepeatOrderList
        {
            UserId = UserId,
            Name = "My Pet Essentials",
            Frequency = RepeatFrequency.Monthly,
            NextReminderDate = DateTime.Today.AddMonths(1),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.RepeatOrderLists.Add(list);
        await context.SaveChangesAsync();

        return list;
    }
}