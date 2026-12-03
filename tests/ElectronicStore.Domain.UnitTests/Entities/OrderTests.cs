using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class OrderTests
{
    private static Order NewOrder(PaymentMethod method = PaymentMethod.COD, OrderStatus status = OrderStatus.Pending)
    {
        var order = new Order
        {
            OrderCode = "OD1",
            TotalAmount = 2_500_000,
            PaymentMethod = method,
            Status = status,
            PointsUsed = 4,
            Customer = Customer.CreateGuest("Guest", "0900000000", null)
        };
        order.Payments.Add(new Payment { Status = PaymentStatus.UnPaid, Method = method });
        return order;
    }

    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.Processing, true)]
    [InlineData(OrderStatus.Shipping, OrderStatus.Delivered, true)]
    [InlineData(OrderStatus.Pending, OrderStatus.Shipping, false)]
    [InlineData(OrderStatus.Shipping, OrderStatus.Processing, false)]
    [InlineData(OrderStatus.Pending, OrderStatus.Cancelled, false)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Cancelled, false)]
    public void Status_moves_one_step_forward(OrderStatus from, OrderStatus to, bool allowed)
    {
        Assert.Equal(allowed, NewOrder(status: from).CanMoveTo(to));
    }

    [Fact]
    public void Delivering_settles_cash_on_delivery_and_earns_points()
    {
        var order = NewOrder(status: OrderStatus.Shipping);

        order.MoveTo(OrderStatus.Delivered);

        Assert.Equal(PaymentStatus.Paid, order.Payments.Single().Status);
        Assert.Equal(2, order.Customer.Point);
    }

    [Fact]
    public void Cancelling_returns_points_and_only_works_while_pending()
    {
        var order = NewOrder();

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(4, order.Customer.Point);
        Assert.Throws<InvalidOperationException>(order.Cancel);
    }

    [Fact]
    public void Only_a_cancelled_paid_order_is_refunded()
    {
        var order = NewOrder(PaymentMethod.VNPay);
        order.Payments.Single().MarkPaid();
        Assert.Throws<InvalidOperationException>(order.Refund);

        order.Cancel();
        order.Refund();

        Assert.Equal(PaymentStatus.Refunded, order.Payments.Single().Status);
    }
}
