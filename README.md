# Urban Style POS

A simple **point of sale** (cashier) desktop app for a clothing store, made with **C# and WPF**. The cashier finds products, adds them to the cart, gives a discount and takes payment. Every sale is saved to a SQLite database and a receipt is shown.

![Urban Style POS](docs/screenshot.png)

## Features

- Product cards with photos, price and stock
- Search by name and filter by category
- Cart: + / − buttons, remove, item count
- Discount 0–20% (rounded to whole so'm)
- Payment by cash or card
- Sale is saved in **one transaction**: sale, sale items and new stock, or nothing
- Stock check: you can't sell more than you have, out of stock items can't be added
- Receipt window with a Print button
- "Today's sales" report: revenue, number of sales, cash vs card, best seller
- Uzbek number and date format (`1 276 000 so'm`, `12-dekabr, 2026`)
- 17 xUnit tests

## Tech

C#, .NET 10, WPF (XAML), SQLite (`Microsoft.Data.Sqlite`), xUnit

## How to run

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/ochiloff-ai/urban-style.git
cd urban-style
dotnet run --project UrbanStylePOS
```

Or open `UrbanStyle.sln` in Visual Studio and press F5.

On the first run the app creates `urbanstyle.db` next to the `.exe` and fills it with 16 demo products. Delete this file to start again with full stock.

## Run tests

```bash
dotnet test
```

## Project structure

```
UrbanStylePOS/
  Models/          Product, CartItem, Sale, SaleLine
  Services/Cart.cs cart math: add, decrease, discount, total
  Data/
    Database.cs    all SQL: tables, products, save sale, sales of a day
    SampleProducts.cs
  Images/          product photos (see CREDITS.md)
  MainWindow       products + cart
  ReceiptWindow    receipt after payment
  SalesReportWindow
UrbanStylePOS.Tests/
  CartTests.cs
  DatabaseTests.cs
```

## Database

| Table | Columns |
|---|---|
| products | id, name, category, size, price, stock, image_file |
| sales | id, created_at, payment_method, subtotal, discount, total |
| sale_items | id, sale_id, product_id, product_name, quantity, price |

Money is stored as `INTEGER` (whole so'm). `sale_items` keeps the product name and price at the time of the sale, so old receipts don't change if a price changes later.

## Next ideas

- Add / edit products from the app (now only demo products)
- Search by barcode
- Sales report for any date range

Product photos are from [Unsplash](https://unsplash.com), see `UrbanStylePOS/Images/CREDITS.md`.
