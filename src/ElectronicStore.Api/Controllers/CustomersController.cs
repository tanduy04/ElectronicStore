using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Customers.Queries.GetCustomerById;
using ElectronicStore.Application.Features.Customers.Queries.GetCustomers;
using ElectronicStore.Application.Features.Customers.Queries.SearchCustomers;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class CustomersController(ISender sender) : ApiController(sender)
{
    private const int CustomerPageSize = 10;
    private const string UpdatedMessage = "Customer updated successfully.";

    [HttpGet]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> GetAll(
        int pageNumber = 1, int pageSize = CustomerPageSize, CancellationToken cancellationToken = default) =>
        Success(await Sender.Send(new GetCustomersQuery(pageNumber, pageSize), cancellationToken));

    /// <summary>Staff see any customer; a customer sees only their own record.</summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetCustomerByIdQuery(id), cancellationToken));

    [HttpGet("search")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> SearchByPhone(string? phone, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new SearchCustomersQuery(phone), cancellationToken));

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, [FromForm] CustomerDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(id), cancellationToken), UpdatedMessage);

    [HttpPut("EditMyProfile")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> UpdateMyProfile(
        [FromForm] CustomerProfileDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(), cancellationToken), UpdatedMessage);
}
