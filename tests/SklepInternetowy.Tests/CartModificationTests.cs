namespace SklepInternetowy.Tests;

public class CartModificationTests
{
    private static Product Mouse(int stock = 10) => new(1, "Mysz", 50m, stock);
    private static Product Keyboard(int stock = 10) => new(2, "Klawiatura", 100m, stock);

    [Fact]
    public void ChangeQuantity_ExistingProduct_SetsQuantityAndRecalculatesTotal()
    {
        // Arrange
        var cart = new Cart();
        cart.Add(Mouse(), 2);

        // Act
        cart.ChangeQuantity(1, 5);

        // Assert
        Assert.Equal(5, Assert.Single(cart.Items).Quantity);
        Assert.Equal(250m, cart.Total);
    }

    [Fact]
    public void ChangeQuantity_ToLowerValue_DecreasesQuantity()
    {
        // Arrange
        var cart = new Cart();
        cart.Add(Mouse(), 5);

        // Act
        cart.ChangeQuantity(1, 1);

        // Assert
        Assert.Equal(1, Assert.Single(cart.Items).Quantity);
        Assert.Equal(50m, cart.Total);
    }

    [Fact]
    public void ChangeQuantity_AboveStock_ThrowsAndKeepsQuantity()
    {
        // Arrange (US-06: ilość nie zostaje zmieniona)
        var cart = new Cart();
        cart.Add(Mouse(stock: 4), 2);

        // Act
        Assert.Throws<InsufficientStockException>(() => cart.ChangeQuantity(1, 5));

        // Assert
        Assert.Equal(2, Assert.Single(cart.Items).Quantity);
        Assert.Equal(100m, cart.Total);
    }

    [Fact]
    public void ChangeQuantity_ToWholeStock_IsAllowed()
    {
        // Arrange (przypadek brzegowy)
        var cart = new Cart();
        cart.Add(Mouse(stock: 4), 1);

        // Act
        cart.ChangeQuantity(1, 4);

        // Assert
        Assert.Equal(4, Assert.Single(cart.Items).Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChangeQuantity_NonPositiveQuantity_ThrowsAndKeepsQuantity(int quantity)
    {
        // Arrange
        var cart = new Cart();
        cart.Add(Mouse(), 2);

        // Act
        Assert.Throws<ArgumentOutOfRangeException>(() => cart.ChangeQuantity(1, quantity));

        // Assert
        Assert.Equal(2, Assert.Single(cart.Items).Quantity);
    }

    [Fact]
    public void ChangeQuantity_ProductNotInCart_Throws()
    {
        // Arrange
        var cart = new Cart();
        cart.Add(Mouse(), 1);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => cart.ChangeQuantity(99, 2));
    }

    [Fact]
    public void Remove_ExistingProduct_RemovesLineAndRecalculatesTotal()
    {
        // Arrange
        var cart = new Cart();
        cart.Add(Mouse(), 2);       // 100
        cart.Add(Keyboard(), 1);    // 100

        // Act
        cart.Remove(1);

        // Assert
        var item = Assert.Single(cart.Items);
        Assert.Equal(2, item.Product.Id);
        Assert.Equal(100m, cart.Total);
    }

    [Fact]
    public void Remove_LastProduct_LeavesEmptyCart()
    {
        // Arrange (przypadek brzegowy)
        var cart = new Cart();
        cart.Add(Mouse(), 1);

        // Act
        cart.Remove(1);

        // Assert
        Assert.Empty(cart.Items);
        Assert.Equal(0m, cart.Total);
    }

    [Fact]
    public void Remove_ProductNotInCart_ThrowsAndKeepsCart()
    {
        // Arrange
        var cart = new Cart();
        cart.Add(Mouse(), 1);

        // Act
        Assert.Throws<InvalidOperationException>(() => cart.Remove(99));

        // Assert
        Assert.Single(cart.Items);
    }

    [Fact]
    public void Clear_NonEmptyCart_RemovesAllLines()
    {
        // Arrange
        var cart = new Cart();
        cart.Add(Mouse(), 2);
        cart.Add(Keyboard(), 1);

        // Act
        cart.Clear();

        // Assert
        Assert.Empty(cart.Items);
        Assert.Equal(0m, cart.Total);
    }

    [Fact]
    public void Clear_EmptyCart_DoesNothing()
    {
        // Arrange (przypadek brzegowy)
        var cart = new Cart();

        // Act
        cart.Clear();

        // Assert
        Assert.Empty(cart.Items);
    }
}
