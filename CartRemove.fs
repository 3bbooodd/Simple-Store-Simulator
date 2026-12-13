module CartRemove

open System
open System.Windows.Forms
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

/// Builds the Remove button for the main form.
/// getSelectedName: the product name selected in the cart list (None if nothing is selected)
/// getCart: the current cart (kept in MainForm)
/// onRemoved: called with the new cart so MainForm can store it and refresh the cart view
let createRemoveButton (getSelectedName: unit -> string option)
                       (getCart: unit -> Cart)
                       (onRemoved: Cart -> unit) : Button =
    let button = new Button(Text = "Remove", Width = 120, Height = 32)
    button.Click.Add(fun _ ->
        match getCart (), getSelectedName () with
        | [], _ ->
            MessageBox.Show(removeMessage EmptyCart) |> ignore
        | _, None ->
            MessageBox.Show("Select an item in the cart first.") |> ignore
        | cart, Some name ->
            match removeFromCart name cart with
            | Removed newCart -> onRemoved newCart
            | other -> MessageBox.Show(removeMessage other) |> ignore)
    button
