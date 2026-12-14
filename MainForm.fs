module MainForm

open System.Drawing
open System.Windows.Forms
open Models

let create () : Form =
    let form = new Form()
    form.Text <- "Store Simulator"
    form.StartPosition <- FormStartPosition.CenterScreen
    form.MinimumSize <- Size(1120, 760)
    form.Size <- Size(1280, 820)
    form.BackColor <- Color.FromArgb(246, 248, 252)
    form.Font <- new Font("Segoe UI", 10.0f)

    let mutable cart: Cart = []

    let cartPanel, refreshCart, getSelectedCartItem = CartView.createCartPanel()

    let updateCart (newCart: Cart) =
        cart <- newCart
        refreshCart cart

    let browsePanel, productsListView =
        BrowseView.createBrowsePanel (Catalog.allProducts ())

    let addFromBrowseButton = new Button()
    addFromBrowseButton.Text <- "Add selected product"
    addFromBrowseButton.Dock <- DockStyle.Fill
    addFromBrowseButton.BackColor <- Color.FromArgb(45, 120, 196)
    addFromBrowseButton.ForeColor <- Color.White
    addFromBrowseButton.FlatStyle <- FlatStyle.Flat
    addFromBrowseButton.FlatAppearance.BorderSize <- 0
    addFromBrowseButton.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
    addFromBrowseButton.Margin <- Padding(6)

    addFromBrowseButton.Click.Add(fun _ ->
        match BrowseView.selectedProductName productsListView with
        | None ->
            MessageBox.Show(
                "Select a product from the list first.",
                "Store Simulator",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            ) |> ignore
        | Some name ->
            match CartAdd.addToCart name cart with
            | CartAdd.Added newCart ->
                updateCart newCart
                MessageBox.Show(
                    name + " added successfully!",
                    "Store Simulator",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                ) |> ignore
            | CartAdd.NotFound missingName ->
                MessageBox.Show(
                    missingName + " was not found in the catalog.",
                    "Store Simulator",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                ) |> ignore
    )

    let addByNamePanel =
        AddToCartView.createView (fun () -> cart) updateCart

    let removeButton =
        CartRemove.createRemoveButton
            getSelectedCartItem
            (fun () -> cart)
            updateCart

    removeButton.Dock <- DockStyle.Fill
    removeButton.BackColor <- Color.FromArgb(226, 91, 91)
    removeButton.ForeColor <- Color.White
    removeButton.FlatStyle <- FlatStyle.Flat
    removeButton.FlatAppearance.BorderSize <- 0
    removeButton.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
    removeButton.Margin <- Padding(6)

    let checkoutButton = new Button()
    checkoutButton.Text <- "Checkout"
    checkoutButton.Dock <- DockStyle.Fill
    checkoutButton.BackColor <- Color.FromArgb(44, 151, 105)
    checkoutButton.ForeColor <- Color.White
    checkoutButton.FlatStyle <- FlatStyle.Flat
    checkoutButton.FlatAppearance.BorderSize <- 0
    checkoutButton.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
    checkoutButton.Margin <- Padding(6)

    checkoutButton.Click.Add(fun _ ->
        let summary = Checkout.checkoutSummary cart
        MessageBox.Show(
            summary,
            "Checkout",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        ) |> ignore
    )

    let titleBar = new Panel()
    titleBar.Dock <- DockStyle.Top
    titleBar.Height <- 78
    titleBar.BackColor <- Color.FromArgb(30, 55, 90)
    titleBar.Padding <- Padding(24, 10, 24, 10)

    let title = new Label()
    title.Text <- "Store Simulator"
    title.Dock <- DockStyle.Top
    title.Height <- 34
    title.ForeColor <- Color.White
    title.Font <- new Font("Segoe UI", 20.0f, FontStyle.Bold)

    let subtitle = new Label()
    subtitle.Text <- "Browse products, build your cart, and check out."
    subtitle.Dock <- DockStyle.Top
    subtitle.Height <- 26
    subtitle.ForeColor <- Color.FromArgb(215, 226, 241)
    subtitle.Font <- new Font("Segoe UI", 10.0f)

    titleBar.Controls.Add(subtitle)
    titleBar.Controls.Add(title)

    let body = new TableLayoutPanel()
    body.Dock <- DockStyle.Fill
    body.Padding <- Padding(18)
    body.ColumnCount <- 2
    body.RowCount <- 1
    body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56.0f)) |> ignore
    body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.0f)) |> ignore
    body.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let browseLayout = new TableLayoutPanel()
    browseLayout.Dock <- DockStyle.Fill
    browseLayout.ColumnCount <- 1
    browseLayout.RowCount <- 4
    browseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42.0f)) |> ignore
    browseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 106.0f)) |> ignore
    browseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54.0f)) |> ignore
    browseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let browseTitle = new Label()
    browseTitle.Text <- "Products"
    browseTitle.Dock <- DockStyle.Fill
    browseTitle.Font <- new Font("Segoe UI", 16.0f, FontStyle.Bold)
    browseTitle.ForeColor <- Color.FromArgb(30, 55, 90)
    browseTitle.TextAlign <- ContentAlignment.MiddleLeft

    browseLayout.Controls.Add(browseTitle, 0, 0)
    browseLayout.Controls.Add(addByNamePanel, 0, 1)
    browseLayout.Controls.Add(addFromBrowseButton, 0, 2)
    browseLayout.Controls.Add(browsePanel, 0, 3)

    let actions = new TableLayoutPanel()
    actions.Dock <- DockStyle.Fill
    actions.ColumnCount <- 2
    actions.RowCount <- 1
    actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
    actions.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    actions.Controls.Add(removeButton, 0, 0)
    actions.Controls.Add(checkoutButton, 1, 0)

    let cartLayout = new TableLayoutPanel()
    cartLayout.Dock <- DockStyle.Fill
    cartLayout.ColumnCount <- 1
    cartLayout.RowCount <- 2
    cartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
    cartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60.0f)) |> ignore
    cartLayout.Controls.Add(cartPanel, 0, 0)
    cartLayout.Controls.Add(actions, 0, 1)

    body.Controls.Add(browseLayout, 0, 0)
    body.Controls.Add(cartLayout, 1, 0)

    form.Controls.Add(body)
    form.Controls.Add(titleBar)
    form
