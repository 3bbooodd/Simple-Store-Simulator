module CartRemove

open System
open Models

/// The result of trying to remove a product from the cart.
type RemoveResult =
    | Removed of Cart        // success: the new cart without the item
    | NotInCart of string    // the item name was not found in the cart

/// Removes ONE occurrence of the product name from the cart.
/// The original cart is never changed: a new list is returned.
let removeFromCart (name: string) (cart: Cart) : RemoveResult =
    match List.tryFindIndex (fun n -> String.Equals(n, name, StringComparison.OrdinalIgnoreCase)) cart with
    | Some i ->
        Removed (cart
                 |> List.indexed
                 |> List.filter (fun (j, _) -> j <> i)
                 |> List.map snd)
    | None -> NotInCart name
