
module BrowseView

open System.Windows.Forms
open Models

let formatProduct (p: Product) : string =
    sprintf "%s - $%M : %s" p.Name p.Price p.Description


let createBrowsePanel (products: Product list) : Panel * ListView =

    let panel = new Panel()
    panel.Dock <- DockStyle.Fill

    let listView = new ListView()
    listView.Dock <- DockStyle.Fill
    listView.View <- View.Details
    listView.FullRowSelect <- true
    listView.GridLines <- true
    listView.MultiSelect <- false

    listView.Columns.Add("Name", 180) |> ignore
    listView.Columns.Add("Price", 100) |> ignore
    listView.Columns.Add("Description", 350) |> ignore

    products
    |> List.iter (fun product ->
        let item = new ListViewItem(product.Name)
        item.SubItems.Add(sprintf "$%M" product.Price) |> ignore
        item.SubItems.Add(product.Description) |> ignore
        listView.Items.Add(item) |> ignore
    )

    panel.Controls.Add(listView)

    panel, listView


let selectedProductName (listView: ListView) : string option =

    if listView.SelectedItems.Count > 0 then
        Some listView.SelectedItems.[0].Text
    else
        None


let refreshProducts (listView: ListView) (products: Product list) =

    listView.Items.Clear()

    products
    |> List.iter (fun product ->
        let item = new ListViewItem(product.Name)
        item.SubItems.Add(sprintf "$%M" product.Price) |> ignore
        item.SubItems.Add(product.Description) |> ignore
        listView.Items.Add(item) |> ignore
    )
