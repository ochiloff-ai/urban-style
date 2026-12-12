using UrbanStylePOS.Data;
using UrbanStylePOS.Services;

namespace UrbanStylePOS.Tests;

// every test gets its own empty database file in the temp folder
public class DatabaseTests : IDisposable
{
    private readonly string _file;
    private readonly Database _db;

    public DatabaseTests()
    {
        _file = Path.Combine(Path.GetTempPath(), $"urbanstyle-test-{Guid.NewGuid()}.db");
        _db = new Database(_file);
        _db.CreateTables();
        _db.AddSampleProductsIfEmpty();
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        File.Delete(_file);
    }

    [Fact]
    public void Sample_products_are_added_only_once()
    {
        _db.AddSampleProductsIfEmpty();

        Assert.Equal(SampleProducts.GetAll().Count, _db.GetProducts().Count);
    }

    [Fact]
    public void Sale_is_saved_and_stock_goes_down()
    {
        var hoodie = _db.GetProducts().First(p => p.Name == "Hoodie");
        var cart = new Cart();
        cart.Add(hoodie);
        cart.Add(hoodie);

        int saleId = _db.SaveSale(cart, "Cash");

        var sale = Assert.Single(_db.GetSalesForDay(DateTime.Today));
        Assert.Equal(saleId, sale.Id);
        Assert.Equal("Cash", sale.PaymentMethod);
        Assert.Equal(2 * hoodie.Price, sale.Total);
        Assert.Equal(hoodie.Stock - 2, _db.GetProducts().First(p => p.Id == hoodie.Id).Stock);
    }

    [Fact]
    public void Discount_is_saved_with_the_sale()
    {
        var cart = new Cart();
        cart.Add(_db.GetProducts().First(p => p.Price == 89_000));
        cart.SetDiscount(10);

        _db.SaveSale(cart, "Card");

        var sale = _db.GetSalesForDay(DateTime.Today)[0];
        Assert.Equal(8_900, sale.Discount);
        Assert.Equal(80_100, sale.Total);
    }

    [Fact]
    public void Nothing_is_saved_when_stock_is_not_enough()
    {
        var boots = _db.GetProducts().First(p => p.Name == "Chelsea Boots"); // stock 2
        var cart = new Cart();
        cart.Add(boots);
        cart.Add(boots);
        boots.Stock = 5;   // pretend the screen shows old stock
        cart.Add(boots);   // now the cart has 3

        Assert.Throws<InvalidOperationException>(() => _db.SaveSale(cart, "Cash"));

        // transaction was rolled back: no sale and the stock is still 2
        Assert.Empty(_db.GetSalesForDay(DateTime.Today));
        Assert.Equal(2, _db.GetProducts().First(p => p.Id == boots.Id).Stock);
    }

    [Fact]
    public void Empty_cart_cannot_be_paid()
    {
        Assert.Throws<InvalidOperationException>(() => _db.SaveSale(new Cart(), "Cash"));
    }
}
