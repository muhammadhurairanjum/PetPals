using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Tests;

public class PetPalsLogicTests
{
    [Fact]
    public void SellingPrice_UsesDiscountPrice_WhenDiscountExists()
    {
        var product = new Product
        {
            Price = 5000,
            DiscountPrice = 4200
        };

        Assert.Equal(4200, product.SellingPrice);
    }

    [Fact]
    public void SellingPrice_UsesRegularPrice_WhenNoDiscountExists()
    {
        var product = new Product
        {
            Price = 5000,
            DiscountPrice = null
        };

        Assert.Equal(5000, product.SellingPrice);
    }

    [Fact]
    public void IsInStock_ReturnsTrue_WhenStockIsAvailable()
    {
        var product = new Product
        {
            StockQuantity = 10
        };

        Assert.True(product.IsInStock);
    }

    [Fact]
    public void IsInStock_ReturnsFalse_WhenStockIsZero()
    {
        var product = new Product
        {
            StockQuantity = 0
        };

        Assert.False(product.IsInStock);
    }

    [Fact]
    public void IsExpired_ReturnsTrue_WhenExpiryDatePassed()
    {
        var product = new Product
        {
            ExpiryDate = DateTime.Today.AddDays(-1)
        };

        Assert.True(product.IsExpired);
    }

    [Fact]
    public void IsNearExpiry_ReturnsTrue_WhenExpiryWithinFourteenDays()
    {
        var product = new Product
        {
            ExpiryDate = DateTime.Today.AddDays(7)
        };

        Assert.True(product.IsNearExpiry);
    }

    [Fact]
    public void CartSubtotal_AddsAllItemTotals()
    {
        var cart = new Cart
        {
            Items =
            [
                new CartItem
                {
                    Quantity = 2,
                    UnitPrice = 1000
                },
                new CartItem
                {
                    Quantity = 1,
                    UnitPrice = 500
                }
            ]
        };

        Assert.Equal(2500, cart.Subtotal);
    }

    [Fact]
    public void CartTotalQuantity_AddsAllQuantities()
    {
        var cart = new Cart
        {
            Items =
            [
                new CartItem { Quantity = 2 },
                new CartItem { Quantity = 3 }
            ]
        };

        Assert.Equal(5, cart.TotalQuantity);
    }

    [Fact]
    public void CartItemLineTotal_MultipliesQuantityAndUnitPrice()
    {
        var item = new CartItem
        {
            Quantity = 3,
            UnitPrice = 750
        };

        Assert.Equal(2250, item.LineTotal);
    }

    [Fact]
    public void OrderItemLineTotal_MultipliesQuantityAndUnitPrice()
    {
        var item = new OrderItem
        {
            Quantity = 2,
            UnitPrice = 1800
        };

        Assert.Equal(3600, item.LineTotal);
    }

    [Fact]
    public void RepeatOrderListEstimatedTotal_AddsProductPrices()
    {
        var list = new RepeatOrderList
        {
            Items =
            [
                new RepeatOrderListItem
                {
                    Quantity = 2,
                    Product = new Product
                    {
                        Price = 1000,
                        DiscountPrice = 900
                    }
                },
                new RepeatOrderListItem
                {
                    Quantity = 1,
                    Product = new Product
                    {
                        Price = 500
                    }
                }
            ]
        };

        Assert.Equal(2300, list.EstimatedTotal);
    }

    [Fact]
    public void CareBundleTotalPrice_AddsBundleProductPrices()
    {
        var bundle = new CareBundle
        {
            Items =
            [
                new CareBundleItem
                {
                    Quantity = 1,
                    Product = new Product
                    {
                        Price = 2000,
                        DiscountPrice = 1800
                    }
                },
                new CareBundleItem
                {
                    Quantity = 2,
                    Product = new Product
                    {
                        Price = 600
                    }
                }
            ]
        };

        Assert.Equal(3000, bundle.TotalPrice);
    }

    [Fact]
    public void EmptyCartViewModel_HasZeroTotals()
    {
        var model = new CartViewModel();

        Assert.Equal(0, model.Subtotal);
        Assert.Equal(0, model.DeliveryFee);
        Assert.Equal(0, model.Total);
        Assert.Equal(3000, model.AmountRemainingForFreeDelivery);
    }
}