namespace HotelDashboard.Domain.Repositories;

public interface IDashboardReadOnlyRepository
{
    Task<int> GetTotalGuestsAsync();
    Task<int> GetTotalRoomsAsync();
    Task<int> GetAvailableRoomsAsync();
    Task<int> GetOccupiedRoomsAsync();
    Task<int> GetMaintenanceRoomsAsync();
    Task<int> GetCleaningRoomsAsync();
    Task<int> GetPendingReservationsAsync();
    Task<int> GetConfirmedReservationsAsync();
    Task<int> GetTodayExpectedCheckinsAsync();
    Task<int> GetTodayExpectedCheckoutsAsync();
}
