module CartRemove

open Models

/// The result of trying to remove a product from the cart.
type RemoveResult =
    | Removed of Cart        // success: the new cart without the item
    | NotInCart of string    // the item name was not found in the cart
