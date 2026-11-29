using HotelDashboard.Application.Services.Charges;
using HotelDashboard.Application.Services.Reservations;
using HotelDashboard.Application.UseCases.Checkin;
using HotelDashboard.Application.UseCases.Checkout;
using HotelDashboard.Application.UseCases.Consumption;
using HotelDashboard.Application.UseCases.Dashboard;
using HotelDashboard.Application.UseCases.Guest;
using HotelDashboard.Application.UseCases.Login.WithEmailAndPassword;
using HotelDashboard.Application.UseCases.Payment;
using HotelDashboard.Application.UseCases.Reservation;
using HotelDashboard.Application.UseCases.Room;
using HotelDashboard.Application.UseCases.User;
using Microsoft.Extensions.DependencyInjection;

namespace HotelDashboard.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IGuestUseCase, GuestUseCase>();
        services.AddScoped<IRoomUseCase, RoomUseCase>();
        services.AddScoped<ICheckinUseCase, CheckinUseCase>();
        services.AddScoped<IReservationUseCase, ReservationUseCase>();
        services.AddScoped<IPaymentUseCase, PaymentUseCase>();
        services.AddScoped<IConsumptionUseCase, ConsumptionUseCase>();
        services.AddScoped<IChargeService, ChargeService>();
        services.AddScoped<IReservationConfirmationService, ReservationConfirmationService>();
        services.AddScoped<ICheckoutUseCase, CheckoutUseCase>();
        services.AddScoped<IDashboardSummaryUseCase, DashboardSummaryUseCase>();
        services.AddScoped<IUserUseCase, UserUseCase>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();
    }
}