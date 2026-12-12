module AddToCartView

open System.Windows.Forms
open Models

let createView (initialCart: Cart) (onCartUpdated: Cart -> unit) : Control =

    let mutable currentCart = initialCart

    let panel = new FlowLayoutPanel()
    panel.Dock <- DockStyle.Top
    panel.Height <- 100
    panel.Padding <- Padding(10)

    let title = new Label()
    title.Text <- "Add Product to Cart:"
    title.AutoSize <- true

    let nameBox = new TextBox()
    nameBox.Width <- 200
    nameBox.PlaceholderText <- "Enter product name"

    let addButton = new Button()
    addButton.Text <- "Add to Cart"
    addButton.AutoSize <- true

    addButton.Click.Add(fun _ ->
        let productName = nameBox.Text.Trim()

        if productName = "" then
            MessageBox.Show("Please enter a product name.") |> ignore
        else
            match CartAdd.addToCart productName currentCart with
            | CartAdd.Added newCart ->
                currentCart <- newCart
                onCartUpdated newCart
                MessageBox.Show(productName + " added successfully!") |> ignore
                nameBox.Clear()

            | CartAdd.NotFound name ->
                MessageBox.Show(name + " was not found in the catalog.") |> ignore
    )

    panel.Controls.Add(title)
    panel.Controls.Add(nameBox)
    panel.Controls.Add(addButton)

    panel :> Control