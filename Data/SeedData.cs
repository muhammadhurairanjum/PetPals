using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PetPals.Models;

namespace PetPals.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();

        foreach (var roleName in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(roleName));
            }
        }

        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];
        var adminName = configuration["SeedAdmin:FullName"] ??
                        "PetPals Admin";

        if (!string.IsNullOrWhiteSpace(adminEmail) &&
            !string.IsNullOrWhiteSpace(adminPassword))
        {
            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    FullName = adminName,
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(
                    admin,
                    adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");

                    context.CustomerProfiles.Add(new CustomerProfile
                    {
                        UserId = admin.Id,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });

                    await context.SaveChangesAsync();
                }
            }
            else if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category
                {
                    Name = "Dog Food & Treats",
                    Slug = "dog-food-treats",
                    Description = "Nutritious food and tasty treats for dogs of every age and size.",
                    ImageUrl = "https://images.unsplash.com/photo-1589924691995-400dc9ecc119?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-heart",
                    ThemeColor = "#7c3aed",
                    PetType = PetType.Dog,
                    DisplayOrder = 1
                },
                new Category
                {
                    Name = "Cat Food & Treats",
                    Slug = "cat-food-treats",
                    Description = "Dry food, wet food, and treats made for happy cats.",
                    ImageUrl = "https://images.unsplash.com/photo-1574158622682-e40e69881006?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-stars",
                    ThemeColor = "#db2777",
                    PetType = PetType.Cat,
                    DisplayOrder = 2
                },
                new Category
                {
                    Name = "Toys & Play",
                    Slug = "toys-play",
                    Description = "Interactive toys for exercise, training, and daily fun.",
                    ImageUrl = "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-controller",
                    ThemeColor = "#f59e0b",
                    PetType = PetType.AllPets,
                    DisplayOrder = 3
                },
                new Category
                {
                    Name = "Grooming & Health",
                    Slug = "grooming-health",
                    Description = "Shampoo, brushes, dental care, and everyday health essentials.",
                    ImageUrl = "https://images.unsplash.com/photo-1516734212186-a967f81ad0d7?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-droplet",
                    ThemeColor = "#0891b2",
                    PetType = PetType.AllPets,
                    DisplayOrder = 4
                },
                new Category
                {
                    Name = "Beds & Homes",
                    Slug = "beds-homes",
                    Description = "Soft beds, houses, cages, and cozy resting places.",
                    ImageUrl = "https://images.unsplash.com/photo-1541599540903-216a46ca1dc0?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-house-heart",
                    ThemeColor = "#16a34a",
                    PetType = PetType.AllPets,
                    DisplayOrder = 5
                },
                new Category
                {
                    Name = "Leashes & Collars",
                    Slug = "leashes-collars",
                    Description = "Safe and comfortable walking essentials.",
                    ImageUrl = "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-link-45deg",
                    ThemeColor = "#2563eb",
                    PetType = PetType.AllPets,
                    DisplayOrder = 6
                },
                new Category
                {
                    Name = "Birds & Fish",
                    Slug = "birds-fish",
                    Description = "Food, cages, aquarium care, and accessories for birds and fish.",
                    ImageUrl = "https://images.unsplash.com/photo-1552728089-57bdde30beb3?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-feather",
                    ThemeColor = "#0d9488",
                    PetType = PetType.AllPets,
                    DisplayOrder = 7
                },
                new Category
                {
                    Name = "Small Pets",
                    Slug = "small-pets",
                    Description = "Food, bedding, toys, and homes for rabbits and small pets.",
                    ImageUrl = "https://images.unsplash.com/photo-1585110396000-c9ffd4e4b308?auto=format&fit=crop&w=900&q=80",
                    IconClass = "bi-flower1",
                    ThemeColor = "#ea580c",
                    PetType = PetType.SmallPet,
                    DisplayOrder = 8
                });

            await context.SaveChangesAsync();
        }

        var categories = await context.Categories
            .ToDictionaryAsync(category => category.Slug);

        if (!await context.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                CreateProduct("PP-DOG-001", "Premium Chicken Dog Food", "premium-chicken-dog-food", "PawNutrition", 6499, 5799, 40, "https://images.unsplash.com/photo-1589924691995-400dc9ecc119?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.Adult, BreedSize.AllSizes, PetProductType.Food, "Chicken", "10 kg", categories["dog-food-treats"].Id, true, true),
                CreateProduct("PP-DOG-002", "Puppy Growth Formula", "puppy-growth-formula", "PawNutrition", 3899, 3499, 35, "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.Puppy, BreedSize.AllSizes, PetProductType.Food, "Chicken and Rice", "3 kg", categories["dog-food-treats"].Id, true, true),
                CreateProduct("PP-DOG-003", "Salmon Training Treats", "salmon-training-treats", "HappyPaws", 899, 749, 80, "https://images.unsplash.com/photo-1589924691995-400dc9ecc119?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Treat, "Salmon", "300 g", categories["dog-food-treats"].Id, false, true),
                CreateProduct("PP-CAT-001", "Indoor Cat Chicken Food", "indoor-cat-chicken-food", "WhiskerCare", 4299, 3899, 45, "https://images.unsplash.com/photo-1574158622682-e40e69881006?auto=format&fit=crop&w=900&q=80", PetType.Cat, PetLifeStage.Adult, BreedSize.AllSizes, PetProductType.Food, "Chicken", "5 kg", categories["cat-food-treats"].Id, true, true),
                CreateProduct("PP-CAT-002", "Kitten Milk and Chicken Food", "kitten-milk-chicken-food", "WhiskerCare", 2499, 2199, 50, "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=900&q=80", PetType.Cat, PetLifeStage.Kitten, BreedSize.AllSizes, PetProductType.Food, "Milk and Chicken", "2 kg", categories["cat-food-treats"].Id, true, true),
                CreateProduct("PP-CAT-003", "Tuna Cat Treats", "tuna-cat-treats", "HappyPaws", 649, 549, 90, "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=900&q=80", PetType.Cat, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Treat, "Tuna", "200 g", categories["cat-food-treats"].Id, false, true),
                CreateProduct("PP-TOY-001", "Interactive Rope Tug Toy", "interactive-rope-tug-toy", "PlayPaws", 799, 649, 70, "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.AllAges, BreedSize.Medium, PetProductType.Toy, null, "Medium", categories["toys-play"].Id, false, true),
                CreateProduct("PP-TOY-002", "Catnip Feather Wand", "catnip-feather-wand", "PlayPaws", 549, 449, 85, "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=900&q=80", PetType.Cat, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Toy, "Catnip", "45 cm", categories["toys-play"].Id, false, true),
                CreateProduct("PP-TOY-003", "Squeaky Plush Bone", "squeaky-plush-bone", "PlayPaws", 699, null, 60, "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.AllAges, BreedSize.Small, PetProductType.Toy, null, "Small", categories["toys-play"].Id, false, false),
                CreateProduct("PP-GRM-001", "Gentle Oatmeal Pet Shampoo", "gentle-oatmeal-pet-shampoo", "CleanPaws", 1199, 999, 55, "https://images.unsplash.com/photo-1516734212186-a967f81ad0d7?auto=format&fit=crop&w=900&q=80", PetType.AllPets, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Grooming, "Oatmeal", "500 ml", categories["grooming-health"].Id, true, true),
                CreateProduct("PP-GRM-002", "De-Shedding Grooming Brush", "de-shedding-grooming-brush", "CleanPaws", 899, 749, 65, "https://images.unsplash.com/photo-1516734212186-a967f81ad0d7?auto=format&fit=crop&w=900&q=80", PetType.AllPets, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Grooming, null, "Medium", categories["grooming-health"].Id, false, false),
                CreateProduct("PP-GRM-003", "Pet Dental Care Kit", "pet-dental-care-kit", "VetCare", 1099, 949, 40, "https://images.unsplash.com/photo-1516734212186-a967f81ad0d7?auto=format&fit=crop&w=900&q=80", PetType.AllPets, PetLifeStage.Adult, BreedSize.AllSizes, PetProductType.Health, "Mint", "Kit", categories["grooming-health"].Id, true, true),
                CreateProduct("PP-BED-001", "Cloud Comfort Dog Bed", "cloud-comfort-dog-bed", "CozyPaws", 4599, 3999, 25, "https://images.unsplash.com/photo-1541599540903-216a46ca1dc0?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.AllAges, BreedSize.Large, PetProductType.Bedding, null, "Large", categories["beds-homes"].Id, false, true),
                CreateProduct("PP-BED-002", "Round Cat Cave Bed", "round-cat-cave-bed", "CozyPaws", 3299, 2899, 30, "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=900&q=80", PetType.Cat, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Bedding, null, "50 cm", categories["beds-homes"].Id, false, true),
                CreateProduct("PP-BED-003", "Foldable Pet Travel Crate", "foldable-pet-travel-crate", "CozyPaws", 6999, 6299, 18, "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80", PetType.AllPets, PetLifeStage.AllAges, BreedSize.Medium, PetProductType.Cage, null, "Medium", categories["beds-homes"].Id, false, false),
                CreateProduct("PP-LEA-001", "Adjustable Padded Dog Harness", "adjustable-padded-dog-harness", "WalkSafe", 1899, 1599, 50, "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.AllAges, BreedSize.Medium, PetProductType.LeashAndCollar, null, "Medium", categories["leashes-collars"].Id, false, true),
                CreateProduct("PP-LEA-002", "Reflective Cat Collar", "reflective-cat-collar", "WalkSafe", 599, 499, 75, "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=900&q=80", PetType.Cat, PetLifeStage.AllAges, BreedSize.Small, PetProductType.LeashAndCollar, null, "Adjustable", categories["leashes-collars"].Id, false, false),
                CreateProduct("PP-LEA-003", "Retractable Walking Leash", "retractable-walking-leash", "WalkSafe", 1499, 1299, 45, "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80", PetType.Dog, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.LeashAndCollar, null, "5 metres", categories["leashes-collars"].Id, false, true),
                CreateProduct("PP-BRD-001", "Premium Parrot Seed Mix", "premium-parrot-seed-mix", "FeatherFresh", 1299, 1099, 40, "https://images.unsplash.com/photo-1552728089-57bdde30beb3?auto=format&fit=crop&w=900&q=80", PetType.Bird, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Food, "Mixed Seeds", "1 kg", categories["birds-fish"].Id, false, true),
                CreateProduct("PP-FSH-001", "Tropical Fish Flakes", "tropical-fish-flakes", "AquaLife", 799, 699, 60, "https://images.unsplash.com/photo-1522069169874-c58ec4b76be5?auto=format&fit=crop&w=900&q=80", PetType.Fish, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Food, "Tropical Mix", "250 g", categories["birds-fish"].Id, false, true),
                CreateProduct("PP-FSH-002", "Aquarium Water Conditioner", "aquarium-water-conditioner", "AquaLife", 999, null, 35, "https://images.unsplash.com/photo-1522069169874-c58ec4b76be5?auto=format&fit=crop&w=900&q=80", PetType.Fish, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Health, null, "250 ml", categories["birds-fish"].Id, true, false),
                CreateProduct("PP-SML-001", "Rabbit Timothy Hay", "rabbit-timothy-hay", "MeadowPets", 1199, 999, 45, "https://images.unsplash.com/photo-1585110396000-c9ffd4e4b308?auto=format&fit=crop&w=900&q=80", PetType.Rabbit, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Food, "Timothy Hay", "1 kg", categories["small-pets"].Id, false, true),
                CreateProduct("PP-SML-002", "Small Pet Wooden Hideout", "small-pet-wooden-hideout", "MeadowPets", 1699, 1449, 28, "https://images.unsplash.com/photo-1585110396000-c9ffd4e4b308?auto=format&fit=crop&w=900&q=80", PetType.SmallPet, PetLifeStage.AllAges, BreedSize.Small, PetProductType.Bedding, null, "Small", categories["small-pets"].Id, false, true),
                CreateProduct("PP-CAT-004", "Premium Clumping Cat Litter", "premium-clumping-cat-litter", "WhiskerCare", 1899, 1699, 55, "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=900&q=80", PetType.Cat, PetLifeStage.AllAges, BreedSize.AllSizes, PetProductType.Litter, "Lavender", "10 kg", categories["cat-food-treats"].Id, false, true)
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }

        if (!await context.CareBundles.AnyAsync())
        {
            var products = await context.Products
                .ToDictionaryAsync(product => product.Sku);

            var bundles = new List<CareBundle>
            {
                new()
                {
                    Name = "Happy Puppy Starter Bundle",
                    Slug = "happy-puppy-starter-bundle",
                    Description = "Food, treats, and a playful rope toy for a growing puppy.",
                    ImageUrl = "https://images.unsplash.com/photo-1601758228041-f3b2795255f1?auto=format&fit=crop&w=900&q=80",
                    PetType = PetType.Dog,
                    LifeStage = PetLifeStage.Puppy,
                    IsFeatured = true,
                    Items =
                    [
                        new CareBundleItem { ProductId = products["PP-DOG-002"].Id, Quantity = 1 },
                        new CareBundleItem { ProductId = products["PP-DOG-003"].Id, Quantity = 1 },
                        new CareBundleItem { ProductId = products["PP-TOY-001"].Id, Quantity = 1 }
                    ]
                },
                new()
                {
                    Name = "Cozy Cat Care Bundle",
                    Slug = "cozy-cat-care-bundle",
                    Description = "Cat food, tuna treats, and a feather wand for daily care and play.",
                    ImageUrl = "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=900&q=80",
                    PetType = PetType.Cat,
                    LifeStage = PetLifeStage.Adult,
                    IsFeatured = true,
                    Items =
                    [
                        new CareBundleItem { ProductId = products["PP-CAT-001"].Id, Quantity = 1 },
                        new CareBundleItem { ProductId = products["PP-CAT-003"].Id, Quantity = 1 },
                        new CareBundleItem { ProductId = products["PP-TOY-002"].Id, Quantity = 1 }
                    ]
                },
                new()
                {
                    Name = "Fresh Grooming Bundle",
                    Slug = "fresh-grooming-bundle",
                    Description = "Gentle shampoo, grooming brush, and dental care for a clean healthy pet.",
                    ImageUrl = "https://images.unsplash.com/photo-1516734212186-a967f81ad0d7?auto=format&fit=crop&w=900&q=80",
                    PetType = PetType.AllPets,
                    LifeStage = PetLifeStage.AllAges,
                    IsFeatured = true,
                    Items =
                    [
                        new CareBundleItem { ProductId = products["PP-GRM-001"].Id, Quantity = 1 },
                        new CareBundleItem { ProductId = products["PP-GRM-002"].Id, Quantity = 1 },
                        new CareBundleItem { ProductId = products["PP-GRM-003"].Id, Quantity = 1 }
                    ]
                }
            };

            context.CareBundles.AddRange(bundles);
            await context.SaveChangesAsync();
        }
    }

    private static Product CreateProduct(
        string sku,
        string name,
        string slug,
        string brand,
        decimal price,
        decimal? discountPrice,
        int stock,
        string imageUrl,
        PetType petType,
        PetLifeStage lifeStage,
        BreedSize breedSize,
        PetProductType productType,
        string? flavor,
        string weightOrSize,
        int categoryId,
        bool isVetApproved,
        bool isFeatured)
    {
        return new Product
        {
            Sku = sku,
            Name = name,
            Slug = slug,
            Brand = brand,
            ShortDescription = $"{name} selected for healthy, happy pets.",
            Description = $"{name} is a quality pet-care product from {brand}. It is selected for everyday comfort, health, and enjoyment. Always follow the feeding or care instructions and choose the correct size for your pet.",
            Price = price,
            DiscountPrice = discountPrice,
            StockQuantity = stock,
            ImageUrl = imageUrl,
            PetType = petType,
            LifeStage = lifeStage,
            BreedSize = breedSize,
            ProductType = productType,
            Flavor = flavor,
            WeightOrSize = weightOrSize,
            Ingredients = productType is PetProductType.Food or PetProductType.Treat
                ? "Quality proteins, vitamins, minerals, and pet-safe ingredients."
                : null,
            FeedingGuide = productType is PetProductType.Food or PetProductType.Treat
                ? "Feed according to your pet's age, weight, and activity level. Always provide clean drinking water."
                : null,
            CareInstructions = "Store in a cool, dry place. Supervise your pet during first use and replace the product if damaged.",
            IsVetApproved = isVetApproved,
            IsOrganic = sku.Contains("GRM-001"),
            IsGrainFree = sku.Contains("DOG-001") || sku.Contains("CAT-001"),
            IsDealOfTheDay = discountPrice.HasValue,
            DealEndsAt = discountPrice.HasValue
                ? DateTime.UtcNow.AddDays(7)
                : null,
            ExpiryDate = productType is PetProductType.Food or PetProductType.Treat
                ? DateTime.Today.AddMonths(8)
                : null,
            MinimumOrderQuantity = 1,
            MaximumOrderQuantity = 10,
            IsActive = true,
            IsFeatured = isFeatured,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CategoryId = categoryId
        };
    }
}