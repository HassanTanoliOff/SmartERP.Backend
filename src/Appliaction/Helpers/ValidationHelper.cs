using Application.Exceptions;
using FluentValidation;

namespace Application.Helpers;

public static class ValidationHelper
{
    public static async Task ValidateAndThrowAsync<T>(IValidator<T> validator, T request)
    {
        var result = await validator.ValidateAsync(request);
        if (result.IsValid)
            return;

        var errors = result
            .Errors.GroupBy(err => err.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(err => err.ErrorMessage).ToArray()
            );
        throw new RequestValidationException(errors);
    }
}
