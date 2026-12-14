# Simple Store Simulator

An F# Windows Forms store simulator for browsing a product catalog, adding and removing products, viewing cart quantities, and checking out with a receipt total.

## Run

```powershell
dotnet run
```

## Features

- Browse the 12 catalog products with their prices and descriptions.
- Add a product from the selected catalog row or by entering its name.
- Select a cart card and remove one occurrence of that product.
- View grouped quantities and prices in the cart.
- Open a checkout summary with receipt lines and the total.

## Team responsibilities

| Member | Responsibility | Main files | Branch |
| --- | --- | --- | --- |
| 1 | Data model and catalog | Models.fs, Catalog.fs | feature/catalog |
| 2 | Browse products | BrowseView.fs | feature/browse |
| 3 | Add to cart | CartAdd.fs, AddToCartView.fs | feature/add-to-cart |
| 4 | Remove from cart | CartRemove.fs | feature/remove-from-cart |
| 5 | View cart | CartView.fs | feature/view-cart |
| 6 | Checkout | Checkout.fs | feature/checkout |
| 7 | Main GUI and integration | MainForm.fs, Program.fs, README.md | feature/main-gui |

## Screenshot

![Store Simulator main window](screenshots/store-simulator.png)
