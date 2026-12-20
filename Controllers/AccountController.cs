using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetPals.Data;
using PetPals.Models;
using PetPals.ViewModels;

namespace PetPals.Controllers;

[Authorize]
public class AccountController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IWebHostEnvironment environment) : Controller
{
    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Profile()
    {
        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        var model = new ProfileViewModel
        {
            User = user,
            Profile = await context.CustomerProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(profile =>
                    profile.UserId == UserId),
            Addresses = await context.Addresses
                .AsNoTracking()
                .Where(address => address.UserId == UserId)
                .OrderByDescending(address => address.IsDefault)
                .ThenByDescending(address => address.CreatedAt)
                .ToListAsync(),
            Pets = await context.PetProfiles
                .AsNoTracking()
                .Where(pet => pet.UserId == UserId)
                .OrderByDescending(pet => pet.IsPrimary)
                .ThenBy(pet => pet.Name)
                .ToListAsync(),
            OrderCount = await context.Orders
                .CountAsync(order => order.UserId == UserId),
            WishlistCount = await context.WishlistItems
                .CountAsync(item => item.UserId == UserId),
            RepeatListItemCount =
                await context.RepeatOrderListItems
                    .CountAsync(item =>
                        item.RepeatOrderList.UserId == UserId &&
                        item.RepeatOrderList.IsActive),
            IsAdmin = await userManager.IsInRoleAsync(
                user,
                "Admin")
        };

        return View(model);
    }

    public async Task<IActionResult> EditProfile()
    {
        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        var profile = await context.CustomerProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.UserId == UserId);

