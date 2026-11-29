using HotelDashboard.Communication.Requests;
using HotelDashboard.Communication.Responses;
using HotelDashboard.Domain.Exceptions;
using HotelDashboard.Domain.Repositories;
using HotelDashboard.Domain.Security.PasswordHashing;
using HotelDashboard.Domain.Security.Tokens;


namespace HotelDashboard.Application.UseCases.Login.WithEmailAndPassword;

public class LoginUseCase : ILoginUseCase
{
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepository _userRepository;
    private readonly IAccessTokenGenerator _accessTokenGenerator;

    public LoginUseCase(
        IPasswordHasher passwordHasher,
        IUserRepository userRepository,
        IAccessTokenGenerator accessTokenGenerator)
    {
        _passwordHasher = passwordHasher;
        _userRepository = userRepository;
        _accessTokenGenerator = accessTokenGenerator;
    }

    public async Task<ResponseRegisteredUserJson> ExecuteAsync(RequestLoginJson request)
    {
        var user = await _userRepository.GetByEmail(request.Email);
        if(user == null)
            throw new InvalidLoginException();

        var isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.Password);
        if(!isPasswordValid)
            throw new InvalidLoginException();

        return new ResponseRegisteredUserJson
        {
            Name = user.Name,
            Tokens = new ResponseTokensJson
            {
                AccessToken = _accessTokenGenerator.Generate(user)
            }
        };
    }
}
