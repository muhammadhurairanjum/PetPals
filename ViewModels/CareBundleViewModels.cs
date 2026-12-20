using PetPals.Models;

namespace PetPals.ViewModels;

public class CareBundleListViewModel
{
    public List<CareBundle> Bundles { get; set; } = [];
}

public class CareBundleDetailsViewModel
{
    public CareBundle Bundle { get; set; } = null!;
}