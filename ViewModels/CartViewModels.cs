using PetPals.Models;

namespace PetPals.ViewModels;

public class CartViewModel
{
    public Cart? Cart { get; set; }

    public decimal Subtotal => Cart?.Subtotal ?? 0;

    public decimal FreeDeliveryTarget => 3000;

    public decimal DeliveryFee =>
        Subtotal == 0 || Subtotal >= FreeDeliveryTarget
            ? 0
            : 250;

    public decimal Total => Subtotal + DeliveryFee;

    public decimal AmountRemainingForFreeDelivery =>
        Math.Max(0, FreeDeliveryTarget - Subtotal);

    public int FreeDeliveryProgress =>
        Subtotal == 0
            ? 0
            : Math.Min(
                100,
                (int)Math.Round(
                    Subtotal / FreeDeliveryTarget * 100));
}

public class WishlistViewModel
{
    public List<WishlistItem> Items { get; set; } = [];
}