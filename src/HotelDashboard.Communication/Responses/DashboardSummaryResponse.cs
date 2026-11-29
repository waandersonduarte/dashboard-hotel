namespace HotelDashboard.Communication.Responses;

public class DashboardSummaryResponse
{
    public int TotalGuests { get; set; }
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public int CleaningRooms { get; set; }
    public int PendingReservations { get; set; }
    public int ConfirmedReservations { get; set; }
    public int TodayExpectedCheckins { get; set; }
    public int TodayExpectedCheckouts { get; set; }
    public decimal OccupancyRate { get; set; }
}
