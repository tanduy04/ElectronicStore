using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;
using ElectronicStore.Domain.Events;

namespace ElectronicStore.Domain.Entities;

/// <summary>Who receives an order and where.</summary>
public sealed record OrderRecipient(string FullName, string PhoneNumber, string ShippingAddress);

/// <summary>
/// A customer's order. It is built at checkout (lines, then voucher, then points, then <see cref="Submit"/>),
/// then staff move it one step at a time along Pending → Processing → Shipping → Delivered.
/// A pending order can be cancelled, an online payment can fail; both give the goods, points and voucher back.
/// </summary>
public class Order : AuditableEntity, IHasDomainEvents
{
    /// <summary>Money paid for each loyalty point earned on delivery.</summary>
    public const decimal AmountPerEarnedPoint = 1_000_000;

    /// <summary>Money one loyalty point takes off an order.</summary>
    public const decimal PointValue = 10_000;

    private static readonly OrderStatus[] Fulfilment =
        [OrderStatus.Pending, OrderStatus.Processing, OrderStatus.Shipping, OrderStatus.Delivered];

    private readonly List<IDomainEvent> _domainEvents = [];

    private Order()
    {
    }

    public string OrderCode { get; private set; } = null!;

    public int CustomerId { get; private set; }

    public int? EmployeeId { get; private set; }

    public string FullName { get; private set; } = null!;

    public string PhoneNumber { get; private set; } = null!;

    public DateTime OrderDate { get; private set; }

    public decimal TotalAmount { get; private set; }

    public OrderStatus Status { get; private set; }

    public PaymentMethod PaymentMethod { get; private set; }

    public string ShippingAddress { get; private set; } = null!;

    public decimal? DiscountPoint { get; private set; }

    public bool? UsePoint { get; private set; }

    /// <summary>Loyalty points spent on this order; they go back to the customer if it is cancelled.</summary>
    public int PointsUsed { get; private set; }

    public string? Note { get; private set; }

    public decimal? DiscountVoucher { get; private set; }

    public string? VoucherCode { get; private set; }

    public virtual Customer Customer { get; private set; } = null!;

    public virtual Employee? Employee { get; private set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; private set; } = new List<OrderDetail>();

    public virtual ICollection<Payment> Payments { get; private set; } = new List<Payment>();

    public bool IsPending => Status == OrderStatus.Pending;

    public bool IsPaid => Payments.Any(p => p.Status == PaymentStatus.Paid);

    public decimal Subtotal => OrderDetails.Sum(d => d.LineTotal);

    public int PointsEarned => (int)(TotalAmount / AmountPerEarnedPoint);

    public bool CanBeRefunded => Status == OrderStatus.Cancelled && IsPaid;

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    public void ClearDomainEvents() => _domainEvents.Clear();

    public static Order Place(
        string orderCode, Customer customer, OrderRecipient recipient, PaymentMethod method, DateTime orderDate) => new()
    {
        OrderCode = Guard.NotBlank(orderCode, nameof(orderCode)),
        Customer = customer,
        CustomerId = customer.CustomerId,
        FullName = Guard.NotBlank(recipient.FullName, nameof(recipient.FullName)),
        PhoneNumber = Guard.NotBlank(recipient.PhoneNumber, nameof(recipient.PhoneNumber)),
        ShippingAddress = Guard.NotBlank(recipient.ShippingAddress, nameof(recipient.ShippingAddress)),
        PaymentMethod = method,
        OrderDate = orderDate,
        Status = OrderStatus.Pending,
        DiscountVoucher = 0,
        DiscountPoint = 0,
        UsePoint = false
    };

    /// <summary>Sells <paramref name="quantity"/> units at <paramref name="unitPrice"/>, taking them from stock.</summary>
    public void AddLine(Product product, int quantity, decimal unitPrice)
    {
        if (OrderDetails.Any(d => d.ProductId == product.ProductId))
            throw new InvalidOperationException($"Product {product.ProductId} is already in this order.");

        product.TakeFromStock(quantity);
        OrderDetails.Add(OrderDetail.Create(product, quantity, unitPrice));
        Recalculate();
    }

    /// <summary>Takes the voucher's discount off the lines' total and uses one voucher.</summary>
    public void ApplyVoucher(Voucher voucher)
    {
        if (VoucherCode is not null)
            throw new InvalidOperationException("An order takes one voucher.");

        voucher.Redeem();
        VoucherCode = voucher.VoucherCode;
        DiscountVoucher = voucher.DiscountFor(Subtotal);
        Recalculate();
    }

