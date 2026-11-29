using HotelDashboard.Communication.Requests;
using HotelDashboard.Communication.Responses;

namespace HotelDashboard.Application.UseCases.Login.WithEmailAndPassword;

public interface ILoginUseCase
{
    Task<ResponseRegisteredUserJson> ExecuteAsync(RequestLoginJson request);
}