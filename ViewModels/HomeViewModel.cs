using PetPals.Models;

namespace PetPals.ViewModels;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = [];

    public List<Product> Deals { get; set; } = [];

    public List<Product> FeaturedProducts { get; set; } = [];

    public List<Product> DogProducts { get; set; } = [];

    public List<Product> CatProducts { get; set; } = [];

    public List<CareBundle> CareBundles { get; set; } = [];
}