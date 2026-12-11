module CartView

open System.Drawing
open System.Windows.Forms
open Models

let cartSummary (cart: Cart) : (string * int) list =
    cart |> List.countBy id

let formatCartLine (name: string, qty: int) : string =
    match Catalog.findProduct name with
    | Some product ->
        sprintf "%s | $%M each | Quantity: %d"
            product.Name product.Price qty
    | None ->
        sprintf "%s | Price unavailable | Quantity: %d"
            name qty

let createCartPanel () : Control * (Cart -> unit) =

    let background = Color.FromArgb(243, 246, 250)
    let navy = Color.FromArgb(30, 55, 90)
    let muted = Color.FromArgb(120, 132, 148)
    let blue = Color.FromArgb(225, 239, 252)
    let shadow = Color.FromArgb(226, 233, 242)

    let panel = new Panel()
    panel.Dock <- DockStyle.Fill
    panel.BackColor <- background
    panel.Padding <- Padding(20)

    // Header
    let header = new Panel()
    header.Dock <- DockStyle.Top
    header.Height <- 95
    header.BackColor <- background

    let title = new Label()
    title.Text <- "Shopping Cart"
    title.Dock <- DockStyle.Top
    title.Height <- 55
    title.Font <- new Font("Segoe UI", 21.0f, FontStyle.Bold)
    title.ForeColor <- navy
    title.TextAlign <- ContentAlignment.MiddleCenter

    let subtitle = new Label()
    subtitle.Text <- "Your selected products"
    subtitle.Dock <- DockStyle.Top
    subtitle.Height <- 28
    subtitle.Font <- new Font("Segoe UI", 10.0f)
    subtitle.ForeColor <- muted
    subtitle.TextAlign <- ContentAlignment.MiddleCenter

    header.Controls.Add(subtitle)
    header.Controls.Add(title)

    // Products container
    let cardsPanel = new FlowLayoutPanel()
    cardsPanel.Dock <- DockStyle.Fill
    cardsPanel.FlowDirection <- FlowDirection.TopDown
    cardsPanel.WrapContents <- false
    cardsPanel.AutoScroll <- true
    cardsPanel.Padding <- Padding(8, 8, 8, 8)
    cardsPanel.BackColor <- background

    // Empty cart view
    let emptyPanel = new Panel()
    emptyPanel.Dock <- DockStyle.Fill
    emptyPanel.BackColor <- Color.White

    let emptyIcon = new Label()
    emptyIcon.Text <- "🛒"
    emptyIcon.Dock <- DockStyle.Top
    emptyIcon.Height <- 85
    emptyIcon.Font <- new Font("Segoe UI Emoji", 27.0f)
    emptyIcon.ForeColor <- muted
    emptyIcon.TextAlign <- ContentAlignment.BottomCenter

    let emptyLabel = new Label()
    emptyLabel.Text <- "Your cart is empty!"
    emptyLabel.Dock <- DockStyle.Top
    emptyLabel.Height <- 55
    emptyLabel.Font <- new Font("Segoe UI", 15.0f, FontStyle.Bold)
    emptyLabel.ForeColor <- muted
    emptyLabel.TextAlign <- ContentAlignment.MiddleCenter

    emptyPanel.Controls.Add(emptyLabel)
    emptyPanel.Controls.Add(emptyIcon)

    // Create a product card
    let createProductCard (name: string) (qty: int) =

        let wrapper = new Panel()
        wrapper.Height <- 98
        wrapper.Width <- max 250 (cardsPanel.ClientSize.Width - 35)
        wrapper.BackColor <- shadow
        wrapper.Padding <- Padding(0, 0, 3, 3)
        wrapper.Margin <- Padding(0, 0, 0, 13)

        let card = new Panel()
        card.Dock <- DockStyle.Fill
        card.BackColor <- Color.White
        card.Padding <- Padding(16)

        let quantity = new Label()
        quantity.Text <- sprintf "Qty: %d" qty
        quantity.AutoSize <- true
        quantity.BackColor <- blue
        quantity.ForeColor <- Color.FromArgb(35, 125, 195)
        quantity.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        quantity.Padding <- Padding(7, 5, 7, 5)
        quantity.Location <- Point(16, 25)

        let productName = new Label()
        productName.Text <- name
        productName.Dock <- DockStyle.Top
        productName.Height <- 35
        productName.Font <- new Font("Segoe UI", 11.0f, FontStyle.Bold)
        productName.ForeColor <- Color.FromArgb(35, 40, 48)
        productName.TextAlign <- ContentAlignment.MiddleRight

        let price = new Label()
        price.Text <-
            match Catalog.findProduct name with
            | Some product -> sprintf "each $%M" product.Price
            | None -> "Price unavailable"

        price.Dock <- DockStyle.Top
        price.Height <- 28
        price.Font <- new Font("Segoe UI", 10.0f)
        price.ForeColor <- muted
        price.TextAlign <- ContentAlignment.MiddleRight

        let tooltip = new ToolTip()
        tooltip.SetToolTip(card, formatCartLine (name, qty))

        card.Controls.Add(quantity)
        card.Controls.Add(price)
        card.Controls.Add(productName)

        wrapper.Controls.Add(card)
        wrapper

    // Refresh cart contents
    let refreshCart (cart: Cart) =

        cardsPanel.Controls.Clear()

        match cartSummary cart with
        | [] ->
            cardsPanel.Visible <- false
            emptyPanel.Visible <- true

        | items ->
            emptyPanel.Visible <- false
            cardsPanel.Visible <- true

            items
            |> List.iter (fun (name, qty) ->
                let card = createProductCard name qty
                cardsPanel.Controls.Add(card))

    // Initialize empty cart
    refreshCart []

    panel.Controls.Add(emptyPanel)
    panel.Controls.Add(cardsPanel)
    panel.Controls.Add(header)

    (panel :> Control), refreshCart