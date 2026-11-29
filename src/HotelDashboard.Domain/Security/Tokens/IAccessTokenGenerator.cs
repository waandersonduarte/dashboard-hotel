using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Security.Tokens;

public interface IAccessTokenGenerator
{
    string Generate(User user);
}
