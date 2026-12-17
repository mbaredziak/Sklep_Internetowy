namespace SklepInternetowy.Tests;

public class CartTests
{
    private static Product Mouse(int stock = 10) => new(1, "Mysz", 50m, stock);
    private static Product Keyboard(int stock = 10) => new(2, "Klawiatura", 129.99m, stock);

    [Fact]
    public void NewCart_IsEmptyWithZeroTotal()
    {
        // Arrange & Act
        var cart = new Cart();

        // Assert
        Assert.Empty(cart.Items);
        Assert.Equal(0m, cart.Total);
    }

    [Fact]
    public void Add_NewProduct_CreatesLine()
    {
        // Arrange
        var cart = new Cart();
        var mouse = Mouse();

        // Act
        cart.Add(mouse, 2);

        // Assert
        var item = Assert.Single(cart.Items);
        Assert.Same(mouse, item.Product);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(100m, item.LineTotal);
    }

    [Fact]
    public void Add_SameProductTwice_MergesIntoOneLine()
    {
        // Arrange
        var cart = new Cart();
        var mouse = Mouse();

        // Act
        cart.Add(mouse, 2);
        cart.Add(mouse, 3);

        // Assert
        var item = Assert.Single(cart.Items);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void Total_SeveralProducts_IsSumOfLines()
    {
        // Arrange
        var cart = new Cart();

        // Act
        cart.Add(Mouse(), 2);       // 2 x 50.00  = 100.00
        cart.Add(Keyboard(), 1);    // 1 x 129.99 = 129.99

        // Assert
        Assert.Equal(229.99m, cart.Total);
    }

    [Fact]
    public void Add_QuantityEqualToStock_IsAllowed()
    {
        // Arrange (przypadek brzegowy: dokładnie cały stan magazynowy)
        var cart = new Cart();

        // Act
        cart.Add(Mouse(stock: 3), 3);

        // Assert
        Assert.Equal(3, Assert.Single(cart.Items).Quantity);
    }

    [Fact]
    public void Add_QuantityAboveStock_ThrowsAndLeavesCartEmpty()
    {
        // Arrange (US-06: przy przekroczeniu stanu ilość nie zostaje zmieniona)
        var cart = new Cart();

        // Act
        Assert.Throws<InsufficientStockException>(() => cart.Add(Mouse(stock: 3), 4));

        // Assert
        Assert.Empty(cart.Items);
        Assert.Equal(0m, cart.Total);
    }

    [Fact]
    public void Add_SecondAddExceedsStock_ThrowsAndKeepsPreviousQuantity()
    {
        // Arrange (limit dotyczy łącznej ilości w koszyku)
        var cart = new Cart();
        var mouse = Mouse(stock: 5);
        cart.Add(mouse, 3);

        // Act
        var ex = Assert.Throws<InsufficientStockException>(() => cart.Add(mouse, 3));

        // Assert
        Assert.Equal(6, ex.Requested);
        Assert.Equal(3, Assert.Single(cart.Items).Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Add_NonPositiveQuantity_Throws(int quantity)
    {
        // Arrange
        var cart = new Cart();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => cart.Add(Mouse(), quantity));
        Assert.Empty(cart.Items);
    }
}
