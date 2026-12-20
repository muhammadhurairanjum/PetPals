using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetPals.Models;

namespace PetPals.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<CustomerProfile> CustomerProfiles =>
        Set<CustomerProfile>();

    public DbSet<PetProfile> PetProfiles => Set<PetProfile>();

    public DbSet<Address> Addresses => Set<Address>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<WishlistItem> WishlistItems =>
        Set<WishlistItem>();

    public DbSet<RepeatOrderList> RepeatOrderLists =>
        Set<RepeatOrderList>();

    public DbSet<RepeatOrderListItem> RepeatOrderListItems =>
        Set<RepeatOrderListItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<Review> Reviews => Set<Review>();

    public DbSet<CareBundle> CareBundles => Set<CareBundle>();

    public DbSet<CareBundleItem> CareBundleItems =>
        Set<CareBundleItem>();

    public DbSet<Notification> Notifications =>
        Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(user => user.CustomerProfile)
                .WithOne(profile => profile.User)
                .HasForeignKey<CustomerProfile>(
                    profile => profile.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(user => user.Addresses)
                .WithOne(address => address.User)
                .HasForeignKey(address => address.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(user => user.PetProfiles)
                .WithOne(pet => pet.User)
                .HasForeignKey(pet => pet.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Category>(entity =>
        {
            entity.HasIndex(category => category.Slug)
                .IsUnique();

            entity.HasMany(category => category.Products)
                .WithOne(product => product.Category)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Product>(entity =>
        {
            entity.HasIndex(product => product.Sku)
                .IsUnique();

            entity.HasIndex(product => product.Slug)
                .IsUnique();

            entity.HasIndex(product => product.PetType);

            entity.HasIndex(product => product.ExpiryDate);

            entity.HasIndex(product => product.IsDealOfTheDay);

            entity.Property(product => product.Price)
                .HasPrecision(18, 2);

            entity.Property(product => product.DiscountPrice)
                .HasPrecision(18, 2);
        });

        builder.Entity<CustomerProfile>(entity =>
        {
            entity.HasIndex(profile => profile.UserId)
                .IsUnique();
        });

        builder.Entity<PetProfile>(entity =>
        {
            entity.HasIndex(pet => new
            {
                pet.UserId,
                pet.IsPrimary
            });

            entity.Property(pet => pet.WeightKg)
                .HasPrecision(8, 2);
        });

        builder.Entity<Cart>(entity =>
        {
            entity.HasIndex(cart => cart.UserId)
                .IsUnique();

            entity.HasOne(cart => cart.User)
                .WithMany()
                .HasForeignKey(cart => cart.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(cart => cart.Items)
                .WithOne(item => item.Cart)
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CartItem>(entity =>
        {
            entity.HasIndex(item => new
            {
                item.CartId,
                item.ProductId
            }).IsUnique();

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(item => item.UnitPrice)
                .HasPrecision(18, 2);
        });

        builder.Entity<WishlistItem>(entity =>
        {
            entity.HasIndex(item => new
            {
                item.UserId,
                item.ProductId
            }).IsUnique();

            entity.HasOne(item => item.User)
                .WithMany()
                .HasForeignKey(item => item.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RepeatOrderList>(entity =>
        {
            entity.HasOne(list => list.User)
                .WithMany()
                .HasForeignKey(list => list.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(list => list.Items)
                .WithOne(item => item.RepeatOrderList)
                .HasForeignKey(item => item.RepeatOrderListId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RepeatOrderListItem>(entity =>
        {
            entity.HasIndex(item => new
            {
                item.RepeatOrderListId,
                item.ProductId
            }).IsUnique();

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Order>(entity =>
        {
            entity.HasIndex(order => order.OrderNumber)
                .IsUnique();

            entity.HasIndex(order => order.PlacedAt);

            entity.HasOne(order => order.User)
                .WithMany()
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(order => order.Address)
                .WithMany()
                .HasForeignKey(order => order.AddressId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(order => order.Items)
                .WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(order => order.Payment)
                .WithOne(payment => payment.Order)
                .HasForeignKey<Payment>(payment => payment.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(order => order.Subtotal)
                .HasPrecision(18, 2);

            entity.Property(order => order.DeliveryFee)
                .HasPrecision(18, 2);

            entity.Property(order => order.Discount)
                .HasPrecision(18, 2);

            entity.Property(order => order.TotalAmount)
                .HasPrecision(18, 2);
        });

        builder.Entity<OrderItem>(entity =>
        {
            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(item => item.UnitPrice)
                .HasPrecision(18, 2);
        });

        builder.Entity<Payment>(entity =>
        {
            entity.HasIndex(payment => payment.OrderId)
                .IsUnique();

            entity.Property(payment => payment.Amount)
                .HasPrecision(18, 2);
        });

        builder.Entity<Review>(entity =>
        {
            entity.HasIndex(review => new
            {
                review.UserId,
                review.ProductId
            }).IsUnique();

            entity.HasOne(review => review.User)
                .WithMany()
                .HasForeignKey(review => review.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(review => review.Product)
                .WithMany()
                .HasForeignKey(review => review.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Reviews_Rating",
                    "[Rating] >= 1 AND [Rating] <= 5");

                table.HasCheckConstraint(
                    "CK_Reviews_PetAcceptanceRating",
                    "[PetAcceptanceRating] >= 1 AND [PetAcceptanceRating] <= 5");
            });
        });

        builder.Entity<CareBundle>(entity =>
        {
            entity.HasIndex(bundle => bundle.Slug)
                .IsUnique();

            entity.HasMany(bundle => bundle.Items)
                .WithOne(item => item.CareBundle)
                .HasForeignKey(item => item.CareBundleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CareBundleItem>(entity =>
        {
            entity.HasIndex(item => new
            {
                item.CareBundleId,
                item.ProductId
            }).IsUnique();

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Notification>(entity =>
        {
            entity.HasIndex(notification => new
            {
                notification.UserId,
                notification.IsRead,
                notification.CreatedAt
            });

            entity.HasOne(notification => notification.User)
                .WithMany()
                .HasForeignKey(notification => notification.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}