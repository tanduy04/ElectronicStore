using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class PromotionTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0);

    private static Voucher NewVoucher(DiscountType type = DiscountType.Amount, decimal value = 100_000, int quantity = 5, bool active = true) =>
        Voucher.Create(new VoucherDetails(" SALE ", "Sale", type, value, quantity, Now.AddDays(-1), Now.AddDays(1), active));

    [Fact]
    public void Percent_discount_is_a_share_of_the_total()
    {
        Assert.Equal(150_000, NewVoucher(DiscountType.Percent, 10).DiscountFor(1_500_000));
    }

    [Fact]
    public void Amount_discount_never_exceeds_the_total()
    {
        Assert.Equal(50_000, NewVoucher(value: 100_000).DiscountFor(50_000));
    }

    [Fact]
    public void Voucher_is_usable_only_while_active_in_period_and_in_stock()
    {
        Assert.True(NewVoucher().IsUsableAt(Now));
        Assert.False(NewVoucher().IsUsableAt(Now.AddDays(2)));
        Assert.False(NewVoucher(quantity: 0).IsUsableAt(Now));
        Assert.False(NewVoucher(active: false).IsUsableAt(Now));
    }

    [Fact]
    public void Percent_over_one_hundred_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewVoucher(DiscountType.Percent, 150));

    [Fact]
    public void Flash_sale_must_end_after_it_starts() =>
        Assert.Throws<ArgumentException>(() => FlashSale.Create(
            new FlashSaleSchedule("Sale", null, new DateOnly(2026, 6, 1), new TimeOnly(12, 0), new TimeOnly(10, 0))));

    [Fact]
    public void A_product_appears_once_per_flash_sale()
    {
        var sale = FlashSale.Create(
            new FlashSaleSchedule("Sale", null, new DateOnly(2026, 6, 1), new TimeOnly(10, 0), new TimeOnly(12, 0)));

        sale.AddItem(productId: 7, sellPrice: 900_000, quantity: 3);

        Assert.True(sale.HasProduct(7));
        Assert.Throws<InvalidOperationException>(() => sale.AddItem(7, 800_000, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => sale.AddItem(8, 0, 1));
    }
}
