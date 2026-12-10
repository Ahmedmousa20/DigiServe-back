using FluentValidation;

namespace eserviceApi.Pipeline;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        //if (_validators.Any())
        //{
        //    var context = new ValidationContext<TRequest>(request);
        //    var failures = new List<FluentValidation.Results.ValidationFailure>();
        //    foreach (var validator in _validators)
        //    {
        //        var result = await validator.ValidateAsync(context, cancellationToken);
        //        failures.AddRange(result.Errors.Where(e => e != null));
        //        if (failures.Count > 0)
        //            break;
        //    }

        //    if (failures.Count != 0)
        //        throw new FluentValidation.ValidationException(failures.FirstOrDefault().ErrorMessage, failures);
        //}

        return await next();
    }
}
