using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Employees.Commands.CreateEmployee;
using ElectronicStore.Application.Features.Employees.Queries.GetEmployeeById;
using ElectronicStore.Application.Features.Employees.Queries.GetEmployees;
using ElectronicStore.Application.Features.Employees.Queries.SearchEmployees;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class EmployeeController(ISender sender) : ApiController(sender)
{
    private const int EmployeePageSize = 10;
    private const string UpdatedMessage = "Employee updated successfully.";

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> GetAll(
        int pageNumber = 1, int pageSize = EmployeePageSize, CancellationToken cancellationToken = default) =>
        Ok(await Sender.Send(new GetEmployeesQuery(pageNumber, pageSize), cancellationToken));

    [HttpGet("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetEmployeeByIdQuery(id), cancellationToken));

    [HttpGet("search")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> SearchByPhone(string? phone, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new SearchEmployeesQuery(phone), cancellationToken));

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Update(int id, [FromForm] EmployeeDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(id), cancellationToken), UpdatedMessage);

    /// <summary>The new employee receives a random first password by email.</summary>
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> CreateEmployee(
        [FromBody] CreateEmployeeCommand command, CancellationToken cancellationToken) =>
        FromResult(
            await Sender.Send(command, cancellationToken),
            employeeId => new { message = "Add new employee success", EmployeeID = employeeId });

    [HttpPut("EditMyProfile")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> UpdateMyProfile(
        [FromForm] EmployeeProfileDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(), cancellationToken), UpdatedMessage);
}
