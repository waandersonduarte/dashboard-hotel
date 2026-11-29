using HotelDashboard.Application.UseCases.Dashboard;
using HotelDashboard.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelDashboard.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly IDashboardSummaryUseCase _dashboardSummaryUseCase;
    public DashboardController(IDashboardSummaryUseCase dashboardSummaryUseCase)
    {
        _dashboardSummaryUseCase = dashboardSummaryUseCase;
    }

    [HttpGet("summary")]
    [Authorize]
    [ProducesResponseType(typeof(DashboardSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _dashboardSummaryUseCase.ExecuteAsync();
        return Ok(result);
    }
}
