# StoreSimulator

StoreSimulator is an F# Windows Forms desktop store simulator foundation with a product catalog and placeholder modules for cart, browsing, checkout, and the main form.

Run with `dotnet run`.

## Files

- `StoreSimulator.fsproj`: Windows Forms project and compile order
- `Models.fs`: product and cart types
- `Catalog.fs`: product list and lookup
- `CartAdd.fs`, `CartRemove.fs`, `CartView.fs`, `Checkout.fs`, `BrowseView.fs`, `MainForm.fs`: placeholder modules
- `Program.fs`: Windows Forms entry point
