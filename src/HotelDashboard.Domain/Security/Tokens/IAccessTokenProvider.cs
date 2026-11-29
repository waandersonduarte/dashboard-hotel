namespace HotelDashboard.Domain.Security.Tokens;

public interface IAccessTokenProvider
{
    string GetToken();
}
