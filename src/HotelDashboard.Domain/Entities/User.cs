namespace HotelDashboard.Domain.Entities;

public class User
{
    public Guid Id { get; private set; } 
    public bool Active { get; set; } = true;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
