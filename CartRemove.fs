module CartRemove

open System
open Models

/// The result of trying to remove a product from the cart.
type RemoveResult =
    | Removed of Cart        // success: the new cart without the item
    | NotInCart of string    // the item name was not found in the cart
    | EmptyCart              // there is nothing in the cart to remove

/// Removes ONE occurrence of the product name from the cart.
/// The original cart is never changed: a new list is returned.
let removeFromCart (name: string) (cart: Cart) : RemoveResult =
    match cart with
    | [] -> EmptyCart
    | _ ->
        match List.tryFindIndex (fun n -> String.Equals(n, name, StringComparison.OrdinalIgnoreCase)) cart with
        | Some i ->
            Removed (cart
                     |> List.indexed
                     |> List.filter (fun (j, _) -> j <> i)
                     |> List.map snd)
        | None -> NotInCart name

/// A message the GUI can show for each result.
let removeMessage (result: RemoveResult) : string =
    match result with
    | Removed _ -> "Item removed from the cart."
    | NotInCart name -> sprintf "\"%s\" is not in the cart." name
    | EmptyCart -> "Your cart is empty."
