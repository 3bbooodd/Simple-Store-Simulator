
module CartView

open System.Drawing
open System.Windows.Forms
open Models

// Count how many times each product appears in the cart
let cartSummary (cart: Cart) : (string * int) list =
    cart |> List.countBy id

// Format each product with its name, price and quantity
let formatCartLine (name: string, qty: int) : string =
    match Catalog.findProduct name with
    | Some product ->
        sprintf "%s | $%M each | Quantity: %d"
            product.Name product.Price qty
    | None ->
        sprintf "%s | Price unavailable | Quantity: %d"
            name qty

// Create the cart panel and return a refresh function
let createCartPanel () : Control * (Cart -> unit) =

    let panel = new Panel()
    panel.Dock <- DockStyle.Fill
    panel.Padding <- Padding(10)

    let header = new Label()
    header.Text <- "Shopping Cart"
    header.Dock <- DockStyle.Top
    header.Height <- 40
    header.Font <- new Font("Arial", 14.0f, FontStyle.Bold)
    header.TextAlign <- ContentAlignment.MiddleCenter

    let cartList = new ListBox()
    cartList.Dock <- DockStyle.Fill
    cartList.Font <- new Font("Arial", 11.0f)
    cartList.HorizontalScrollbar <- true

    panel.Controls.Add(cartList)
    panel.Controls.Add(header)

    // Refresh the cart whenever a new cart is received
    let refreshCart (cart: Cart) =
        cartList.Items.Clear()

        match cartSummary cart with
        | [] ->
            cartList.Items.Add("Your cart is empty!") |> ignore

        | items ->
            items
            |> List.iter (fun item ->
                formatCartLine item
                |> cartList.Items.Add
                |> ignore)

    // Initialize the panel with an empty cart
    refreshCart []

    (panel :> Control), refreshCart
