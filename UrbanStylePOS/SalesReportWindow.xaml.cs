using System.Windows;
using UrbanStylePOS.Models;

namespace UrbanStylePOS;

public partial class SalesReportWindow : Window
{
    public SalesReportWindow(List<Sale> sales)
    {
        InitializeComponent();

        TitleText.Text = $"Sales for {DateTime.Today:d-MMMM, yyyy}";
        SalesList.ItemsSource = sales;
        EmptyText.Visibility = sales.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        RevenueText.Text = $"{sales.Sum(s => s.Total):N0} so'm";
        CountText.Text = $"{sales.Count} / {sales.Sum(s => s.ItemsCount)}";
        CashText.Text = $"Cash: {sales.Where(s => s.PaymentMethod == "Cash").Sum(s => s.Total):N0}";
        CardText.Text = $"Card: {sales.Where(s => s.PaymentMethod == "Card").Sum(s => s.Total):N0}";

        // LINQ: put all lines together, group by product, take the one sold most
        var best = sales
            .SelectMany(s => s.Lines)
            .GroupBy(l => l.ProductName)
            .Select(g => new { Name = g.Key, Quantity = g.Sum(l => l.Quantity) })
            .OrderByDescending(x => x.Quantity)
            .FirstOrDefault();
        BestText.Text = best == null ? "-" : $"{best.Name} ({best.Quantity})";
    }
}
