using System.Globalization;
using Microsoft.Data.Sqlite;
using UrbanStylePOS.Models;
using UrbanStylePOS.Services;

namespace UrbanStylePOS.Data;

// All SQL is in this class. Money is saved as INTEGER (whole so'm), not REAL,
// because REAL can lose small parts of a number.
public class Database
{
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";
    private readonly string _connectionString;

    public Database(string filePath)
    {
        _connectionString = $"Data Source={filePath}";
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public void CreateTables()
    {
        using var db = Open();
        var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS products (
                id         INTEGER PRIMARY KEY,
                name       TEXT NOT NULL,
                category   TEXT NOT NULL,
                size       TEXT NOT NULL,
                price      INTEGER NOT NULL,
                stock      INTEGER NOT NULL CHECK (stock >= 0),
                image_file TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS sales (
                id             INTEGER PRIMARY KEY AUTOINCREMENT,
                created_at     TEXT NOT NULL,
                payment_method TEXT NOT NULL,
                subtotal       INTEGER NOT NULL,
                discount       INTEGER NOT NULL,
                total          INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS sale_items (
                id           INTEGER PRIMARY KEY AUTOINCREMENT,
                sale_id      INTEGER NOT NULL REFERENCES sales(id),
                product_id   INTEGER NOT NULL REFERENCES products(id),
                product_name TEXT NOT NULL,
                quantity     INTEGER NOT NULL,
                price        INTEGER NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    // first run: the products table is empty, so fill it with demo products
    public void AddSampleProductsIfEmpty()
    {
        using var db = Open();
        var count = db.CreateCommand();
        count.CommandText = "SELECT COUNT(*) FROM products";
        if ((long)count.ExecuteScalar()! > 0)
            return;

        foreach (var p in SampleProducts.GetAll())
        {
            var cmd = db.CreateCommand();
            cmd.CommandText = """
                INSERT INTO products (id, name, category, size, price, stock, image_file)
                VALUES ($id, $name, $category, $size, $price, $stock, $image)
                """;
            cmd.Parameters.AddWithValue("$id", p.Id);
            cmd.Parameters.AddWithValue("$name", p.Name);
            cmd.Parameters.AddWithValue("$category", p.Category);
            cmd.Parameters.AddWithValue("$size", p.Size);
            cmd.Parameters.AddWithValue("$price", (long)p.Price);
            cmd.Parameters.AddWithValue("$stock", p.Stock);
            cmd.Parameters.AddWithValue("$image", p.ImageFile);
            cmd.ExecuteNonQuery();
        }
    }

    public List<Product> GetProducts()
    {
        using var db = Open();
        var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT id, name, category, size, price, stock, image_file FROM products ORDER BY id";

        var products = new List<Product>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Category = reader.GetString(2),
                Size = reader.GetString(3),
                Price = reader.GetInt64(4),
                Stock = reader.GetInt32(5),
                ImageFile = reader.GetString(6),
            });
        }
        return products;
    }

    // Saves the sale, its items and the new stock in ONE transaction:
    // if something fails in the middle, nothing is saved.
    public int SaveSale(Cart cart, string paymentMethod)
    {
        if (cart.IsEmpty)
            throw new InvalidOperationException("Cart is empty");

        using var db = Open();
        using var transaction = db.BeginTransaction();

        var sale = db.CreateCommand();
        sale.CommandText = """
            INSERT INTO sales (created_at, payment_method, subtotal, discount, total)
            VALUES ($date, $method, $subtotal, $discount, $total);
            SELECT last_insert_rowid();
            """;
        sale.Parameters.AddWithValue("$date", DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture));
        sale.Parameters.AddWithValue("$method", paymentMethod);
        sale.Parameters.AddWithValue("$subtotal", (long)cart.Subtotal);
        sale.Parameters.AddWithValue("$discount", (long)cart.Discount);
        sale.Parameters.AddWithValue("$total", (long)cart.Total);
        int saleId = Convert.ToInt32(sale.ExecuteScalar());

        foreach (var item in cart.Items)
        {
            var line = db.CreateCommand();
            line.CommandText = """
                INSERT INTO sale_items (sale_id, product_id, product_name, quantity, price)
                VALUES ($sale, $product, $name, $qty, $price)
                """;
            line.Parameters.AddWithValue("$sale", saleId);
            line.Parameters.AddWithValue("$product", item.Product.Id);
            line.Parameters.AddWithValue("$name", item.Product.Name);
            line.Parameters.AddWithValue("$qty", item.Quantity);
            line.Parameters.AddWithValue("$price", (long)item.Product.Price);
            line.ExecuteNonQuery();

            // "stock >= $qty" protects us from selling more than we have
            var stock = db.CreateCommand();
            stock.CommandText = "UPDATE products SET stock = stock - $qty WHERE id = $id AND stock >= $qty";
            stock.Parameters.AddWithValue("$qty", item.Quantity);
            stock.Parameters.AddWithValue("$id", item.Product.Id);
            if (stock.ExecuteNonQuery() == 0)
                throw new InvalidOperationException($"Not enough \"{item.Product.Name}\" in stock");
        }

        transaction.Commit();
        return saleId;
    }

    public List<Sale> GetSalesForDay(DateTime day)
    {
        using var db = Open();
        var cmd = db.CreateCommand();
        cmd.CommandText = """
            SELECT s.id, s.created_at, s.payment_method, s.subtotal, s.discount, s.total,
                   i.product_name, i.quantity, i.price
            FROM sales s
            JOIN sale_items i ON i.sale_id = s.id
            WHERE date(s.created_at) = $day
            ORDER BY s.id DESC, i.id
            """;
        cmd.Parameters.AddWithValue("$day", day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

        var sales = new List<Sale>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            var sale = sales.FirstOrDefault(s => s.Id == id);
            if (sale == null)
            {
                sale = new Sale
                {
                    Id = id,
                    CreatedAt = DateTime.ParseExact(reader.GetString(1), DateFormat, CultureInfo.InvariantCulture),
                    PaymentMethod = reader.GetString(2),
                    Subtotal = reader.GetInt64(3),
                    Discount = reader.GetInt64(4),
                    Total = reader.GetInt64(5),
                };
                sales.Add(sale);
            }
            sale.Lines.Add(new SaleLine
            {
                ProductName = reader.GetString(6),
                Quantity = reader.GetInt32(7),
                Price = reader.GetInt64(8),
            });
        }
        return sales;
    }
}
