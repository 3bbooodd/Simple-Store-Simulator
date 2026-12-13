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

let createCartPanel () : Control * (Cart -> unit) * (unit -> string option) =

    let background = Color.FromArgb(243, 246, 250)
    let navy = Color.FromArgb(30, 55, 90)
    let muted = Color.FromArgb(120, 132, 148)
    let blue = Color.FromArgb(225, 239, 252)
    let shadow = Color.FromArgb(226, 233, 242)
    let selectedBackground = Color.FromArgb(175, 215, 248)

    let panel = new Panel()
    panel.Dock <- DockStyle.Fill
    panel.BackColor <- background
    panel.Padding <- Padding(20)

    let mutable selectedName: string option = None
    let mutable selectedWrapper: Panel option = None
    let mutable selectedButton: Button option = None

    let selectCard (wrapper: Panel) (button: Button) (name: string) =
        match selectedWrapper, selectedButton with
        | Some previousWrapper, Some previousButton ->
            previousWrapper.BackColor <- shadow
            previousWrapper.BorderStyle <- BorderStyle.None
            previousButton.Text <- "Select"
        | _ -> ()

        selectedName <- Some name
        selectedWrapper <- Some wrapper
        selectedButton <- Some button
        wrapper.BackColor <- selectedBackground
        wrapper.BorderStyle <- BorderStyle.FixedSingle
        button.Text <- "Selected"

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

    let cardsPanel = new FlowLayoutPanel()
    cardsPanel.Dock <- DockStyle.Fill
    cardsPanel.FlowDirection <- FlowDirection.TopDown
    cardsPanel.WrapContents <- false
    cardsPanel.AutoScroll <- true
    cardsPanel.Padding <- Padding(8, 8, 8, 8)
    cardsPanel.BackColor <- background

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
        card.Padding <- Padding(8)

        let selectButton = new Button()
        selectButton.Text <- "Select"
        selectButton.Size <- Size(84, 30)
        selectButton.Location <- Point(8, 16)
        selectButton.FlatStyle <- FlatStyle.Flat
        selectButton.FlatAppearance.BorderSize <- 0
        selectButton.BackColor <- blue
        selectButton.ForeColor <- Color.FromArgb(35, 125, 195)
        selectButton.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        selectButton.Click.Add(fun _ -> selectCard wrapper selectButton name)

        let productName = new Label()
        productName.Text <- name
        productName.Location <- Point(104, 6)
        productName.Size <- Size(max 120 (wrapper.Width - 220), 30)
        productName.Font <- new Font("Segoe UI", 11.0f, FontStyle.Bold)
        productName.ForeColor <- Color.FromArgb(35, 40, 48)
        productName.TextAlign <- ContentAlignment.MiddleLeft
        productName.AutoEllipsis <- true

        let price = new Label()
        price.Text <-
            match Catalog.findProduct name with
            | Some product -> sprintf "each $%M" product.Price
            | None -> "Price unavailable"

        price.Location <- Point(104, 39)
        price.Size <- Size(190, 22)
        price.Font <- new Font("Segoe UI", 10.0f)
        price.ForeColor <- muted
        price.TextAlign <- ContentAlignment.MiddleLeft

        let quantity = new Label()
        quantity.Text <- sprintf "Qty: %d" qty
        quantity.AutoSize <- true
        quantity.BackColor <- blue
        quantity.ForeColor <- Color.FromArgb(35, 125, 195)
        quantity.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        quantity.Padding <- Padding(7, 5, 7, 5)
        quantity.Location <- Point(wrapper.Width - 96, 25)

        let tooltip = new ToolTip()
        tooltip.SetToolTip(card, formatCartLine (name, qty))

        card.Controls.Add(selectButton)
        card.Controls.Add(quantity)
        card.Controls.Add(price)
        card.Controls.Add(productName)

        let clickableControls: Control list =
            [ wrapper :> Control
              card :> Control
              quantity :> Control
              productName :> Control
              price :> Control ]

        clickableControls
        |> List.iter (fun control ->
            control.Cursor <- Cursors.Hand
            control.Click.Add(fun _ -> selectCard wrapper selectButton name))

        wrapper.Controls.Add(card)
        wrapper

    let refreshCart (cart: Cart) =

        selectedName <- None
        selectedWrapper <- None
        selectedButton <- None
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

    refreshCart []

    panel.Controls.Add(emptyPanel)
    panel.Controls.Add(cardsPanel)
    panel.Controls.Add(header)

    let getSelectedName () = selectedName

    (panel :> Control), refreshCart, getSelectedName
