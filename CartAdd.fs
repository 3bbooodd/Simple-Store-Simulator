module CartAdd

open Models

type AddResult =
    | Added of Cart
    | NotFound of string

let addToCart (name: string) (cart: Cart) : AddResult =
    match Catalog.findProduct name with
    | Some p ->
        Added (cart @ [ p.Name ])
    | None ->
        NotFound name