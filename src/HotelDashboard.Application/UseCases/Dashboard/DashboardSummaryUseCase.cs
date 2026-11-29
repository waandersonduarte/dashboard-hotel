using HotelDashboard.Communication.Responses;
using HotelDashboard.Domain.Repositories;

namespace HotelDashboard.Application.UseCases.Dashboard;

public class DashboardSummaryUseCase : IDashboardSummaryUseCase
{
    private readonly IDashboardReadOnlyRepository _dashboardReadOnlyRepository;

    public DashboardSummaryUseCase(IDashboardReadOnlyRepository dashboardReadOnlyRepository)
    {
        _dashboardReadOnlyRepository = dashboardReadOnlyRepository;
    }

    public async Task<DashboardSummaryResponse> ExecuteAsync()
    {
        var totalRooms = await _dashboardReadOnlyRepository.GetTotalRoomsAsync();
        var maintenanceRooms = await _dashboardReadOnlyRepository.GetMaintenanceRoomsAsync();
        var operationalRooms = totalRooms - maintenanceRooms;
        var occupiedRooms = await _dashboardReadOnlyRepository.GetOccupiedRoomsAsync();

        var occupanceyRate = operationalRooms > 0
            ? Math.Round((decimal)occupiedRooms / operationalRooms * 100, 2)
            : 0;

        return new DashboardSummaryResponse
        {
            TotalGuests = await _dashboardReadOnlyRepository.GetTotalGuestsAsync(),
            TotalRooms = totalRooms,
            AvailableRooms = await _dashboardReadOnlyRepository.GetAvailableRoomsAsync(),
            OccupiedRooms = occupiedRooms,
            MaintenanceRooms = maintenanceRooms,
            CleaningRooms = await _dashboardReadOnlyRepository.GetCleaningRoomsAsync(),
            PendingReservations = await _dashboardReadOnlyRepository.GetPendingReservationsAsync(),
            ConfirmedReservations = await _dashboardReadOnlyRepository.GetConfirmedReservationsAsync(),
            TodayExpectedCheckins = await _dashboardReadOnlyRepository.GetTodayExpectedCheckinsAsync(),
            TodayExpectedCheckouts = await _dashboardReadOnlyRepository.GetTodayExpectedCheckoutsAsync(),
            OccupancyRate = occupanceyRate
        };
    }
}
