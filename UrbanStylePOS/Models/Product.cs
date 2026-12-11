namespace UrbanStylePOS.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Size { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string ImageFile { get; set; } = "";

    // pack URI = a file that is built into the .exe (see Resource in the .csproj)
    public string ImagePath => $"pack://application:,,,/Images/{ImageFile}";
    public string SizeText => Size == "-" ? Category : $"{Category} · size {Size}";

    public string PriceText => $"{Price:N0} so'm";
    public bool InStock => Stock > 0;
    public string StockText => InStock ? $"{Stock} left" : "Out of stock";
}
