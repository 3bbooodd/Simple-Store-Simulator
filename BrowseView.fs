
module BrowseView

open System.Windows.Forms
open Models

// 1. Format product information
let formatProduct (p: Product) : string =
    sprintf "%s - $%M : %s" p.Name p.Price p.Description


// 2. Create the products ListView
let createBrowsePanel (products: Product list) : Panel * ListView =

    let panel = new Panel()
    panel.Dock <- DockStyle.Fill

    let listView = new ListView()
    listView.Dock <- DockStyle.Fill
    listView.View <- View.Details
    listView.FullRowSelect <- true
    listView.GridLines <- true
    listView.MultiSelect <- false

    // Create columns
    listView.Columns.Add("Name", 180) |> ignore
    listView.Columns.Add("Price", 100) |> ignore
    listView.Columns.Add("Description", 350) |> ignore

    // Display products
    products
    |> List.iter (fun product ->
        let item = new ListViewItem(product.Name)
        item.SubItems.Add(sprintf "$%M" product.Price) |> ignore
        item.SubItems.Add(product.Description) |> ignore
        listView.Items.Add(item) |> ignore
    )

    panel.Controls.Add(listView)

    panel, listView


// 3. Get selected product name
let selectedProductName (listView: ListView) : string option =

    if listView.SelectedItems.Count > 0 then
        Some listView.SelectedItems.[0].Text
    else
        None


// 4. Refresh products
let refreshProducts (listView: ListView) (products: Product list) =

    listView.Items.Clear()

    products
    |> List.iter (fun product ->
        let item = new ListViewItem(product.Name)
        item.SubItems.Add(sprintf "$%M" product.Price) |> ignore
        item.SubItems.Add(product.Description) |> ignore
        listView.Items.Add(item) |> ignore
    )
