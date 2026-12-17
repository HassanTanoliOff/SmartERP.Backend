using Application.DTOs;
using Core.Enums;
using FluentValidation;

namespace Application.Validators;

public sealed class UserCreationRequestValidator : AbstractValidator<UserCreationRequest>
{
    public UserCreationRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First Name field is required.")
            .Length(3, 100)
            .WithMessage("Name must be form 3 to 100 character long.");
        RuleFor(x => x.LastName)
            .Length(3, 20)
            .WithMessage("Last name must be 3 to 20 letters long.");
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email Field is required.")
            .EmailAddress()
            .WithMessage(Constants.Messages.Validation.InvalidEmail);
        RuleFor(x => x.Role)
            .NotEmpty()
            .IsInEnum()
            .NotEqual(UserRoles.Anonymous)
            .WithMessage("Assign a valid user role.");
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .Length(8, 50)
            .WithMessage("Password must be 8 to 50 characters long.");
        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithMessage("Confirm Password field is required.")
            .Equal(x => x.Password)
            .WithMessage("Confirm Password and Password does not match.");
        RuleFor(x => x.Phone)
            .NotEmpty()
            .WithMessage("Phone/ Mobile is a required field.")
            .MaximumLength(20)
            .WithMessage("Phone number is too " + "long.");
        RuleFor(x => x.Address).MaximumLength(500).WithMessage("Address is too long.");
    }
}
