module Catalog

open System
open Models

let private products: Product list =
    [ { Name = "Wireless Mouse"
        Price = 24.99M
        Description = "Rechargeable mouse with quiet clicks" }
      { Name = "Mechanical Keyboard"
        Price = 79.99M
        Description = "Compact keyboard with tactile switches" }
      { Name = "USB-C Hub"
        Price = 39.99M
        Description = "Seven-port hub with HDMI and card reader" }
      { Name = "Noise-Canceling Headphones"
        Price = 149.99M
        Description = "Over-ear headphones with active noise canceling" }
      { Name = "Portable SSD 1TB"
        Price = 109.99M
        Description = "Pocket-sized solid-state drive" }
      { Name = "27-inch Monitor"
        Price = 229.99M
        Description = "QHD display with an adjustable stand" }
      { Name = "1080p Webcam"
        Price = 49.99M
        Description = "Full HD webcam with built-in microphone" }
      { Name = "Laptop Stand"
        Price = 34.99M
        Description = "Foldable aluminum stand for laptops" }
      { Name = "Bluetooth Speaker"
        Price = 59.99M
        Description = "Portable speaker with twelve-hour battery life" }
      { Name = "USB-C Charger"
        Price = 32.99M
        Description = "65-watt wall charger with two ports" }
      { Name = "Ergonomic Office Chair"
        Price = 289.99M
        Description = "Adjustable chair with lumbar support" }
      { Name = "LED Desk Lamp"
        Price = 44.99M
        Description = "Dimmable desk lamp with USB charging port" } ]

let allProducts () = products

let findProduct (name: string) =
    products
    |> List.tryFind (fun product -> String.Equals(product.Name, name, StringComparison.OrdinalIgnoreCase))
