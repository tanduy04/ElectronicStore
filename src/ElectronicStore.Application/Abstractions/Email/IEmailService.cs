using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Application.Abstractions.Email;

public interface IEmailService
{
    /// <summary>Sends the login name and a newly generated password.</summary>
    Task SendNewPasswordAsync(string email, string username, string newPassword, CancellationToken cancellationToken);

    /// <summary>Sends a link, valid until <paramref name="expiresAt"/>, to choose a new password.</summary>
    Task SendPasswordResetAsync(string email, string username, string resetToken, DateTime expiresAt, CancellationToken cancellationToken);

    Task SendOrderStatusAsync(string email, string orderCode, OrderStatus status, CancellationToken cancellationToken);

    Task SendOrderCreatedAsync(string email, string orderCode, CancellationToken cancellationToken);
}
