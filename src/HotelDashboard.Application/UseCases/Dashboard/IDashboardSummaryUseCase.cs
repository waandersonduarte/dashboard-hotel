using HotelDashboard.Communication.Responses;

namespace HotelDashboard.Application.UseCases.Dashboard;

public interface IDashboardSummaryUseCase
{
    Task<DashboardSummaryResponse> ExecuteAsync();
}
