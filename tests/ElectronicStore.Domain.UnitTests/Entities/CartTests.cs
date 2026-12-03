using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class CartTests
{
    [Fact]
    public void Adding_accumulates_quantity()
    {
        var line = Cart.Create(accountId: 1, productId: 7, quantity: 2);

        line.Add(3);

        Assert.Equal(5, line.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Quantity_must_be_positive(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Cart.Create(1, 7, quantity));
        Assert.Throws<ArgumentOutOfRangeException>(() => Cart.Create(1, 7, 1).ChangeQuantity(quantity));
    }
}
