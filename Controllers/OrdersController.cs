using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.Services;
using PetPals.ViewModels;

namespace PetPals.Controllers;

[Authorize]
public class OrdersController(
    ApplicationDbContext context,
    NotificationService notificationService) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(
        OrderStatus? status)
    {
        var query = context.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Include(order => order.Payment)
            .Where(order => order.UserId == UserId);

        if (status.HasValue)
        {
            query = query.Where(order =>
                order.Status == status.Value);
        }

        var orders = await query
            .OrderByDescending(order => order.PlacedAt)
            .ToListAsync();

        return View(new OrderListViewModel
        {
            Orders = orders,
            Status = status
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var isAdmin = User.IsInRole("Admin");

        var order = await context.Orders
            .AsNoTracking()
            .Include(item => item.Items)
            .Include(item => item.Payment)
            .Include(item => item.User)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                (isAdmin || item.UserId == UserId));

        if (order is null)
        {
            return NotFound();
        }

        return View(new OrderDetailsViewModel
        {
            Order = order,
            IsAdmin = isAdmin
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        var order = await context.Orders
            .Include(item => item.Items)
            .Include(item => item.Payment)
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (order is null)
        {
            TempData["Error"] = "Order not found.";
            return RedirectToAction(nameof(Index));
        }

        if (order.Status is not (
            OrderStatus.Pending or OrderStatus.Confirmed))
        {
            TempData["Error"] =
                "Only Pending or Confirmed orders can be cancelled.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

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

        order.Status = OrderStatus.Cancelled;
        order.CancelledAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        if (order.Payment is not null)
        {
            order.Payment.Status =
                order.Payment.Status == PaymentStatus.Paid
                    ? PaymentStatus.Refunded
                    : PaymentStatus.Failed;

            order.Payment.UpdatedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        await notificationService.NotifyAdminsAsync(
            NotificationType.OrderCancelled,
            "Order Cancelled",
            $"Customer cancelled order {order.OrderNumber}. Stock has been restored.",
            $"/Admin/Orders?search={order.OrderNumber}");

        await notificationService.NotifyUserAsync(
            UserId,
            NotificationType.OrderCancelled,
            "Order Cancelled",
            $"Your order {order.OrderNumber} has been cancelled.",
            $"/Orders/Details/{order.Id}");

        TempData["Success"] = "Order cancelled successfully.";

        return RedirectToAction(
            nameof(Details),
            new { id });
    }
}