using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.Services;
using PetPals.ViewModels;

namespace PetPals.Controllers;

[Authorize]
public class CheckoutController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    NotificationService notificationService) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var cart = await GetCartAsync();

        if (cart is null || !cart.Items.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var model = await BuildCheckoutModelAsync(
            cart.Items.Select(item => new CheckoutItemViewModel
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                ProductImageUrl = item.Product.ImageUrl,
                WeightOrSize = item.Product.WeightOrSize,
                Flavor = item.Product.Flavor,
                UnitPrice = item.Product.SellingPrice,
                Quantity = item.Quantity,
                CustomerNote = item.CustomerNote
            }).ToList());

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyNow(
        int productId,
        int quantity = 1,
        string? customerNote = null)
    {
        var product = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.Id == productId &&
                item.IsActive);

        if (product is null)
        {
            TempData["Error"] = "Product not found.";
            return RedirectToAction("Index", "Shop");
        }

        if (product.IsExpired || !product.IsInStock)
        {
            TempData["Error"] =
                "This product is expired or out of stock.";

            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        quantity = Math.Clamp(
            quantity,
            product.MinimumOrderQuantity,
            product.MaximumOrderQuantity);

        if (quantity > product.StockQuantity)
        {
            TempData["Error"] =
                $"Only {product.StockQuantity} item(s) are available in stock.";

            return RedirectToAction(
                "Details",
                "Shop",
                new { id = productId });
        }

        var model = await BuildCheckoutModelAsync(
        [
            new CheckoutItemViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImageUrl = product.ImageUrl,
                WeightOrSize = product.WeightOrSize,
                Flavor = product.Flavor,
                UnitPrice = product.SellingPrice,
                Quantity = quantity,
                CustomerNote = customerNote
            }
        ]);

        model.IsBuyNow = true;
        model.BuyNowProductId = product.Id;
        model.BuyNowQuantity = quantity;
        model.BuyNowNote = customerNote;

        return View("Index", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(
        CheckoutViewModel model)
    {
        List<CheckoutItemViewModel> checkoutItems;

        if (model.IsBuyNow &&
            model.BuyNowProductId.HasValue)
        {
            var product = await context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(item =>
                    item.Id == model.BuyNowProductId.Value &&
                    item.IsActive);

            if (product is null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("Index", "Shop");
            }

            checkoutItems =
            [
                new CheckoutItemViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductImageUrl = product.ImageUrl,
                    WeightOrSize = product.WeightOrSize,
                    Flavor = product.Flavor,
                    UnitPrice = product.SellingPrice,
                    Quantity = model.BuyNowQuantity,
                    CustomerNote = model.BuyNowNote
                }
            ];
        }
        else
        {
            var cart = await GetCartAsync();

            if (cart is null || !cart.Items.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            checkoutItems = cart.Items
                .Select(item => new CheckoutItemViewModel
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    ProductImageUrl = item.Product.ImageUrl,
                    WeightOrSize = item.Product.WeightOrSize,
                    Flavor = item.Product.Flavor,
                    UnitPrice = item.Product.SellingPrice,
                    Quantity = item.Quantity,
                    CustomerNote = item.CustomerNote
                })
                .ToList();
        }

        model.Items = checkoutItems;
        model.SavedAddresses = await GetSavedAddressesAsync();

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        Address? selectedAddress = null;

        if (model.SelectedAddressId.HasValue &&
            model.SelectedAddressId.Value > 0)
        {
            selectedAddress = await context.Addresses
                .FirstOrDefaultAsync(address =>
                    address.Id == model.SelectedAddressId.Value &&
                    address.UserId == UserId);

            if (selectedAddress is null)
            {
                ModelState.AddModelError(
                    nameof(model.SelectedAddressId),
                    "Selected address was not found.");

                return View("Index", model);
            }

            model.FullName = selectedAddress.FullName;
            model.Phone = selectedAddress.Phone;
            model.AddressLine1 = selectedAddress.AddressLine1;
            model.AddressLine2 = selectedAddress.AddressLine2;
            model.Area = selectedAddress.Area;
            model.Landmark = selectedAddress.Landmark;
            model.City = selectedAddress.City;
            model.Province = selectedAddress.Province;
            model.PostalCode = selectedAddress.PostalCode;
            model.DeliveryInstructions =
                selectedAddress.DeliveryInstructions;
        }

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var orderItems = new List<OrderItem>();
            decimal subtotal = 0;

            foreach (var checkoutItem in checkoutItems)
            {
                var product = await context.Products
                    .FirstOrDefaultAsync(item =>
                        item.Id == checkoutItem.ProductId &&
                        item.IsActive);

                if (product is null)
                {
                    throw new InvalidOperationException(
                        "One of the selected products was not found.");
                }

                if (product.IsExpired)
                {
                    throw new InvalidOperationException(
                        $"{product.Name} is expired and cannot be ordered.");
                }

                if (checkoutItem.Quantity <
                        product.MinimumOrderQuantity ||
                    checkoutItem.Quantity >
                        product.MaximumOrderQuantity)
                {
                    throw new InvalidOperationException(
                        $"Invalid quantity selected for {product.Name}.");
                }

                if (checkoutItem.Quantity >
                    product.StockQuantity)
                {
                    throw new InvalidOperationException(
                        $"Only {product.StockQuantity} item(s) of {product.Name} are available.");
                }

                product.StockQuantity -= checkoutItem.Quantity;
                product.UpdatedAt = DateTime.UtcNow;

                subtotal +=
                    product.SellingPrice * checkoutItem.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductSku = product.Sku,
                    ProductName = product.Name,
                    ProductImageUrl = product.ImageUrl,
                    WeightOrSize = product.WeightOrSize,
                    Flavor = product.Flavor,
                    UnitPrice = product.SellingPrice,
                    Quantity = checkoutItem.Quantity,
                    CustomerNote = checkoutItem.CustomerNote
                });
            }

            if (selectedAddress is null && model.SaveAddress)
            {
                var hasDefaultAddress = await context.Addresses
                    .AnyAsync(address =>
                        address.UserId == UserId &&
                        address.IsDefault);

                selectedAddress = new Address
                {
                    UserId = UserId,
                    FullName = model.FullName.Trim(),
                    Phone = model.Phone.Trim(),
                    AddressLine1 = model.AddressLine1.Trim(),
                    AddressLine2 = model.AddressLine2?.Trim(),
                    Area = model.Area?.Trim(),
                    Landmark = model.Landmark?.Trim(),
                    City = model.City.Trim(),
                    Province = model.Province.Trim(),
                    PostalCode = model.PostalCode?.Trim(),
                    Country = "Pakistan",
                    DeliveryInstructions =
                        model.DeliveryInstructions?.Trim(),
                    IsDefault = !hasDefaultAddress,
                    CreatedAt = DateTime.UtcNow
                };

                context.Addresses.Add(selectedAddress);
                await context.SaveChangesAsync();
            }

            var deliveryFee =
                subtotal >= 3000 ? 0 : 250;

            var order = new Order
            {
                OrderNumber =
                    $"TMP-{Guid.NewGuid():N}"[..24],
                UserId = UserId,
                AddressId = selectedAddress?.Id,
                CustomerName = model.FullName.Trim(),
                CustomerPhone = model.Phone.Trim(),
                DeliveryAddressLine1 =
                    model.AddressLine1.Trim(),
                DeliveryAddressLine2 =
                    model.AddressLine2?.Trim(),
                Area = model.Area?.Trim(),
                Landmark = model.Landmark?.Trim(),
                City = model.City.Trim(),
                Province = model.Province.Trim(),
                PostalCode = model.PostalCode?.Trim(),
                Subtotal = subtotal,
                DeliveryFee = deliveryFee,
                Discount = 0,
                TotalAmount = subtotal + deliveryFee,
                Status = OrderStatus.Pending,
                CustomerNotes = model.CustomerNotes?.Trim(),
                DeliveryInstructions =
                    model.DeliveryInstructions?.Trim(),
                PlacedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Items = orderItems,
                Payment = new Payment
                {
                    Method = PaymentMethod.CashOnDelivery,
                    Status = PaymentStatus.Pending,
                    Amount = subtotal + deliveryFee,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();

            order.OrderNumber =
                $"PP-{DateTime.Now:yyyyMMdd}-{order.Id:D4}";

            if (!model.IsBuyNow)
            {
                var cart = await GetCartAsync();

                if (cart is not null)
                {
                    context.CartItems.RemoveRange(cart.Items);
                    cart.UpdatedAt = DateTime.UtcNow;
                }
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            await notificationService.NotifyAdminsAsync(
                NotificationType.OrderPlaced,
                "New PetPals Order",
                $"Order {order.OrderNumber} has been placed for Rs. {order.TotalAmount:N0}.",
                $"/Admin/Orders?search={order.OrderNumber}");

            await notificationService.NotifyUserAsync(
                UserId,
                NotificationType.OrderPlaced,
                "Order Placed Successfully",
                $"Your PetPals order {order.OrderNumber} is now Pending.",
                $"/Orders/Details/{order.Id}");

            TempData["Success"] =
                $"Order {order.OrderNumber} placed successfully.";

            return RedirectToAction(
                "Details",
                "Orders",
                new { id = order.Id });
        }
        catch (InvalidOperationException exception)
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(
                string.Empty,
                exception.Message);

            return View("Index", model);
        }
    }

    private async Task<Cart?> GetCartAsync()
    {
        return await context.Carts
            .Include(cart => cart.Items)
                .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(cart =>
                cart.UserId == UserId);
    }

    private async Task<List<Address>> GetSavedAddressesAsync()
    {
        return await context.Addresses
            .AsNoTracking()
            .Where(address => address.UserId == UserId)
            .OrderByDescending(address => address.IsDefault)
            .ThenByDescending(address => address.CreatedAt)
            .ToListAsync();
    }

    private async Task<CheckoutViewModel> BuildCheckoutModelAsync(
        List<CheckoutItemViewModel> items)
    {
        var user = await userManager.FindByIdAsync(UserId);
        var addresses = await GetSavedAddressesAsync();
        var defaultAddress = addresses
            .FirstOrDefault(address => address.IsDefault) ??
            addresses.FirstOrDefault();

        return new CheckoutViewModel
        {
            Items = items,
            SavedAddresses = addresses,
            SelectedAddressId = defaultAddress?.Id,
            FullName = defaultAddress?.FullName ??
                       user?.FullName ??
                       string.Empty,
            Phone = defaultAddress?.Phone ??
                    user?.PhoneNumber ??
                    string.Empty,
            AddressLine1 = defaultAddress?.AddressLine1 ??
                           string.Empty,
            AddressLine2 = defaultAddress?.AddressLine2,
            Area = defaultAddress?.Area,
            Landmark = defaultAddress?.Landmark,
            City = defaultAddress?.City ?? "Burewala",
            Province = defaultAddress?.Province ?? "Punjab",
            PostalCode = defaultAddress?.PostalCode,
            DeliveryInstructions =
                defaultAddress?.DeliveryInstructions
        };
    }
}