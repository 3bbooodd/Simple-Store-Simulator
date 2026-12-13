module Checkout

open Models

// Calculate the total price of all products in the cart
let calculateTotal (cart: Cart) : decimal =
    cart
    |> List.sumBy (fun name ->
        match Catalog.findProduct name with
        | Some product -> product.Price
        | None -> 0M
    )

// Create receipt lines for the cart
let receiptLines (cart: Cart) : string list =
    cart
    |> List.countBy id
    |> List.map (fun (name, quantity) ->
        match Catalog.findProduct name with
        | Some product ->
            let subtotal = product.Price * decimal quantity
            sprintf "%s x%d - $%M" name quantity subtotal
        | None ->
            sprintf "%s x%d - Product not found" name quantity
    )

// Create the checkout summary
let checkoutSummary (cart: Cart) : string =
    if List.isEmpty cart then
        "Your cart is empty!"
    else
        let lines = receiptLines cart
        let total = calculateTotal cart

        String.concat "\n" (
            ["===== RECEIPT ====="]
            @ lines
            @ ["-------------------"
               sprintf "Total: $%M" total]
        )
