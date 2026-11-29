using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Identity;

public interface ILoggedUser
{
    Task<User> Get();
    Guid GetUserId();
}
