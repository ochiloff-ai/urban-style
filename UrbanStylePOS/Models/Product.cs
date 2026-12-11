namespace UrbanStylePOS.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Size { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public string PriceText => $"{Price:N0} so'm";
    public bool InStock => Stock > 0;
    public string StockText => InStock ? $"{Stock} left" : "Out of stock";
}
