using FluentValidation;
using HotelDashboard.Application.UseCases.Shared.Validators;
using HotelDashboard.Communication.Requests;

namespace HotelDashboard.Application.Validators.User;

public class ChangePasswordValidator : AbstractValidator<RequestChangePasswordJson>
{
    public ChangePasswordValidator()
    {
        RuleFor(request => request.NewPassword).Password();
    }
}
