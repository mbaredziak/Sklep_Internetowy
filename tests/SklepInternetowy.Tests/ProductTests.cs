namespace SklepInternetowy.Tests;

public class ProductTests
{
    [Fact]
    public void Constructor_ValidData_StoresValues()
    {
        // Arrange & Act
        var product = new Product(1, "Klawiatura", 129.99m, 10);

        // Assert
        Assert.Equal(1, product.Id);
        Assert.Equal("Klawiatura", product.Name);
        Assert.Equal(129.99m, product.Price);
        Assert.Equal(10, product.Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositivePrice_Throws(int price)
    {
        // Arrange & Act & Assert (US-11: cena większa od 0)
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product(1, "Mysz", price, 5));
    }

    [Fact]
    public void Constructor_NegativeStock_Throws()
    {
        // Arrange & Act & Assert (US-11: stan nie mniejszy niż 0)
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product(1, "Mysz", 50m, -1));
    }

    [Fact]
    public void Constructor_ZeroStock_IsAllowed()
    {
        // Arrange & Act (przypadek brzegowy: produkt niedostępny, ale istniejący)
        var product = new Product(1, "Mysz", 50m, 0);

        // Assert
        Assert.Equal(0, product.Stock);
    }

    [Fact]
    public void Reserve_QuantityWithinStock_ReducesStock()
    {
        // Arrange
        var product = new Product(1, "Mysz", 50m, 10);

        // Act
        product.Reserve(4);

        // Assert
        Assert.Equal(6, product.Stock);
    }

    [Fact]
    public void Reserve_WholeStock_LeavesZero()
    {
        // Arrange (przypadek brzegowy: rezerwacja całego stanu)
        var product = new Product(1, "Mysz", 50m, 3);

        // Act
        product.Reserve(3);

        // Assert
        Assert.Equal(0, product.Stock);
    }

    [Fact]
    public void Reserve_MoreThanStock_ThrowsAndKeepsStock()
    {
        // Arrange
        var product = new Product(1, "Mysz", 50m, 3);

        // Act
        var ex = Assert.Throws<InsufficientStockException>(() => product.Reserve(4));

        // Assert
        Assert.Equal(3, product.Stock);
        Assert.Equal(1, ex.ProductId);
        Assert.Equal(3, ex.Available);
        Assert.Equal(4, ex.Requested);
        Assert.Contains("Mysz", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Reserve_NonPositiveQuantity_Throws(int quantity)
    {
        // Arrange
        var product = new Product(1, "Mysz", 50m, 3);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => product.Reserve(quantity));
        Assert.Equal(3, product.Stock);
    }
}
