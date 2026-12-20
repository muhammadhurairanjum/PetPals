using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;

namespace PetPals.Controllers;

[Authorize]
public class NotificationsController(
    ApplicationDbContext context) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var notifications = await context.Notifications
            .AsNoTracking()
            .Where(notification =>
                notification.UserId == UserId)
            .OrderByDescending(notification =>
                notification.CreatedAt)
            .Take(100)
            .ToListAsync();

        ViewBag.UnreadCount = notifications
            .Count(notification => !notification.IsRead);

        return View(notifications);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Open(int id)
    {
        var notification = await context.Notifications
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (notification is null)
        {
            TempData["Error"] = "Notification not found.";
            return RedirectToAction(nameof(Index));
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }

        if (!string.IsNullOrWhiteSpace(notification.LinkUrl) &&
            Url.IsLocalUrl(notification.LinkUrl))
        {
            return LocalRedirect(notification.LinkUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        var notifications = await context.Notifications
            .Where(notification =>
                notification.UserId == UserId &&
                !notification.IsRead)
            .ToListAsync();

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();

        TempData["Success"] =
            "All notifications marked as read.";

        return RedirectToAction(nameof(Index));
    }
}