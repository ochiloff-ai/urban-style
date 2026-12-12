using System.Windows;
using System.Windows.Controls;
using UrbanStylePOS.Models;

namespace UrbanStylePOS;

public partial class ReceiptWindow : Window
{
    public ReceiptWindow(Sale sale)
    {
        InitializeComponent();

        NumberText.Text = $"Receipt No: {sale.Id:D6}";
        DateText.Text = $"Date: {sale.CreatedAt:dd.MM.yyyy HH:mm}";
        LinesList.ItemsSource = sale.Lines;
        SubtotalText.Text = $"{sale.Subtotal:N0} so'm";
        DiscountText.Text = $"-{sale.Discount:N0} so'm";
        TotalText.Text = $"{sale.Total:N0} so'm";
        MethodText.Text = sale.PaymentMethod;
    }

    private void Print_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new PrintDialog();
        if (dialog.ShowDialog() == true)
            dialog.PrintVisual(ReceiptPaper, "Urban Style receipt");
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
