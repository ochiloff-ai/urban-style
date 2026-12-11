using System.Collections.ObjectModel;
using UrbanStylePOS.Models;

namespace UrbanStylePOS.Services;

// All cart math lives here (not in the window), so it is easy to test
public class Cart
{
    public ObservableCollection<CartItem> Items { get; } = new();

    public int DiscountPercent { get; private set; }

    public decimal Subtotal => Items.Sum(i => i.Total);
    public decimal Discount => Math.Round(Subtotal * DiscountPercent / 100m);
    public decimal Total => Subtotal - Discount;
    public int ItemsCount => Items.Sum(i => i.Quantity);
    public bool IsEmpty => Items.Count == 0;

    // returns false when there is no more stock
    public bool Add(Product product)
    {
        var item = Items.FirstOrDefault(i => i.Product.Id == product.Id);
        int inCart = item?.Quantity ?? 0;

        if (inCart >= product.Stock)
            return false;

        if (item == null)
            Items.Add(new CartItem(product));
        else
            item.Quantity++;

        return true;
    }

    public void Decrease(CartItem item)
    {
        if (item.Quantity > 1)
            item.Quantity--;
        else
            Items.Remove(item);
    }

    public void Remove(CartItem item)
    {
        Items.Remove(item);
    }

    public void SetDiscount(int percent)
    {
        if (percent < 0 || percent > 50)
            throw new ArgumentOutOfRangeException(nameof(percent), "Discount must be between 0 and 50%");
        DiscountPercent = percent;
    }

    public void Clear()
    {
        Items.Clear();
        DiscountPercent = 0;
    }
}
