using ElectronicStore.Application.Features.Statistics.Queries.GetDailyStatistics;
using ElectronicStore.Application.Features.Statistics.Queries.GetMonthlyStatistics;
using ElectronicStore.Application.Features.Statistics.Queries.GetYearlyStatistics;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Staff)]
public sealed class StatisticsController(ISender sender) : ApiController(sender)
{
    [HttpGet("by-day")]
    public async Task<IActionResult> GetByDay([FromQuery] DateTime? date, CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetDailyStatisticsQuery(date), cancellationToken));

    [HttpGet("by-month")]
    public async Task<IActionResult> GetByMonth([FromQuery] int? month, [FromQuery] int? year, CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetMonthlyStatisticsQuery(month, year), cancellationToken));

    [HttpGet("by-year")]
    public async Task<IActionResult> GetByYear([FromQuery] int? year, CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetYearlyStatisticsQuery(year), cancellationToken));
}
