using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using UrbanStylePOS.Data;
using UrbanStylePOS.Models;
using UrbanStylePOS.Services;

namespace UrbanStylePOS;

public partial class MainWindow : Window
{
    private const string AllCategories = "All categories";

    private readonly Database _db;
    private readonly List<Product> _products;
    private readonly ICollectionView _productsView;
    private readonly Cart _cart = new();

    public MainWindow()
    {
        InitializeComponent();
        DateText.Text = DateTime.Now.ToString("d-MMMM, yyyy");

        // the database file is created next to the .exe on the first run
        _db = new Database(Path.Combine(AppContext.BaseDirectory, "urbanstyle.db"));
        _db.CreateTables();
        _db.AddSampleProductsIfEmpty();
        _products = _db.GetProducts();

        // the view lets us filter the list without changing the original list
        _productsView = CollectionViewSource.GetDefaultView(_products);
        _productsView.Filter = ProductFilter;
        ProductsList.ItemsSource = _productsView;

        var categories = _products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        categories.Insert(0, AllCategories);
        CategoryBox.ItemsSource = categories;
        CategoryBox.SelectedIndex = 0;

        DiscountBox.ItemsSource = new[] { 0, 5, 10, 15, 20 };
        DiscountBox.ItemStringFormat = "{0}%";
        DiscountBox.SelectedIndex = 0;

        CartList.ItemsSource = _cart.Items;
        UpdateTotals();
    }

    private bool ProductFilter(object obj)
    {
        var product = (Product)obj;
        string search = SearchBox.Text.Trim();
        string? category = CategoryBox.SelectedItem as string;

        bool nameOk = search == "" || product.Name.Contains(search, StringComparison.OrdinalIgnoreCase);
        bool categoryOk = category == null || category == AllCategories || product.Category == category;
        return nameOk && categoryOk;
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _productsView?.Refresh();
    }

    private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _productsView?.Refresh();
    }

    private void AddToCart_Click(object sender, RoutedEventArgs e)
    {
        // DataContext of the button is the product of that card
        var product = (Product)((Button)sender).DataContext;
        if (!_cart.Add(product))
            MessageBox.Show($"No more \"{product.Name}\" in stock.", "Stock", MessageBoxButton.OK, MessageBoxImage.Warning);
        UpdateTotals();
    }

    private void Increase_Click(object sender, RoutedEventArgs e)
    {
        var item = (CartItem)((Button)sender).DataContext;
        if (!_cart.Add(item.Product))
            MessageBox.Show($"Only {item.Product.Stock} in stock.", "Stock", MessageBoxButton.OK, MessageBoxImage.Warning);
        UpdateTotals();
    }

    private void Decrease_Click(object sender, RoutedEventArgs e)
    {
        _cart.Decrease((CartItem)((Button)sender).DataContext);
        UpdateTotals();
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        _cart.Remove((CartItem)((Button)sender).DataContext);
        UpdateTotals();
    }

    private void DiscountBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DiscountBox.SelectedItem is int percent)
        {
            _cart.SetDiscount(percent);
            UpdateTotals();
        }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        if (_cart.IsEmpty)
            return;
        if (MessageBox.Show("Remove all items from the cart?", "Clear cart", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            ResetCart();
    }

    private void Pay_Click(object sender, RoutedEventArgs e)
    {
        string method = CashRadio.IsChecked == true ? "Cash" : "Card";

        int saleId;
        try
        {
            saleId = _db.SaveSale(_cart, method);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Payment was not saved: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // make the receipt before the cart is cleared
        var sale = new Sale
        {
            Id = saleId,
            CreatedAt = DateTime.Now,
            PaymentMethod = method,
            Subtotal = _cart.Subtotal,
            Discount = _cart.Discount,
            Total = _cart.Total,
            Lines = _cart.Items.Select(i => new SaleLine
            {
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                Price = i.Product.Price,
            }).ToList(),
        };

        ResetCart();
        ReloadStock();
        new ReceiptWindow(sale) { Owner = this }.ShowDialog();
    }

    private void ReloadStock()
    {
        var fresh = _db.GetProducts();
        foreach (var product in _products)
            product.Stock = fresh.First(p => p.Id == product.Id).Stock;
        _productsView.Refresh(); // show the new stock numbers
    }

    private void Report_Click(object sender, RoutedEventArgs e)
    {
        var sales = _db.GetSalesForDay(DateTime.Today);
        new SalesReportWindow(sales) { Owner = this }.ShowDialog();
    }

    private void ResetCart()
    {
        _cart.Clear();
        DiscountBox.SelectedIndex = 0;
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        SubtotalText.Text = $"{_cart.Subtotal:N0} so'm";
        DiscountText.Text = $"-{_cart.Discount:N0} so'm";
        TotalText.Text = $"{_cart.Total:N0} so'm";
        CartCountText.Text = _cart.IsEmpty ? "" : $"({_cart.ItemsCount} items)";
        EmptyCartText.Visibility = _cart.IsEmpty ? Visibility.Visible : Visibility.Collapsed;
        PayButton.IsEnabled = !_cart.IsEmpty;
    }
}
