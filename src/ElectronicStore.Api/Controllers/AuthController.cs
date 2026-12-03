using ElectronicStore.Application.Features.Auth.Commands.ChangePassword;
using ElectronicStore.Application.Features.Auth.Commands.ForgotPassword;
using ElectronicStore.Application.Features.Auth.Commands.Login;
using ElectronicStore.Application.Features.Auth.Commands.RefreshToken;
using ElectronicStore.Application.Features.Auth.Commands.Register;
using ElectronicStore.Application.Features.Customers.Queries.GetMyCustomerProfile;
using ElectronicStore.Application.Features.Employees.Queries.GetMyEmployeeProfile;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class AuthController(ISender sender) : ApiController(sender)
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), "Registered successfully");

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken));

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken));

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), "Password changed successfully");

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), "A new password has been sent to your email.");

    /// <summary>Customers get their customer record, staff their employee record.</summary>
    [HttpGet("get-my-profile")]
    [Authorize]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken) =>
        User.IsInRole(RoleNames.Customer)
            ? FromResult(await Sender.Send(new GetMyCustomerProfileQuery(), cancellationToken))
            : FromResult(await Sender.Send(new GetMyEmployeeProfileQuery(), cancellationToken));
}
