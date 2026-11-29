using HotelDashboard.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HotelDashboard.Infrastructure.DataAccess.Repositories;

internal sealed class DashboardReadOnlyRepository : IDashboardReadOnlyRepository
{
    private readonly HotelDashboardDbContext _dbContext;

    public DashboardReadOnlyRepository(HotelDashboardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> GetTotalRoomsAsync() => await _dbContext.Rooms.CountAsync();
    public async Task<int> GetTotalGuestsAsync() => await _dbContext.Guests.CountAsync(g => g.Active);
    public async Task<int> GetOccupiedRoomsAsync() => await _dbContext.Rooms.CountAsync(r => r.Status == Domain.Enums.StatusRoomEnum.Occupied);
    public async Task<int> GetCleaningRoomsAsync() => await _dbContext.Rooms.CountAsync(r => r.Status == Domain.Enums.StatusRoomEnum.Cleaning);
    public async Task<int> GetAvailableRoomsAsync() => await _dbContext.Rooms.CountAsync(r => r.Status == Domain.Enums.StatusRoomEnum.Available);
    public async Task<int> GetTodayExpectedCheckinsAsync() => await _dbContext.Reservations.CountAsync(r => r.CheckinDate.Date == DateTime.Today);
    public async Task<int> GetTodayExpectedCheckoutsAsync() => await _dbContext.Reservations.CountAsync(r => r.CheckoutDate.Date == DateTime.Today);
    public async Task<int> GetMaintenanceRoomsAsync() => await _dbContext.Rooms.CountAsync(r => r.Status == Domain.Enums.StatusRoomEnum.Maintenance);
    public async Task<int> GetPendingReservationsAsync() => await _dbContext.Reservations.CountAsync(r => r.Status == Domain.Enums.StatusReservationEnum.Pending);
    public async Task<int> GetConfirmedReservationsAsync()=> await _dbContext.Reservations.CountAsync(r => r.Status == Domain.Enums.StatusReservationEnum.Confirmed);
}
