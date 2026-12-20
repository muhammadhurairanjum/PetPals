# PetPals Database Design

## Database

- Database name: PetPalsDb
- Database system: Microsoft SQL Server
- ORM: Entity Framework Core
- Approach: Code-First with EF Core migrations

## Main Tables

| Table | Purpose |
|---|---|
| AspNetUsers | Registered admin and customer accounts |
| AspNetRoles | Admin and Customer roles |
| AspNetUserRoles | User-to-role assignments |
| CustomerProfiles | Extra customer profile and alert preferences |
| PetProfiles | Customer pet name, type, breed, life stage, size, weight, flavor, health notes, and image |
| Addresses | Saved delivery addresses |
| Categories | Pet product categories |
| Products | Pet food, treats, toys, grooming, beds, leashes, bird, fish, and small-pet products |
| Carts | One active cart per customer |
| CartItems | Products and quantities inside a cart |
| WishlistItems | Saved products with priority and sale alerts |
| RepeatOrderLists | Recurring pet supply lists |
| RepeatOrderListItems | Products inside repeat-order lists |
| Orders | Customer orders and delivery snapshots |
| OrderItems | Ordered product snapshots, prices, quantities, flavors, and sizes |
| Payments | Cash on Delivery payment status |
| Reviews | Product rating, pet-acceptance rating, pet name, and approval status |
| CareBundles | Puppy, cat, grooming, and other care bundles |
| CareBundleItems | Products included in care bundles |
| Notifications | Order, review, repeat-order, deal, and system notifications |

## Primary Keys

- AspNetUsers.Id
- CustomerProfiles.Id
- PetProfiles.Id
- Addresses.Id
- Categories.Id
- Products.Id
- Carts.Id
- CartItems.Id
- WishlistItems.Id
- RepeatOrderLists.Id
- RepeatOrderListItems.Id
- Orders.Id
- OrderItems.Id
- Payments.Id
- Reviews.Id
- CareBundles.Id
- CareBundleItems.Id
- Notifications.Id

## Foreign Keys

- CustomerProfiles.UserId references AspNetUsers.Id
- PetProfiles.UserId references AspNetUsers.Id
- Addresses.UserId references AspNetUsers.Id
- Products.CategoryId references Categories.Id
- Carts.UserId references AspNetUsers.Id
- CartItems.CartId references Carts.Id
- CartItems.ProductId references Products.Id
- WishlistItems.UserId references AspNetUsers.Id
- WishlistItems.ProductId references Products.Id
- RepeatOrderLists.UserId references AspNetUsers.Id
- RepeatOrderListItems.RepeatOrderListId references RepeatOrderLists.Id
- RepeatOrderListItems.ProductId references Products.Id
- Orders.UserId references AspNetUsers.Id
- Orders.AddressId references Addresses.Id
- OrderItems.OrderId references Orders.Id
- OrderItems.ProductId references Products.Id
- Payments.OrderId references Orders.Id
- Reviews.ProductId references Products.Id
- Reviews.UserId references AspNetUsers.Id
- CareBundleItems.CareBundleId references CareBundles.Id
- CareBundleItems.ProductId references Products.Id
- Notifications.UserId references AspNetUsers.Id

## Unique Constraints

- Category slug is unique.
- Product SKU is unique.
- Product slug is unique.
- One customer profile per user.
- One cart per user.
- One cart item per product inside a cart.
- One wishlist item per user and product.
- One repeat-list item per product inside a repeat-order list.
- Order number is unique.
- One payment per order.
- One review per user and product.
- Care bundle slug is unique.
- One care-bundle item per product inside a bundle.

## Integrity Rules

- Product price and stock cannot be negative.
- Discount price must be lower than regular price.
- Cart, repeat-list, bundle, and order quantities must be positive.
- Minimum order quantity cannot exceed maximum order quantity.
- Expired products cannot be ordered.
- Stock is checked before checkout.
- Stock decreases after order placement.
- Stock is restored after order cancellation.
- Review rating must be between 1 and 5.
- Pet-acceptance rating must be between 1 and 5.
- Only customers with delivered orders can review purchased products.
- Reviews require admin approval before display.
- Only one default address is allowed per customer.
- Only one primary pet is allowed per customer.
- Payment method is Cash on Delivery.
- Real card details are not stored.

## Normalization

The database follows normalized design principles. Users, profiles, pets,
addresses, categories, products, carts, orders, payments, reviews, bundles,
and notifications are stored in separate tables. Repeated values such as
category names are not copied into every product row. Order items store product
snapshots so historical invoices remain correct even if product names or prices
change later.