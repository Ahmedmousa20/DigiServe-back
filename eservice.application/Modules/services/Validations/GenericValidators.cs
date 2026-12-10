using FluentValidation;

namespace services.Modules.services.Validations;

public static class GenericValidators
{
    public static IRuleBuilderOptions<T, string?> MaxLengthWithMessage<T>(
        this IRuleBuilder<T, string?> rule,
        int maxLength,
        string errorMessageSuffix
    )
    {
        return rule.MaximumLength(maxLength).WithMessage("{PropertyName} " + errorMessageSuffix);
    }

    // new: for numbers / ranges
    public static IRuleBuilderOptions<T, TProperty> InclusiveBetweenWithMessage<T, TProperty>(
        this IRuleBuilder<T, TProperty> rule,
        TProperty from,
        TProperty to,
        string errorMessageTemplate
    )
        where TProperty : IComparable<TProperty>, IComparable
    {
        var formattedMessage = string.Format(errorMessageTemplate, from, to);

        return rule.InclusiveBetween(from, to).WithMessage("{PropertyName} " + formattedMessage);
    }
}
