using System.Net;
using System.Net.Mail;
using System.Text;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Domain.Enums;
using ElectronicStore.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Email;

internal sealed class SmtpEmailService(IOptions<EmailSettings> settings, IOptions<AppSettings> appSettings, TimeProvider clock)
    : IEmailService
{
    private const string ResetPasswordPath = "reset-password";

    private readonly EmailSettings _settings = settings.Value;
    private readonly Uri _frontend = new(appSettings.Value.FrontendUrl);

    public Task SendNewPasswordAsync(string email, string username, string newPassword, CancellationToken cancellationToken) =>
        SendAsync(email, EmailTemplates.NewPassword(username, newPassword), cancellationToken);

    public Task SendPasswordResetAsync(
        string email, string username, string resetToken, DateTime expiresAt, CancellationToken cancellationToken)
    {
        var link = new Uri(_frontend, $"{ResetPasswordPath}?token={Uri.EscapeDataString(resetToken)}");
        var storeExpiry = TimeZoneInfo.ConvertTimeFromUtc(expiresAt, clock.LocalTimeZone);
        return SendAsync(email, EmailTemplates.PasswordReset(username, link.AbsoluteUri, storeExpiry), cancellationToken);
    }

    public Task SendOrderStatusAsync(string email, string orderCode, OrderStatus status, CancellationToken cancellationToken) =>
        SendAsync(email, EmailTemplates.OrderStatusChanged(orderCode, status), cancellationToken);

    public Task SendOrderCreatedAsync(string email, string orderCode, CancellationToken cancellationToken) =>
        SendAsync(email, EmailTemplates.OrderCreated(orderCode), cancellationToken);

    private async Task SendAsync(string email, EmailContent content, CancellationToken cancellationToken)
    {
        using var message = new MailMessage(new MailAddress(_settings.SenderEmail, _settings.SenderName), new MailAddress(email))
        {
            Subject = content.Subject,
            Body = content.HtmlBody,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };

        using var client = new SmtpClient(_settings.SmtpServer, _settings.Port)
        {
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(_settings.Username, _settings.Password)
        };

        await client.SendMailAsync(message, cancellationToken);
    }
}
