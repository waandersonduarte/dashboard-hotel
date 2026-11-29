using HotelDashboard.Communication.Requests;
using HotelDashboard.Communication.Responses;

namespace HotelDashboard.Application.UseCases.User;

public interface IUserUseCase
{
    Task<ResponseRegisteredUserJson> RegisterAsync(RequestRegisterUsersAccountJson request);
    Task<ResponseUserProfileJson> GetUserProfileAsync();
    Task UpdateUserAsync(RequestUpdateUserJson request);
    Task ChangePasswordAsync(RequestChangePasswordJson request);
}
