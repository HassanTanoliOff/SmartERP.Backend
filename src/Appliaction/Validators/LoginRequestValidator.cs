using Application.DTOs;
using FluentValidation;

namespace Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is Required.")
            .EmailAddress()
            .WithMessage(Constants.Messages.Validation.InvalidEmail);
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password is too short.")
            .MaximumLength(100)
            .WithMessage("Password is too long max length 100.");
    }
}
