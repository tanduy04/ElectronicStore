using System.Diagnostics.Contracts;
using ElectronicStore.Api.Data.Enums;

namespace ElectronicStore.Api.Dto
{
    public class OrderDetailDto
    {
        public int OrderDetailId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
    public class OrderDto
    {
        public string OrderCode { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal? DiscountByVoucher { get; set; }  
        public decimal? DiscountByPoint { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public string shippingAddress { get; set; }
        public string PhoneNumber { get; set; }
        public PaymentMethod paymentMethod { get; set; }
        public string CustomerName { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; }
    }

}
