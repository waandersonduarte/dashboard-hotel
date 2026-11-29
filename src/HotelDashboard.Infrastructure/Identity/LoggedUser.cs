using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using HotelDashboard.Domain.Entities;
using HotelDashboard.Domain.Identity;
using HotelDashboard.Domain.Security.Tokens;
using HotelDashboard.Infrastructure.DataAccess;

namespace HotelDashboard.Infrastructure.Identity;

internal sealed class LoggedUser : ILoggedUser
{
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly HotelDashboardDbContext _dbContext;

    public LoggedUser(IAccessTokenProvider accessTokenProvider, HotelDashboardDbContext dbContext)
    {
        _accessTokenProvider = accessTokenProvider;
        _dbContext = dbContext;
    }

    public async Task<User> Get()
    {
        var userId = GetUserId();

        return await _dbContext
            .Users
            .AsNoTracking()
            .FirstAsync(user => user.Active && user.Id == userId);
    }

    public Guid GetUserId()
    {
        var accessToken = _accessTokenProvider.GetToken();
        var handler = new JsonWebTokenHandler();

        var jsonWebToken = handler.ReadJsonWebToken(accessToken);
        var subject = jsonWebToken.Subject;

        return Guid.Parse(subject);
    }
}
