using HotelDashboard.Domain.Identity;
using HotelDashboard.Domain.Repositories;
using HotelDashboard.Domain.Security.PasswordHashing;
using HotelDashboard.Domain.Security.Tokens;
using HotelDashboard.Infrastructure.DataAccess;
using HotelDashboard.Infrastructure.DataAccess.Repositories;
using HotelDashboard.Infrastructure.Identity;
using HotelDashboard.Infrastructure.Security.PasswordHashing;
using HotelDashboard.Infrastructure.Security.Tokens.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HotelDashboard.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRepositories();
        services.AddTokensHandlers(configuration);
        services.AddSecurity(configuration);
        services.AddScoped<ILoggedUser, LoggedUser>();

        services.AddDbContext<HotelDashboardDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DbConnection"));
        });
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IGuestRepository, GuestRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<ICheckinRepository, CheckinRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IConsumptionRepository, ConsumptionRepository>();
        services.AddScoped<IChargeRepository, ChargeRepository>();
        services.AddScoped<ICheckoutRepository, CheckoutRepository>();
        services.AddScoped<IDashboardReadOnlyRepository, DashboardReadOnlyRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
    }

    private static void AddTokensHandlers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAccessTokenGenerator>(provider =>
        {
            var expirationTimeInMinutes = configuration.GetValue<uint>("Jwt:ExpirationTimeMinutes");
            var signingKey = configuration.GetValue<string>("Jwt:SigningKey")!;
            return new JwtTokenHandler(expirationTimeInMinutes, signingKey);
        });
    }

    private static void AddSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTokensHandlers(configuration);
        services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();
    }
}