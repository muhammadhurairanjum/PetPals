using PetPals.Models;

namespace PetPals.ViewModels;

public class OrderListViewModel
{
    public List<Order> Orders { get; set; } = [];

    public OrderStatus? Status { get; set; }
}

public class OrderDetailsViewModel
{
    public Order Order { get; set; } = null!;

    public bool IsAdmin { get; set; }
}