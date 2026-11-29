using FluentValidation.Results;
using HotelDashboard.Application.Validators.User;
using HotelDashboard.Communication.Requests;
using HotelDashboard.Communication.Responses;
using HotelDashboard.Domain.Exceptions;
using HotelDashboard.Domain.Identity;
using HotelDashboard.Domain.Repositories;
using HotelDashboard.Domain.Security.PasswordHashing;
using HotelDashboard.Domain.Security.Tokens;
using Mapster;

namespace HotelDashboard.Application.UseCases.User;

public class UserUseCase : IUserUseCase
{
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAccessTokenGenerator _accessTokenGenerator;
    private readonly ILoggedUser _loggedUser;

    public UserUseCase(IPasswordHasher passwordHasher,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IAccessTokenGenerator accessTokenGenerator,
        ILoggedUser loggedUser)
    {
        _passwordHasher = passwordHasher;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _accessTokenGenerator = accessTokenGenerator;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseRegisteredUserJson> RegisterAsync(RequestRegisterUsersAccountJson request)
    {
        await ValidateRegisterUser(request);

        var user = request.Adapt<Domain.Entities.User>();
        user.Password = _passwordHasher.HashPassword(request.Password);

        await _userRepository.AddAsync(user);
        await _unitOfWork.CommitAsync();

        return new ResponseRegisteredUserJson
        {
            Name = user.Name,
            Tokens = new ResponseTokensJson
            {
                AccessToken = _accessTokenGenerator.Generate(user)
            }
        };
    }

    public async Task<ResponseUserProfileJson> GetUserProfileAsync()
    {
        var loggedUser = await _loggedUser.Get();
        return loggedUser.Adapt<ResponseUserProfileJson>();
    }

    public async Task UpdateUserAsync(RequestUpdateUserJson request)
    {
        var loggedUser = await _loggedUser.Get();

        await ValidateUpdateUser(request, loggedUser);

        loggedUser.Name = request.Name;
        loggedUser.Email = request.Email;

        _userRepository.UpdateProfile(loggedUser);
        await _unitOfWork.CommitAsync();
    }

    public async Task ChangePasswordAsync(RequestChangePasswordJson request)
    {
        var loggedUser = await _loggedUser.Get();

        ValidateChangePassword(request, loggedUser);

        var hashedPassword = _passwordHasher.HashPassword(request.NewPassword);

        await _userRepository.UpdatePassword(loggedUser.Id, hashedPassword);
    }


    private async Task ValidateRegisterUser(RequestRegisterUsersAccountJson request)
    {
        var validator = new RegisterUserAccountValidator();
        var result = validator.Validate(request);

        var emailExist = await _userRepository.ExistActiveUserWithEmail(request.Email);
        if (emailExist)
            result.Errors.Add(new ValidationFailure(string.Empty, "Este e-mail já está em uso."));

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }

    private async Task ValidateUpdateUser(RequestUpdateUserJson request, Domain.Entities.User loggedUser)
    {
        var validator = new UpdateUserValidator();
        var result = validator.Validate(request);

        if (!loggedUser.Email.Equals(request.Email))
        {
            var userExist = await _userRepository.ExistActiveUserWithEmail(request.Email);
            if (userExist)
                result.Errors.Add(new ValidationFailure("email", "Este e-mail já está em uso."));
        }

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }

    private void ValidateChangePassword(RequestChangePasswordJson request, Domain.Entities.User loggedUser)
    {
        var result = new ChangePasswordValidator().Validate(request);

        if (!_passwordHasher.VerifyPassword(request.CurrentPassword, loggedUser.Password))
            result.Errors.Add(new ValidationFailure(string.Empty, "A senha atual está incorreta."));

        if (!result.IsValid)
            throw new ErrorOnValidationException(result.Errors.Select(equals => equals.ErrorMessage).ToList());
    }
}
