using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;

namespace PetPals.ViewComponents;

public class NavbarCountsViewModel
{
    public int CartCount { get; set; }

    public int WishlistCount { get; set; }

    public int NotificationCount { get; set; }
}

public class NavbarCountsViewComponent(
    ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new NavbarCountsViewModel();

        var userId = UserClaimsPrincipal
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (!string.IsNullOrWhiteSpace(userId))
        {
            model.CartCount = await context.CartItems
                .Where(item => item.Cart.UserId == userId)
                .SumAsync(item => item.Quantity);

            model.WishlistCount = await context.WishlistItems
                .CountAsync(item => item.UserId == userId);

            model.NotificationCount = await context.Notifications
                .CountAsync(notification =>
                    notification.UserId == userId &&
                    !notification.IsRead);
        }

        return View(model);
    }
}