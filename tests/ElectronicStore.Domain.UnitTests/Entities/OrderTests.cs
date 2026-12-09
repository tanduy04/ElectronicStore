using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using ElectronicStore.Domain.Events;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class OrderTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0);

    private static Product NewProduct(decimal price = 1_000_000, int stock = 10) => Product.Create(new ProductDetails(
        "TV", "{}", 12, CostPrice: 500_000, OriginalPrice: price, SellPrice: price, StockQuantity: stock,
        CategoryId: 1, BrandId: 1, SupplierId: null, ManufactureYear: 2025, IsActive: true));

    private static Customer NewCustomer(int points = 0)
    {
        var customer = Customer.CreateGuest("Guest", "0900000000", null);
        if (points > 0)
            customer.AddPoints(points);

        return customer;
    }

    private static Voucher NewVoucher(decimal amount = 100_000, int quantity = 5) => Voucher.Create(new VoucherDetails(
        "SALE", "Sale", DiscountType.Amount, amount, quantity, Now.AddDays(-1), Now.AddDays(1), IsActive: true));

    private static Order NewOrder(
        Customer? customer = null, Product? product = null, PaymentMethod method = PaymentMethod.COD, int quantity = 2)
    {
        var order = Order.Place("OD1", customer ?? NewCustomer(), new OrderRecipient("A", "0900000000", "HCMC"), method, Now);
        order.AddLine(product ?? NewProduct(), quantity, unitPrice: 1_250_000);
        return order;
    }

    [Fact]
    public void Lines_take_stock_and_cash_on_delivery_owes_the_total()
    {
        var product = NewProduct(stock: 5);
        var order = NewOrder(product: product);

        order.Submit();

        Assert.Equal(3, product.StockQuantity);
        Assert.Equal(2_500_000, order.TotalAmount);
        var payment = Assert.Single(order.Payments);
        Assert.Equal((PaymentStatus.UnPaid, 2_500_000m), (payment.Status, payment.Amount));
        Assert.Throws<InvalidOperationException>(() => NewOrder(product: NewProduct(stock: 1)));
    }

    [Fact]
    public void Voucher_then_points_come_off_and_only_the_points_needed_are_spent()
    {
        var customer = NewCustomer(points: 500);
        var voucher = NewVoucher(amount: 100_000, quantity: 1);
        var order = NewOrder(customer);

        order.ApplyVoucher(voucher);
        order.RedeemPoints();

        Assert.Equal(0, voucher.Quantity);
        Assert.Equal((100_000m, 2_400_000m), (order.DiscountVoucher!.Value, order.DiscountPoint!.Value));
        Assert.Equal(0, order.TotalAmount);
        Assert.Equal((240, 260), (order.PointsUsed, customer.Point));
    }

    [Fact]
    public void Online_payment_is_recorded_once()
    {
        var order = NewOrder(method: PaymentMethod.VNPay);
        order.Submit();

        Assert.Empty(order.Payments);
        Assert.True(order.ConfirmOnlinePayment("TXN", Now));
        Assert.False(order.ConfirmOnlinePayment("TXN", Now));
        Assert.Single(order.Payments);
        Assert.False(order.MarkPaymentFailed(null));
    }

    [Fact]
    public void Failed_payment_gives_back_stock_points_and_voucher_once()
    {
        var product = NewProduct(stock: 5);
        var customer = NewCustomer(points: 3);
        var voucher = NewVoucher(quantity: 1);
        var order = NewOrder(customer, product, PaymentMethod.VNPay);
        order.ApplyVoucher(voucher);
        order.RedeemPoints();

        Assert.True(order.MarkPaymentFailed(voucher));
        Assert.False(order.MarkPaymentFailed(voucher));

        Assert.Equal(OrderStatus.UnPaid, order.Status);
        Assert.Equal((5, 3, 1), (product.StockQuantity, customer.Point, voucher.Quantity!.Value));
    }

    [Theory]
    [InlineData(OrderStatus.Processing, true)]
    [InlineData(OrderStatus.Shipping, false)]
    [InlineData(OrderStatus.Cancelled, false)]
    [InlineData(OrderStatus.Delivered, false)]
    public void Pending_order_moves_one_step_forward(OrderStatus next, bool allowed)
    {
        Assert.Equal(allowed, NewOrder().CanMoveTo(next));
    }

    [Fact]
    public void Delivering_settles_cash_on_delivery_and_earns_points()
    {
        var order = NewOrder();
        order.Submit();

        order.MoveTo(OrderStatus.Processing);
        order.MoveTo(OrderStatus.Shipping);
        order.MoveTo(OrderStatus.Delivered);

        Assert.Equal(PaymentStatus.Paid, order.Payments.Single().Status);
        Assert.Equal(2, order.Customer.Point);
    }

    [Fact]
    public void Cancelling_works_only_while_pending_and_a_paid_cancelled_order_is_refunded()
    {
        var order = NewOrder(method: PaymentMethod.VNPay);
        order.ConfirmOnlinePayment("TXN", Now);
        Assert.Throws<InvalidOperationException>(order.Refund);

        order.Cancel(voucher: null);
        order.Refund();

        Assert.Equal(PaymentStatus.Refunded, order.Payments.Single().Status);
        Assert.Throws<InvalidOperationException>(() => order.Cancel(voucher: null));
    }

    [Fact]
    public void Submitting_a_cash_on_delivery_order_confirms_it()
    {
        var order = NewOrder();

        order.Submit();

        Assert.Equal([new OrderPlaced("OD1")], order.DomainEvents);
    }

    [Fact]
    public void An_online_order_is_confirmed_by_its_payment_only_once()
    {
        var order = NewOrder(method: PaymentMethod.VNPay);
        order.Submit();
        Assert.Empty(order.DomainEvents);

        order.ConfirmOnlinePayment("TXN1", Now);
        order.ConfirmOnlinePayment("TXN1", Now);

        Assert.Equal([new OrderPaid("OD1")], order.DomainEvents);
    }

    [Fact]
    public void Moving_along_and_cancelling_announce_the_new_status()
    {
        var shipped = NewOrder();
        shipped.Submit();
        shipped.ClearDomainEvents();
        shipped.MoveTo(OrderStatus.Processing);
        shipped.MoveTo(OrderStatus.Shipping);

        var cancelled = NewOrder();
        cancelled.Submit();
        cancelled.ClearDomainEvents();
        cancelled.Cancel(voucher: null);

        Assert.Equal(
            [new OrderStatusChanged("OD1", OrderStatus.Processing), new OrderStatusChanged("OD1", OrderStatus.Shipping)],
            shipped.DomainEvents);
        Assert.Equal([new OrderStatusChanged("OD1", OrderStatus.Cancelled)], cancelled.DomainEvents);
    }

    [Fact]
    public void A_failed_payment_announces_nothing()
    {
        var order = NewOrder(method: PaymentMethod.VNPay);
        order.Submit();

        order.MarkPaymentFailed(voucher: null);

        Assert.Empty(order.DomainEvents);
    }
}
