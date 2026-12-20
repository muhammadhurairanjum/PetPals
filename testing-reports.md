# PetPals Testing Report

## Automated Tests

Automated tests were written using xUnit in the `PetPals.Tests` project.

| No. | Test Case | Expected Result | Status |
|---:|---|---|---|
| 1 | Selling price uses discount price when discount exists | Discount price is returned | Passed |
| 2 | Selling price uses regular price when no discount exists | Regular price is returned | Passed |
| 3 | In-stock check with available stock | Product is available | Passed |
| 4 | In-stock check with zero stock | Product is unavailable | Passed |
| 5 | Expired product check | Product is marked expired | Passed |
| 6 | Near-expiry product check | Product expiring within 14 days is marked near expiry | Passed |
| 7 | Cart subtotal calculation | All cart item totals are added correctly | Passed |
| 8 | Cart total quantity calculation | All item quantities are added correctly | Passed |
| 9 | Cart item line total | Quantity multiplied by unit price | Passed |
| 10 | Order item line total | Quantity multiplied by unit price | Passed |
| 11 | Repeat-order list estimated total | Repeat-list product prices are added correctly | Passed |
| 12 | Care bundle total price | Bundle product prices are added correctly | Passed |
| 13 | Empty cart totals | Subtotal, delivery fee, and total are zero | Passed |

Automated test result: **13 passed, 0 failed**.

## Manual Functional Tests

| No. | Feature Tested | Expected Result | Status |
|---:|---|---|---|
| 1 | Guest opens home page | Categories, deals, bundles, dog products, and cat products are displayed | Passed |
| 2 | Guest opens shop page | Pet products are displayed | Passed |
| 3 | Guest opens product details | Price, stock, flavor, weight, ingredients, feeding guide, and care instructions are displayed | Passed |
| 4 | Guest clicks Add to Cart | User is redirected to login or registration | Passed |
| 5 | Guest clicks Wishlist | User is redirected to login or registration | Passed |
| 6 | Guest clicks Buy Now | User is redirected to login or registration | Passed |
| 7 | Customer registration | Account is created and customer is signed in | Passed |
| 8 | Customer login | Customer reaches the store successfully | Passed |
| 9 | Admin login | Admin reaches the admin panel | Passed |
| 10 | Password eye icon | Password can be shown and hidden | Passed |
| 11 | Product search | Matching products are displayed | Passed |
| 12 | Category filter | Only selected category products are displayed | Passed |
| 13 | Pet type filter | Dog, cat, bird, fish, rabbit, and small-pet products can be filtered | Passed |
| 14 | Life stage filter | Puppy, kitten, young, adult, senior, and all-age products can be filtered | Passed |
| 15 | Breed size filter | Small, medium, large, extra-large, and all-size products can be filtered | Passed |
| 16 | Price sorting | Products sort by low and high price | Passed |
| 17 | Add product to cart | Product appears in cart | Passed |
| 18 | Update cart quantity | Quantity and totals update correctly | Passed |
| 19 | Remove cart item | Product is removed from cart | Passed |
| 20 | Add product to wishlist | Product appears in wishlist | Passed |
| 21 | Move wishlist product to cart | Product moves successfully | Passed |
| 22 | Add product to repeat-order list | Product appears in repeat-order list | Passed |
| 23 | Update repeat-order frequency | Weekly, two-week, monthly, and two-month options save correctly | Passed |
| 24 | Add repeat-order list to cart | Available products are added to cart | Passed |
| 25 | Open care bundles | Puppy, cat, and grooming bundles are displayed | Passed |
| 26 | Add complete care bundle to cart | Bundle products are added to cart | Passed |
| 27 | Buy Now checkout | Single product opens directly in checkout | Passed |
| 28 | Normal cart checkout | Cart products open in checkout | Passed |
| 29 | Free delivery rule | Delivery is free on orders of Rs. 3,000 or more | Passed |
| 30 | Cash on Delivery order | Order is placed successfully | Passed |
| 31 | Order tracking | Customer can view order status and details | Passed |
| 32 | Order cancellation | Pending or confirmed order can be cancelled | Passed |
| 33 | Stock after order | Product stock decreases after order placement | Passed |
| 34 | Stock after cancellation | Product stock is restored after cancellation | Passed |
| 35 | Customer order notification | Customer receives order notification | Passed |
| 36 | Admin order notification | Admin receives new-order notification | Passed |
| 37 | Admin updates order status | Customer receives status notification | Passed |
| 38 | Review after delivered order | Customer can submit rating and pet-acceptance rating | Passed |
| 39 | Admin approves review | Approved review becomes visible | Passed |
| 40 | Profile picture upload | Choose File uploads profile picture | Passed |
| 41 | Navbar profile picture | Uploaded picture appears in navbar | Passed |
| 42 | Add pet profile | Pet name, type, breed, life stage, size, weight, flavor, and health notes save correctly | Passed |
| 43 | Pet picture upload | Choose File uploads pet picture | Passed |
| 44 | Add delivery address | Address saves successfully | Passed |
| 45 | Set default address | Only selected address remains default | Passed |
| 46 | Change password | Password changes with eye-icon support | Passed |
| 47 | Admin dashboard | Users, products, pets, orders, sales, low stock, and near-expiry data are displayed | Passed |
| 48 | Admin adds product | Product is created with image upload | Passed |
| 49 | Admin updates product | Product price, stock, image, and pet details update correctly | Passed |
| 50 | Admin manages categories | Categories can be created, updated, and deleted when empty | Passed |
| 51 | Admin manages customers | Customer orders, pets, spending, and lock status are displayed | Passed |
| 52 | Admin reports | Product-wise, category-wise, and order-status reports are displayed | Passed |
| 53 | Docker website | PetPals opens through Docker at localhost:8082 | Passed |
| 54 | GitHub Actions | Build, tests, and Docker image publish complete successfully | Passed |
| 55 | Mobile responsive layout | Website works without horizontal scrolling | Passed |

## Admin Testing Summary

The admin panel was tested for dashboard statistics, product management,
category management, order-status updates, customer management, review
moderation, low-stock warnings, near-expiry warnings, and sales reports.

## Conclusion

PetPals successfully supports guest browsing, customer registration and login,
pet profiles, product search and filters, cart, wishlist, repeat-order list,
care bundles, Buy Now, Cash on Delivery checkout, order tracking,
notifications, reviews, customer profile management, and a complete admin
panel. Automated tests, Docker, and GitHub Actions were also verified.