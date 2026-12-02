using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ElectronicStore.Api.Common;
using ElectronicStore.Api.Data;
using ElectronicStore.Api.Dto;
using ElectronicStore.Api.Helper;
using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace ElectronicStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly EmailService _emailService;
        private readonly IConfiguration _config;
        private readonly ElectronicStoreContext _context;

        public OrderController(ElectronicStoreContext context, IConfiguration config, EmailService emailService)
        {
            _emailService= emailService;
            _config = config;
            _context = context;
        }
        private string GetBaseUrl() => _config["AppSettings:BaseUrl"];

        //=================== ADMIN & EMPLOYEE ===================

        // Lấy tất cả đơn hàng
        [HttpGet("getAll")]
        [Authorize(Roles = RoleNames.Staff)]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var baseUrl = GetBaseUrl();

            // Query gốc
            var query = _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Payments)
                .OrderByDescending(o => o.OrderDate);

            // Tổng số bản ghi
            var totalRecords = await query.CountAsync();

            // Lấy dữ liệu phân trang
            var orders = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrderDto
                {
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    shippingAddress = o.ShippingAddress,
                    PhoneNumber = o.PhoneNumber,
                    paymentMethod = o.PaymentMethod,
                    PaymentStatus = o.Payments.Select(p => (PaymentStatus?)p.Status).FirstOrDefault(),
                    CustomerName = o.FullName,
                    DiscountByVoucher= o.DiscountVoucher,
                    DiscountByPoint = o.DiscountPoint,
                    OrderDetails = o.OrderDetails.Select(d => new OrderDetailDto
                    {
                        OrderDetailId = d.OrderDetailId,
                        ProductName = d.Product.ProductName,
                        ProductImage = $"{baseUrl}{_config["ImageSettings:ProductPath"]}{_context.ProductImages.FirstOrDefault(x => x.ProductId == d.ProductId && x.ImageMain == true).UrlProductImage}",
                        Quantity = d.Quantity,
                        Price = d.UnitPrice,
                    }).ToList()
                })
                .ToListAsync();

            // Trả về dữ liệu kèm meta thông tin phân trang
            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
                Data = orders
            });
        }
        [HttpGet("filter")]
        [Authorize(Roles = RoleNames.Staff)]
        public async Task<IActionResult> FilterOrders(string status, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var baseUrl = GetBaseUrl();

            // Query gốc
            var query = _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Payments)
                .AsQueryable();

            // Lọc theo trạng thái nếu có
            if (!string.IsNullOrEmpty(status))
            {
                // Same as the old SQL comparison: case-insensitive, unknown values match nothing.
                query = EnumName.TryParse<OrderStatus>(status, out var orderStatus, ignoreCase: true)
                    ? query.Where(o => o.Status == orderStatus)
                    : query.Where(o => false);
            }

            query = query.OrderByDescending(o => o.OrderDate);

            // Tổng số bản ghi sau khi lọc
            var totalRecords = await query.CountAsync();

            // Lấy dữ liệu phân trang
            var orders = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrderDto
                {
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    shippingAddress = o.ShippingAddress,
                    PhoneNumber = o.PhoneNumber,
                    paymentMethod = o.PaymentMethod,
                    CustomerName = o.FullName,
                    DiscountByVoucher = o.DiscountVoucher,
                    DiscountByPoint = o.DiscountPoint,
                    PaymentStatus = o.Payments.Select(p => (PaymentStatus?)p.Status).FirstOrDefault(),

                    OrderDetails = o.OrderDetails.Select(d => new OrderDetailDto
                    {
                        OrderDetailId = d.OrderDetailId,
                        ProductName = d.Product.ProductName,
                        ProductImage = $"{baseUrl}{_config["ImageSettings:ProductPath"]}{_context.ProductImages.FirstOrDefault(x => x.ProductId == d.ProductId && x.ImageMain == true).UrlProductImage}",
                        Quantity = d.Quantity,
                        Price = d.UnitPrice,
                    }).ToList()
                })
                .ToListAsync();

            // Trả về dữ liệu kèm meta thông tin phân trang
            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
                Data = orders
            });
        }


        // Lấy đơn hàng theo OrderCode
        [HttpGet("getByOrderCode/{orderCode}")]
        [Authorize(Roles = RoleNames.Staff)]
        public async Task<IActionResult> GetByOrderCode(string orderCode)
        {
            var baseUrl = GetBaseUrl();

            var order = await _context.Orders
                .Include(o => o.Payments)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null) return NotFound("Order not found");

            return Ok(new OrderDto
            {
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                shippingAddress = order.ShippingAddress,
                PhoneNumber = order.PhoneNumber,
                paymentMethod = order.PaymentMethod,
                CustomerName = order.FullName,
                DiscountByVoucher = order.DiscountVoucher,
                DiscountByPoint = order.DiscountPoint,
                PaymentStatus = order.Payments.FirstOrDefault().Status,

                OrderDetails = order.OrderDetails.Select(d => new OrderDetailDto
                {
                    OrderDetailId = d.OrderDetailId,
                    ProductName = d.Product.ProductName,
                    ProductImage = $"{baseUrl}{_config["ImageSettings:ProductPath"]}{_context.ProductImages.FirstOrDefault(x => x.ProductId == d.ProductId && x.ImageMain == true).UrlProductImage}",
                    Quantity = d.Quantity,
                    Price = d.UnitPrice,
                }).ToList()
            });
        }

       


        // =================== CUSTOMER ===================

        // Lấy đơn hàng theo customerId từ token
        [HttpGet("getByCustomer")]
        [Authorize(Roles = RoleNames.Customer)]
        public async Task<IActionResult> GetByCustomer()
        {
            var baseUrl = GetBaseUrl();

            var accountId = User.Claims.FirstOrDefault(c => c.Type == "AccountID")?.Value;
            if (accountId == null) return Unauthorized("Invalid token");

            // Tìm customerId từ accountId
            var customerId = await _context.Customers
                .Where(c => c.AccountId == int.Parse(accountId))
                .Select(c => c.CustomerId)
                .FirstOrDefaultAsync();

            if (customerId == 0) return NotFound("Customer not found");

            // Lấy danh sách đơn hàng của customer
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.Payments)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDto
                {
                    OrderCode = o.OrderCode,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    shippingAddress = o.ShippingAddress,
                    PhoneNumber = o.PhoneNumber,
                    paymentMethod = o.PaymentMethod,
                    DiscountByVoucher = o.DiscountVoucher,
                    DiscountByPoint = o.DiscountPoint,
                    PaymentStatus = o.Payments.Select(p => (PaymentStatus?)p.Status).FirstOrDefault(),

                    CustomerName = o.FullName,  
                    OrderDetails = o.OrderDetails.Select(d => new OrderDetailDto
                    {
                        OrderDetailId = d.OrderDetailId,
                        ProductName = d.Product.ProductName,
                        ProductImage = $"{baseUrl}{_config["ImageSettings:ProductPath"]}{_context.ProductImages.FirstOrDefault(x => x.ProductId == d.ProductId && x.ImageMain == true).UrlProductImage}",
                        Quantity = d.Quantity,
                        Price = d.UnitPrice,
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }
        [HttpPut("update-status/{OrderCode}")]
        [Authorize(Roles = RoleNames.Staff)]
        public async Task<IActionResult> UpdateOrderStatus(string OrderCode, [FromBody] string newStatus)
        {
            try
            {
                var order = await _context.Orders.Include(o => o.Payments).Include(o => o.Customer).ThenInclude(ac => ac.Account)
                .FirstOrDefaultAsync(o => o.OrderCode == OrderCode);
                if (order == null) return NotFound("Order not found");

                var currentStatus = order.Status;
                var validStatuses = new List<OrderStatus> { OrderStatus.Pending, OrderStatus.Processing, OrderStatus.Shipping, OrderStatus.Delivered };

                if (!EnumName.TryParse<OrderStatus>(newStatus, out var nextStatus) || !validStatuses.Contains(nextStatus))
                    return BadRequest("Invalid status");

                int currentIndex = validStatuses.IndexOf(currentStatus);
                int newIndex = validStatuses.IndexOf(nextStatus);

                if (newIndex != currentIndex + 1)
                    return BadRequest($"Cannot change status from {currentStatus} to {newStatus} directly");

                order.Status = nextStatus;
                _context.Orders.Update(order);

                if (nextStatus == OrderStatus.Delivered && order.PaymentMethod == PaymentMethod.COD)
                {
                    if (order.PaymentMethod == PaymentMethod.COD)
                    {
                        var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderCode == order.OrderCode);
                        if (payment != null)
                        {
                            payment.Status = PaymentStatus.Paid;
                            _context.Payments.Update(payment);
                        }
                    }
                    var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == order.CustomerId);
                    if (customer != null)
                    {
                        customer.Point = customer.Point + (int)(order.TotalAmount / 1000000); // 1 điểm cho mỗi 10000đ
                        _context.Customers.Update(customer);
                    }
                }

                await _context.SaveChangesAsync();
                if(order.Customer.Account != null)
                    _emailService.UpdateOrderStatus(order.Customer.Account.Email, order.OrderCode, nextStatus);
                return Ok(new { Message = "Order status updated successfully", OrderCode = OrderCode, NewStatus = newStatus });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error updating order status: " + ex.Message);
            }
        }

        [HttpPost("CancelOrder")]
        [Authorize]
        public async Task<IActionResult> CancelOrder(string OrderCode)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                Order order = null;
                if (role == RoleNames.Customer)
                {
                    var accountId = User.Claims.FirstOrDefault(c => c.Type == "AccountID")?.Value;
                    order = await _context.Orders.Include(o => o.Customer).ThenInclude(ac => ac.Account).FirstOrDefaultAsync(o => o.OrderCode == OrderCode && o.Customer.AccountId == int.Parse(accountId));
                }
                else
                {
                    order = await _context.Orders.Include(o => o.Customer).ThenInclude(ac => ac.Account).FirstOrDefaultAsync(o => o.OrderCode == OrderCode);
                }
                if (order == null)
                    return NotFound("Order not found");
                if (order.Status != OrderStatus.Pending)
                    return BadRequest("Only orders with 'Pending' status can be cancelled");


               
                order.Status = OrderStatus.Cancelled;
                var itemInOrder = _context.OrderDetails.Where(od => od.OrderCode == order.OrderCode).ToList();
                foreach (var item in itemInOrder)
                {
                    var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity; // Hoặc số lượng bạn muốn hoàn trả
                        _context.Products.Update(product);
                    }
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                if(order.Customer.Account != null)
                _emailService.UpdateOrderStatus(order.Customer.Account.Email, order.OrderCode, OrderStatus.Cancelled);
                return Ok(new { Message = "Order cancelled successfully", order.OrderCode });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, "Error cancelling order: " + ex.Message);
            }
        }
        [HttpPut("Refund")]
        public async Task<IActionResult> RefundOrder(string OrderCode)
        {
            try
            {
                var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderCode == OrderCode && o.Status == OrderStatus.Cancelled);
                if (order == null) return NotFound("Order not found");
                var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderCode == order.OrderCode);
                if (payment == null) return NotFound("Payment not found");
                if (payment.Status != PaymentStatus.Paid)
                    return BadRequest("Only paid orders can be refunded");
                payment.Status = PaymentStatus.Refunded;
                _context.Payments.Update(payment);
                await _context.SaveChangesAsync();
                return Ok(new { Message = "Order refunded successfully", OrderCode = order.OrderCode });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error processing refund: " + ex.Message);
            }
        }
    }
}
