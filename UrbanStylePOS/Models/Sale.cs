namespace UrbanStylePOS.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PaymentMethod { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public List<SaleLine> Lines { get; set; } = new();

    public int ItemsCount => Lines.Sum(l => l.Quantity);
    public string TimeText => CreatedAt.ToString("HH:mm");
    public string TotalText => $"{Total:N0} so'm";
    public string ProductsText => string.Join(", ", Lines.Select(l => $"{l.ProductName} x{l.Quantity}"));
}

public class SaleLine
{
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public decimal Total => Price * Quantity;
    public string QuantityText => $"{Quantity} x {Price:N0}";
    public string TotalText => $"{Total:N0} so'm";
}
