using UrbanStylePOS.Models;
using UrbanStylePOS.Services;

namespace UrbanStylePOS.Tests;

public class CartTests
{
    private static Product MakeProduct(int id = 1, decimal price = 100_000, int stock = 5) =>
        new() { Id = id, Name = $"Product {id}", Price = price, Stock = stock };

    [Fact]
    public void New_cart_is_empty()
    {
        var cart = new Cart();

        Assert.True(cart.IsEmpty);
        Assert.Equal(0, cart.Total);
    }

    [Fact]
    public void Adding_same_product_twice_increases_quantity()
    {
        var cart = new Cart();
        var shirt = MakeProduct();

        cart.Add(shirt);
        cart.Add(shirt);

        Assert.Single(cart.Items);
        Assert.Equal(2, cart.Items[0].Quantity);
        Assert.Equal(200_000, cart.Subtotal);
    }

    [Fact]
    public void Cannot_add_more_than_stock()
    {
        var cart = new Cart();
        var boots = MakeProduct(stock: 2);

        Assert.True(cart.Add(boots));
        Assert.True(cart.Add(boots));
        Assert.False(cart.Add(boots)); // third one is not in stock

        Assert.Equal(2, cart.ItemsCount);
    }

    [Fact]
    public void Out_of_stock_product_is_not_added()
    {
        var cart = new Cart();

        Assert.False(cart.Add(MakeProduct(stock: 0)));
        Assert.True(cart.IsEmpty);
    }

    [Fact]
    public void Decrease_removes_item_when_quantity_is_one()
    {
        var cart = new Cart();
        cart.Add(MakeProduct());

        cart.Decrease(cart.Items[0]);

        Assert.True(cart.IsEmpty);
    }

    [Theory]
    [InlineData(0, 300_000)]
    [InlineData(10, 270_000)]
    [InlineData(15, 255_000)]
    public void Discount_is_taken_from_total(int percent, decimal expectedTotal)
    {
        var cart = new Cart();
        cart.Add(MakeProduct(1, 100_000));
        cart.Add(MakeProduct(2, 200_000));

        cart.SetDiscount(percent);

        Assert.Equal(expectedTotal, cart.Total);
    }

    [Fact]
    public void Discount_is_rounded_to_whole_som()
    {
        var cart = new Cart();
        cart.Add(MakeProduct(price: 49_999));

        cart.SetDiscount(5); // 2499.95 -> 2500

        Assert.Equal(2_500, cart.Discount);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(60)]
    public void Wrong_discount_throws(int percent)
    {
        var cart = new Cart();

        Assert.Throws<ArgumentOutOfRangeException>(() => cart.SetDiscount(percent));
    }

    [Fact]
    public void Clear_empties_cart_and_resets_discount()
    {
        var cart = new Cart();
        cart.Add(MakeProduct());
        cart.SetDiscount(10);

        cart.Clear();

        Assert.True(cart.IsEmpty);
        Assert.Equal(0, cart.DiscountPercent);
    }
}
