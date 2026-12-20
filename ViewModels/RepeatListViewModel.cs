using PetPals.Models;

namespace PetPals.ViewModels;

public class RepeatListViewModel
{
    public RepeatOrderList List { get; set; } = null!;

    public List<Product> SuggestedProducts { get; set; } = [];
}