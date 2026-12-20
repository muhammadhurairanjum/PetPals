# PetPals

PetPals is an ASP.NET Core MVC pet store e-commerce semester project for dogs,
cats, birds, fish, rabbits, and small pets. Customers can browse pet products,
create pet profiles, manage a cart and wishlist, build repeat-order lists,
buy care bundles, place Cash on Delivery orders, track orders, receive
notifications, and review purchased products.

## Features

### Customer Features

- Guest browsing for home, shop, categories, care bundles, and product details
- Customer registration and login
- Admin and Customer role-based authorization
- Product search by name, SKU, brand, and category
- Filters for category, pet type, life stage, breed size, product type, price,
  stock, deals, vet-approved, organic, and grain-free products
- Product sorting and pagination
- Product details with flavor, weight or size, ingredients, feeding guide,
  care instructions, expiry, ratings, and pet-acceptance ratings
- Cart with quantity update, remove, clear, and stock validation
- Buy Now direct checkout
- Wishlist with priority and sale-alert preference
- Repeat-order list with weekly, two-week, monthly, and two-month frequency
- Care bundles for puppies, cats, grooming, and other pet needs
- Saved delivery addresses
- Cash on Delivery checkout
- Free delivery on orders of Rs. 3,000 or more
- Order history, tracking, details, and cancellation
- Order and review notifications with navbar bell
- Reviews after delivered orders
- Customer profile with Choose File profile-picture upload
- Pet profiles with pet-picture upload
- Change password with show and hide password icons

### Admin Features

- Admin dashboard with users, products, categories, pet profiles, orders,
  pending orders, delivered orders, and sales
- Low-stock warnings
- Near-expiry warnings
- Product create, update, delete, and deactivate
- Product image upload using Choose File
- Category create, update, and delete
- Category image upload using Choose File
- Order search, status filter, and status updates
- Customer management with order count, pet count, total spent, and lock or
  unlock account
- Review approval and deletion
- Product-wise sales report
- Category-wise sales report
- Order-status report

## Technology Stack

- ASP.NET Core MVC 10
- C#
- HTML5
- CSS3
- JavaScript
- Bootstrap 5
- Bootstrap Icons
- Microsoft SQL Server
- Entity Framework Core
- EF Core Code-First migrations
- ASP.NET Core Identity
- xUnit automated tests
- Docker and Docker Compose
- Git and GitHub
- GitHub Actions CI/CD

## Project Structure

```text
PetPals
├── Areas
│   └── Identity
├── Controllers
├── Data
├── Models
├── Services
├── ViewComponents
├── ViewModels
├── Views
├── wwwroot
├── docs
│   ├── er-diagram.md
│   ├── database-design.md
│   └── testing-report.md
├── PetPals.Tests
├── Dockerfile
├── docker-compose.yml
└── .github
    └── workflows
        └── ci-cd.yml
```

## Run with Visual Studio

1. Open `PetPals.slnx` in Visual Studio.
2. Confirm the connection string in `appsettings.json` uses `PetPalsDb`.
3. Set the seeded admin credentials in User Secrets.
4. Run the project with F5.

Example User Secrets structure:

```json
{
  "SeedAdmin": {
    "FullName": "PetPals Admin",
    "Email": "admin@petpals.local",
    "Password": "your-strong-admin-password"
  }
}
```

Do not commit the real admin password.

## Run with Docker

Create a local `.env` file in the project root:

```text
SQL_SA_PASSWORD=your-strong-sql-password
SEED_ADMIN_PASSWORD=your-strong-admin-password
```

Then run:

```powershell
docker compose up --build
```

Open the website:

```text
http://localhost:8082
```

Docker services:

- `petpals-web`: ASP.NET Core MVC website on host port `8082`
- `petpals-db`: SQL Server 2022 on host port `1435`
- `petpals-sql-data`: persistent SQL Server volume

## Automated Tests

Run the xUnit tests:

```powershell
dotnet test PetPals.Tests\PetPals.Tests.csproj
```

The test project covers discount pricing, stock availability, expiry,
near-expiry detection, cart totals, order item totals, repeat-order totals,
care-bundle totals, and empty-cart totals.

## Documentation

- [ER Diagram](docs/er-diagram.md)
- [Database Design](docs/database-design.md)
- [Testing Report](docs/testing-report.md)

## GitHub Actions CI/CD

The workflow in `.github/workflows/ci-cd.yml` runs on pushes and pull requests
to the `master` branch and can also be started manually.

The workflow:

1. Checks out the repository.
2. Installs the .NET 10 SDK.
3. Restores dependencies.
4. Builds the solution in Release mode.
5. Runs automated tests.
6. Builds the Docker image.
7. Publishes the Docker image to GitHub Container Registry.

Published image:

```text
ghcr.io/muhammadhurairanjum/petpals:latest
```

## Payment

PetPals uses Cash on Delivery. Real card details are not collected or stored.

## Security Notes

- Admin and SQL passwords are stored in User Secrets, environment variables,
  or a local `.env` file.
- Never commit `.env`, `secrets.json`, passwords, `bin`, or `obj`.
- Product, category, profile, and pet image uploads accept JPG, JPEG, PNG,
  and WEBP files up to 5 MB.
- Customer reviews require a delivered order and admin approval.
