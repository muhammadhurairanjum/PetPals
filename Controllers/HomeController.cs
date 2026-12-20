using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        var model = new HomeViewModel
        {
            Categories = await context.Categories
                .AsNoTracking()
                .Where(category => category.IsActive)
                .OrderBy(category => category.DisplayOrder)
                .ToListAsync(),

            Deals = await context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product =>
                    product.IsActive &&
                    product.IsDealOfTheDay &&
                    (product.ExpiryDate == null ||
                     product.ExpiryDate >= today))
                .OrderByDescending(product => product.CreatedAt)
                .Take(8)
                .ToListAsync(),

            FeaturedProducts = await context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product =>
                    product.IsActive &&
                    product.IsFeatured &&
                    (product.ExpiryDate == null ||
                     product.ExpiryDate >= today))
                .OrderByDescending(product => product.CreatedAt)
                .Take(8)
                .ToListAsync(),

            DogProducts = await context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product =>
                    product.IsActive &&
                    product.PetType == PetType.Dog &&
                    (product.ExpiryDate == null ||
                     product.ExpiryDate >= today))
                .OrderByDescending(product => product.IsFeatured)
                .Take(4)
                .ToListAsync(),

            CatProducts = await context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product =>
                    product.IsActive &&
                    product.PetType == PetType.Cat &&
                    (product.ExpiryDate == null ||
                     product.ExpiryDate >= today))
                .OrderByDescending(product => product.IsFeatured)
                .Take(4)
                .ToListAsync(),

            CareBundles = await context.CareBundles
                .AsNoTracking()
                .Include(bundle => bundle.Items)
                    .ThenInclude(item => item.Product)
                .Where(bundle =>
                    bundle.IsActive &&
                    bundle.IsFeatured)
                .OrderByDescending(bundle => bundle.CreatedAt)
                .Take(3)
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ??
                        HttpContext.TraceIdentifier
        });
    }
}