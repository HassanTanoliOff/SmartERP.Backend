using Application.DTOs;
using FluentValidation;

namespace Application.Validators;

public class RegistrationRequestValidator : AbstractValidator<RegistrationRequest>
{
    public RegistrationRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MinimumLength(3)
            .WithMessage("Name is " + "too short enter a valid name.")
            .MaximumLength(100)
            .WithMessage("Name is too long max 30 characters.");
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be a valid email address.");
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long.")
            .MaximumLength(100)
            .WithMessage("Password is too long pick a smaller password.");
        RuleFor(x => x.Phone).MaximumLength(20).WithMessage("Phone number is too long.");
    }
}
