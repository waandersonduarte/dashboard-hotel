using FluentValidation;
using HotelDashboard.Application.UseCases.Shared.Validators;
using HotelDashboard.Communication.Requests;
using HotelDashboard.Domain.Extensions;

namespace HotelDashboard.Application.Validators.User;

public class RegisterUserAccountValidator : AbstractValidator<RequestRegisterUsersAccountJson>
{
    public RegisterUserAccountValidator()
    {
        RuleFor(user => user.Name).NotEmpty().WithMessage("O nome é obrigatório.");
        RuleFor(user => user.Email).NotEmpty().WithMessage("O email é obrigatório.");
        RuleFor(user => user.Password).Password();
        When(user => user.Email.IsNotEmpty(), () =>
        {
            RuleFor(user => user.Email).EmailAddress().WithMessage("O email informado não é válido.");
        });
    }
}