    /// <summary>Spends the customer's points on what is left to pay, but no more points than needed.</summary>
    public void RedeemPoints()
    {
        if (Customer.Point <= 0)
            throw new InvalidOperationException("The customer has no points.");

        var remaining = Subtotal - DiscountVoucher.GetValueOrDefault();
        var needed = (int)Math.Ceiling(remaining / PointValue);
        var points = Math.Min(Customer.Point, needed);
        if (points == 0)
            return;


        Customer.SpendPoints(points);
        PointsUsed += points;
        UsePoint = true;
        DiscountPoint = Math.Min(points * PointValue, remaining);
        Recalculate();
    }

    /// <summary>Ends checkout: a cash on delivery order is owed and confirmed from now on, an online one waits for its payment.</summary>
    public void Submit()
    {
        if (OrderDetails.Count == 0)
            throw new InvalidOperationException("An order needs at least one line.");

        if (PaymentMethod != PaymentMethod.COD)
            return;

        Payments.Add(Payment.CashOnDelivery(this));
        _domainEvents.Add(new OrderPlaced(OrderCode));
    }

    /// <summary>
    /// Records the gateway's confirmation. Returns false when the order was already paid, so a repeated
    /// callback changes nothing.
    /// </summary>
    public bool ConfirmOnlinePayment(string? transactionCode, DateTime paidAt)
    {
        if (IsPaid)
            return false;

        if (!IsPending)
            throw new InvalidOperationException($"An order that is {Status} cannot be paid.");

        Payments.Add(Payment.Online(this, transactionCode, paidAt));
        _domainEvents.Add(new OrderPaid(OrderCode));
        return true;
    }

    /// <summary>
    /// The online payment failed: the order becomes unpaid and gives back what it reserved.
    /// Returns false when there is nothing to undo (already paid, or already failed).
    /// Needs <see cref="Customer"/> and each line's product loaded.
    /// </summary>
    public bool MarkPaymentFailed(Voucher? voucher)
    {
        if (IsPaid || !IsPending)
            return false;

        Status = OrderStatus.UnPaid;
        GiveBackReservations(voucher);
        return true;
    }

    /// <summary>Whether <paramref name="next"/> is the step right after the current one.</summary>
    public bool CanMoveTo(OrderStatus next)
    {
        var current = Array.IndexOf(Fulfilment, Status);
        return current >= 0 && Array.IndexOf(Fulfilment, next) == current + 1;
    }

    /// <summary>
    /// Moves one step forward. Delivery settles cash on delivery and earns the customer points,
    /// whatever the payment method. Needs <see cref="Payments"/> and <see cref="Customer"/> loaded.
    /// </summary>
    public void MoveTo(OrderStatus next)
    {
        if (!CanMoveTo(next))
            throw new InvalidOperationException($"Cannot change status from {Status} to {next} directly.");

        Status = next;
        _domainEvents.Add(new OrderStatusChanged(OrderCode, next));

        if (next != OrderStatus.Delivered)
            return;

        if (PaymentMethod == PaymentMethod.COD)
        {
            foreach (var payment in Payments)
                payment.MarkPaid();
        }

        Customer.AddPoints(PointsEarned);
    }

    /// <summary>
    /// Cancels a pending order: goods go back to stock, points to the customer and the voucher can be used again.
    /// Needs <see cref="Customer"/> and each line's product loaded.
    /// </summary>
    public void Cancel(Voucher? voucher)
    {
        if (!IsPending)
            throw new InvalidOperationException("Only orders with 'Pending' status can be cancelled.");

        Status = OrderStatus.Cancelled;
        _domainEvents.Add(new OrderStatusChanged(OrderCode, Status));
        GiveBackReservations(voucher);
    }

    /// <summary>Gives the money of a cancelled, paid order back. Needs <see cref="Payments"/> loaded.</summary>
    public void Refund()
    {
        if (!CanBeRefunded)
            throw new InvalidOperationException("Only a cancelled, paid order can be refunded.");

        foreach (var payment in Payments.Where(p => p.Status == PaymentStatus.Paid))
            payment.Refund();
    }

    private void GiveBackReservations(Voucher? voucher)
    {
        foreach (var line in OrderDetails)
            line.Product.Restock(line.Quantity);

        if (PointsUsed > 0)
            Customer.AddPoints(PointsUsed);

        voucher?.Release();
    }

    private void Recalculate() =>
        TotalAmount = Math.Max(0, Subtotal - DiscountVoucher.GetValueOrDefault() - DiscountPoint.GetValueOrDefault());
}
