using UrbanStylePOS.Models;

namespace UrbanStylePOS.Data;

// Demo products. Later they will come from a SQLite database.
public static class SampleProducts
{
    public static List<Product> GetAll() => new()
    {
        new Product { Id = 1,  Name = "Basic T-shirt",     Category = "T-shirts", Size = "M",  Price = 89_000,  Stock = 25, ImageFile = "basic-tshirt.jpg" },
        new Product { Id = 2,  Name = "Oversize T-shirt",  Category = "T-shirts", Size = "L",  Price = 129_000, Stock = 18, ImageFile = "oversize-tshirt.jpg" },
        new Product { Id = 3,  Name = "Polo Shirt",        Category = "T-shirts", Size = "M",  Price = 159_000, Stock = 10, ImageFile = "polo-shirt.jpg" },
        new Product { Id = 4,  Name = "Slim Jeans",        Category = "Pants",    Size = "32", Price = 249_000, Stock = 12, ImageFile = "slim-jeans.jpg" },
        new Product { Id = 5,  Name = "Cargo Pants",       Category = "Pants",    Size = "34", Price = 279_000, Stock = 8, ImageFile = "cargo-pants.jpg" },
        new Product { Id = 6,  Name = "Joggers",           Category = "Pants",    Size = "M",  Price = 199_000, Stock = 15, ImageFile = "joggers.jpg" },
        new Product { Id = 7,  Name = "Hoodie",            Category = "Outerwear", Size = "L", Price = 319_000, Stock = 9, ImageFile = "hoodie.jpg" },
        new Product { Id = 8,  Name = "Denim Jacket",      Category = "Outerwear", Size = "M", Price = 459_000, Stock = 5, ImageFile = "denim-jacket.jpg" },
        new Product { Id = 9,  Name = "Puffer Jacket",     Category = "Outerwear", Size = "XL", Price = 699_000, Stock = 4, ImageFile = "puffer-jacket.jpg" },
        new Product { Id = 10, Name = "White Sneakers",    Category = "Shoes",    Size = "42", Price = 549_000, Stock = 7, ImageFile = "white-sneakers.jpg" },
        new Product { Id = 11, Name = "Running Shoes",     Category = "Shoes",    Size = "43", Price = 629_000, Stock = 6, ImageFile = "running-shoes.jpg" },
        new Product { Id = 12, Name = "Chelsea Boots",     Category = "Shoes",    Size = "41", Price = 799_000, Stock = 2, ImageFile = "chelsea-boots.jpg" },
        new Product { Id = 13, Name = "Baseball Cap",      Category = "Accessories", Size = "-", Price = 79_000, Stock = 20, ImageFile = "baseball-cap.jpg" },
        new Product { Id = 14, Name = "Leather Belt",      Category = "Accessories", Size = "-", Price = 119_000, Stock = 11, ImageFile = "leather-belt.jpg" },
        new Product { Id = 15, Name = "Socks (3 pairs)",   Category = "Accessories", Size = "-", Price = 49_000, Stock = 30, ImageFile = "socks.jpg" },
        new Product { Id = 16, Name = "Backpack",          Category = "Accessories", Size = "-", Price = 349_000, Stock = 0, ImageFile = "backpack.jpg" },
    };
}
