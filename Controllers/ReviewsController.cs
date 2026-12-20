using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;

namespace PetPals.Controllers;

[Authorize]
public class ReviewsController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int productId,
        int rating,
        int petAcceptanceRating,
        string title,
        string comment,
        string? petName,
        bool wouldBuyAgain)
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

        rating = Math.Clamp(rating, 1, 5);
        petAcceptanceRating =
            Math.Clamp(petAcceptanceRating, 1, 5);

        if (string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(comment))
        {
            TempData["Error"] =
                "Review title and comment are required.";

            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var alreadyReviewed = await context.Reviews
            .AnyAsync(review =>
                review.ProductId == productId &&
                review.UserId == UserId);

        if (alreadyReviewed)
        {
            TempData["Error"] =
                "You have already reviewed this product.";

            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var hasDeliveredOrder = await context.Orders
            .AnyAsync(order =>
                order.UserId == UserId &&
                order.Status == OrderStatus.Delivered &&
                order.Items.Any(item =>
                    item.ProductId == productId));

        if (!hasDeliveredOrder)
        {
            TempData["Error"] =
                "Only customers with a delivered order can review this product.";

            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        context.Reviews.Add(new Review
        {
            ProductId = productId,
            UserId = UserId,
            Rating = rating,
            PetAcceptanceRating = petAcceptanceRating,
            Title = title.Trim(),
            Comment = comment.Trim(),
            PetName = petName?.Trim(),
            WouldBuyAgain = wouldBuyAgain,
            IsApproved = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        TempData["Success"] =
            "Review submitted successfully. It will appear after admin approval.";

        return RedirectToAction(
            "Details",
            "Shop",
            new { id = productId });
    }
}