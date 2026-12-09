using System.Net;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Infrastructure.Email;

internal sealed record EmailContent(string Subject, string HtmlBody);

/// <summary>The customer-facing emails, in Vietnamese.</summary>
internal static class EmailTemplates
{
    private const string Signature = "<p>Trân trọng,<br/>Đội ngũ hỗ trợ Điện Máy Xanh</p>";

    public static EmailContent NewPassword(string username, string newPassword) => new(
        "Mật khẩu mới của bạn",
        Layout($"""
            <h3>Mật khẩu mới của bạn</h3>
            <p>Xin chào,</p>
            <p>Tên đăng nhập của bạn là: <b>{Encode(username)}</b></p>
            <p>Mật khẩu mới của bạn là: <b>{Encode(newPassword)}</b></p>
            <p style='color: red;'>Vui lòng đổi mật khẩu sau khi đăng nhập để bảo mật tài khoản.</p>
            """));

    public static EmailContent PasswordReset(string username, string link, DateTime expiresAt) => new(
        "Đặt lại mật khẩu",
        Layout($"""
            <h3>Đặt lại mật khẩu</h3>
            <p>Xin chào <b>{Encode(username)}</b>,</p>
            <p>Bấm vào liên kết dưới đây để đặt mật khẩu mới. Liên kết có hiệu lực đến {expiresAt:HH:mm dd/MM/yyyy}.</p>
            <p><a href='{Encode(link)}'>Đặt lại mật khẩu</a></p>
            <p>Nếu bạn không yêu cầu đặt lại mật khẩu, hãy bỏ qua email này; mật khẩu hiện tại vẫn dùng được.</p>
            """));

    public static EmailContent OrderStatusChanged(string orderCode, OrderStatus status) => new(
        "Cập nhật trạng thái đơn hàng",
        Layout($"""
            <h3>Đơn hàng #{Encode(orderCode)} của bạn đã thay đổi trạng thái</h3>
            <p>Xin chào,</p>
            <p>Trạng thái mới: <b>{ToVietnamese(status)}</b></p>
            """));

    public static EmailContent OrderCreated(string orderCode) => new(
        "Đặt hàng thành công",
        Layout($"""
            <p>Xin chào,</p>
            <p>Bạn đã đặt hàng thành công</p>
            <p>Mã đơn hàng: <b>#{Encode(orderCode)}</b></p>
            """));

    private static string Layout(string content) => $"""
        <html>
        <body style='font-family: Arial; line-height: 1.6;'>
        {content}
        <br/>
        {Signature}
        </body>
        </html>
        """;

    private static string Encode(string value) => WebUtility.HtmlEncode(value);

    private static string ToVietnamese(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Chờ xử lý",
        OrderStatus.Processing => "Đang xử lý",
        OrderStatus.Shipping => "Đang giao",
        OrderStatus.Delivered => "Đã giao",
        OrderStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };
}
