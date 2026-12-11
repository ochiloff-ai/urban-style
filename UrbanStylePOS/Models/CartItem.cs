using System.ComponentModel;

namespace UrbanStylePOS.Models;

// INotifyPropertyChanged tells the screen to update when Quantity changes
public class CartItem : INotifyPropertyChanged
{
    private int _quantity;

    public CartItem(Product product)
    {
        Product = product;
        _quantity = 1;
    }

    public Product Product { get; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(TotalText));
        }
    }

    public decimal Total => Product.Price * Quantity;
    public string TotalText => $"{Total:N0} so'm";

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