        return View(new EditProfileViewModel
        {
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            AlternatePhone = profile?.AlternatePhone,
            DateOfBirth = profile?.DateOfBirth,
            Gender = profile?.Gender,
            WantsPetCareAlerts =
                profile?.WantsPetCareAlerts ?? true,
            WantsDealAlerts =
                profile?.WantsDealAlerts ?? true,
            ProfileImageUrl = profile?.ProfileImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(
        EditProfileViewModel model)
    {
        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        if (model.DateOfBirth.HasValue &&
            model.DateOfBirth.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(
                nameof(model.DateOfBirth),
                "Date of birth cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var profile = await context.CustomerProfiles
            .FirstOrDefaultAsync(item =>
                item.UserId == UserId);

        if (profile is null)
        {
            profile = new CustomerProfile
            {
                UserId = UserId,
                CreatedAt = DateTime.UtcNow
            };

            context.CustomerProfiles.Add(profile);
        }

        string? profileImageUrl;

        try
        {
            profileImageUrl = await SaveImageAsync(
                model.ProfileImageFile,
                profile.ProfileImageUrl,
                "profiles");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                nameof(model.ProfileImageFile),
                exception.Message);

            model.ProfileImageUrl = profile.ProfileImageUrl;
            return View(model);
        }

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber?.Trim();

        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            model.ProfileImageUrl = profile.ProfileImageUrl;
            return View(model);
        }

        profile.AlternatePhone = model.AlternatePhone?.Trim();
        profile.DateOfBirth = model.DateOfBirth;
        profile.Gender = model.Gender?.Trim();
        profile.WantsPetCareAlerts =
            model.WantsPetCareAlerts;
        profile.WantsDealAlerts = model.WantsDealAlerts;
        profile.ProfileImageUrl = profileImageUrl;
        profile.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        await signInManager.RefreshSignInAsync(user);

        TempData["Success"] = "Profile updated successfully.";

        return RedirectToAction(nameof(Profile));
    }

    public IActionResult CreateAddress()
    {
        return View(
            "AddressForm",
            new AddressFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAddress(
        AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("AddressForm", model);
        }

        var hasDefaultAddress = await context.Addresses
            .AnyAsync(address =>
                address.UserId == UserId &&
                address.IsDefault);

        if (model.IsDefault)
        {
            await ClearDefaultAddressesAsync();
        }

        context.Addresses.Add(new Address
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
            Country = string.IsNullOrWhiteSpace(model.Country)
                ? "Pakistan"
                : model.Country.Trim(),
            DeliveryInstructions =
                model.DeliveryInstructions?.Trim(),
            IsDefault = model.IsDefault || !hasDefaultAddress,
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        TempData["Success"] = "Address added successfully.";

        return RedirectToAction(nameof(Profile));
    }

    public async Task<IActionResult> EditAddress(int id)
    {
        var address = await context.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (address is null)
        {
            return NotFound();
        }

        return View("AddressForm", new AddressFormViewModel
        {
            Id = address.Id,
            FullName = address.FullName,
            Phone = address.Phone,
            AddressLine1 = address.AddressLine1,
            AddressLine2 = address.AddressLine2,
            Area = address.Area,
            Landmark = address.Landmark,
            City = address.City,
            Province = address.Province,
            PostalCode = address.PostalCode,
            Country = address.Country,
            DeliveryInstructions =
                address.DeliveryInstructions,
            IsDefault = address.IsDefault
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(
        AddressFormViewModel model)
    {
        var address = await context.Addresses
            .FirstOrDefaultAsync(item =>
                item.Id == model.Id &&
                item.UserId == UserId);

        if (address is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("AddressForm", model);
        }

        if (model.IsDefault)
        {
            await ClearDefaultAddressesAsync(model.Id);
        }

        address.FullName = model.FullName.Trim();
        address.Phone = model.Phone.Trim();
        address.AddressLine1 = model.AddressLine1.Trim();
        address.AddressLine2 = model.AddressLine2?.Trim();
        address.Area = model.Area?.Trim();
        address.Landmark = model.Landmark?.Trim();
        address.City = model.City.Trim();
        address.Province = model.Province.Trim();
        address.PostalCode = model.PostalCode?.Trim();
        address.Country =
            string.IsNullOrWhiteSpace(model.Country)
                ? "Pakistan"
                : model.Country.Trim();
        address.DeliveryInstructions =
            model.DeliveryInstructions?.Trim();
        address.IsDefault = model.IsDefault;

        await context.SaveChangesAsync();

        TempData["Success"] = "Address updated successfully.";

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var address = await context.Addresses
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (address is null)
        {
            TempData["Error"] = "Address not found.";
            return RedirectToAction(nameof(Profile));
        }

        var wasDefault = address.IsDefault;

        context.Addresses.Remove(address);
        await context.SaveChangesAsync();

        if (wasDefault)
        {
            var nextAddress = await context.Addresses
                .Where(item => item.UserId == UserId)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync();

            if (nextAddress is not null)
            {
                nextAddress.IsDefault = true;
                await context.SaveChangesAsync();
            }
        }

        TempData["Success"] = "Address deleted successfully.";

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefaultAddress(int id)
    {
        var address = await context.Addresses
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (address is null)
        {
            TempData["Error"] = "Address not found.";
            return RedirectToAction(nameof(Profile));
        }

        await ClearDefaultAddressesAsync(id);

        address.IsDefault = true;
        await context.SaveChangesAsync();

        TempData["Success"] = "Default address updated.";

        return RedirectToAction(nameof(Profile));
    }

    public async Task<IActionResult> Pets()
    {
        var pets = await context.PetProfiles
            .AsNoTracking()
            .Where(pet => pet.UserId == UserId)
            .OrderByDescending(pet => pet.IsPrimary)
            .ThenBy(pet => pet.Name)
            .ToListAsync();

        return View(pets);
    }

    public IActionResult CreatePet()
    {
        return View("PetForm", new PetFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePet(
        PetFormViewModel model)
    {
        if (model.DateOfBirth.HasValue &&
            model.DateOfBirth.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(
                nameof(model.DateOfBirth),
                "Pet date of birth cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return View("PetForm", model);
        }

        string? imageUrl;

        try
        {
            imageUrl = await SaveImageAsync(
                model.ImageFile,
                null,
                "pets");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                nameof(model.ImageFile),
                exception.Message);

            return View("PetForm", model);
        }

        var hasPrimaryPet = await context.PetProfiles
            .AnyAsync(pet =>
                pet.UserId == UserId &&
                pet.IsPrimary);

        if (model.IsPrimary)
        {
            await ClearPrimaryPetsAsync();
        }

        context.PetProfiles.Add(new PetProfile
        {
            UserId = UserId,
            Name = model.Name.Trim(),
            PetType = model.PetType,
            Breed = model.Breed?.Trim(),
            LifeStage = model.LifeStage,
            BreedSize = model.BreedSize,
            WeightKg = model.WeightKg,
            DateOfBirth = model.DateOfBirth,
            Gender = model.Gender?.Trim(),
            FavoriteFlavor = model.FavoriteFlavor?.Trim(),
            HealthNotes = model.HealthNotes?.Trim(),
            ImageUrl = imageUrl,
            IsPrimary = model.IsPrimary || !hasPrimaryPet,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        TempData["Success"] = "Pet profile added successfully.";

        return RedirectToAction(nameof(Pets));
    }

    public async Task<IActionResult> EditPet(int id)
    {
        var pet = await context.PetProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (pet is null)
        {
            return NotFound();
        }

        return View("PetForm", new PetFormViewModel
        {
            Id = pet.Id,
            Name = pet.Name,
            PetType = pet.PetType,
            Breed = pet.Breed,
            LifeStage = pet.LifeStage,
            BreedSize = pet.BreedSize,
            WeightKg = pet.WeightKg,
            DateOfBirth = pet.DateOfBirth,
            Gender = pet.Gender,
            FavoriteFlavor = pet.FavoriteFlavor,
            HealthNotes = pet.HealthNotes,
            ImageUrl = pet.ImageUrl,
            IsPrimary = pet.IsPrimary
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPet(
        PetFormViewModel model)
    {
        var pet = await context.PetProfiles
            .FirstOrDefaultAsync(item =>
                item.Id == model.Id &&
                item.UserId == UserId);

        if (pet is null)
        {
            return NotFound();
        }

        if (model.DateOfBirth.HasValue &&
            model.DateOfBirth.Value.Date > DateTime.Today)
        {
            ModelState.AddModelError(
                nameof(model.DateOfBirth),
                "Pet date of birth cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            model.ImageUrl = pet.ImageUrl;
            return View("PetForm", model);
        }

        string? imageUrl;

        try
        {
            imageUrl = await SaveImageAsync(
                model.ImageFile,
                pet.ImageUrl,
                "pets");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                nameof(model.ImageFile),
                exception.Message);

            model.ImageUrl = pet.ImageUrl;
            return View("PetForm", model);
        }

        if (model.IsPrimary)
        {
            await ClearPrimaryPetsAsync(model.Id);
        }

        pet.Name = model.Name.Trim();
        pet.PetType = model.PetType;
        pet.Breed = model.Breed?.Trim();
        pet.LifeStage = model.LifeStage;
        pet.BreedSize = model.BreedSize;
        pet.WeightKg = model.WeightKg;
        pet.DateOfBirth = model.DateOfBirth;
        pet.Gender = model.Gender?.Trim();
        pet.FavoriteFlavor = model.FavoriteFlavor?.Trim();
        pet.HealthNotes = model.HealthNotes?.Trim();
        pet.ImageUrl = imageUrl;
        pet.IsPrimary = model.IsPrimary;
        pet.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Pet profile updated successfully.";

        return RedirectToAction(nameof(Pets));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePet(int id)
    {
        var pet = await context.PetProfiles
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (pet is null)
        {
            TempData["Error"] = "Pet profile not found.";
            return RedirectToAction(nameof(Pets));
        }

        var wasPrimary = pet.IsPrimary;

        context.PetProfiles.Remove(pet);
        await context.SaveChangesAsync();

        if (wasPrimary)
        {
            var nextPet = await context.PetProfiles
                .Where(item => item.UserId == UserId)
                .OrderBy(item => item.Name)
                .FirstOrDefaultAsync();

            if (nextPet is not null)
            {
                nextPet.IsPrimary = true;
                nextPet.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }
        }

        TempData["Success"] = "Pet profile deleted successfully.";

        return RedirectToAction(nameof(Pets));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPrimaryPet(int id)
    {
        var pet = await context.PetProfiles
            .FirstOrDefaultAsync(item =>
                item.Id == id &&
                item.UserId == UserId);

        if (pet is null)
        {
            TempData["Error"] = "Pet profile not found.";
            return RedirectToAction(nameof(Pets));
        }

        await ClearPrimaryPetsAsync(id);

        pet.IsPrimary = true;
        pet.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        TempData["Success"] = "Primary pet updated.";

        return RedirectToAction(nameof(Pets));
    }

    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
        {
            return NotFound();
        }

        var result = await userManager.ChangePasswordAsync(
            user,
            model.CurrentPassword,
            model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(model);
        }

        await signInManager.RefreshSignInAsync(user);

        TempData["Success"] = "Password changed successfully.";

        return RedirectToAction(nameof(Profile));
    }

    private async Task ClearDefaultAddressesAsync(
        int? exceptAddressId = null)
    {
        var addresses = await context.Addresses
            .Where(address =>
                address.UserId == UserId &&
                address.IsDefault &&
                (!exceptAddressId.HasValue ||
                 address.Id != exceptAddressId.Value))
            .ToListAsync();

        foreach (var address in addresses)
        {
            address.IsDefault = false;
        }

        await context.SaveChangesAsync();
    }

    private async Task ClearPrimaryPetsAsync(
        int? exceptPetId = null)
    {
        var pets = await context.PetProfiles
            .Where(pet =>
                pet.UserId == UserId &&
                pet.IsPrimary &&
                (!exceptPetId.HasValue ||
                 pet.Id != exceptPetId.Value))
            .ToListAsync();

        foreach (var pet in pets)
        {
            pet.IsPrimary = false;
            pet.UpdatedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();
    }

    private async Task<string?> SaveImageAsync(
        IFormFile? imageFile,
        string? existingImageUrl,
        string folderName)
    {
        if (imageFile is null || imageFile.Length == 0)
        {
            return existingImageUrl;
        }

        var allowedExtensions = new[]
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        var extension = Path.GetExtension(imageFile.FileName)
            .ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException(
                "Only JPG, JPEG, PNG, and WEBP images are allowed.");
        }

        if (imageFile.Length > 5 * 1024 * 1024)
        {
            throw new InvalidOperationException(
                "Image size cannot exceed 5 MB.");
        }

        var uploadsFolder = Path.Combine(
            environment.WebRootPath,
            "images",
            folderName);

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.Create);

        await imageFile.CopyToAsync(stream);

        return $"/images/{folderName}/{fileName}";
    }
}