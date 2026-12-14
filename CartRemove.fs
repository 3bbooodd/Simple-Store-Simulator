module CartRemove

open System
open System.Windows.Forms
open Models

type RemoveResult =
    | Removed of Cart
    | NotInCart of string
    | EmptyCart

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

let removeMessage (result: RemoveResult) : string =
    match result with
    | Removed _ -> "Item removed from the cart."
    | NotInCart name -> sprintf "\"%s\" is not in the cart." name
    | EmptyCart -> "Your cart is empty."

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
