using AutoMapper;
using core.Models.SharedModels.Requests;

namespace services.Mapping;

public interface ISharedModelBuilder
{
    //
}

public class SharedModelBuilder(IMapper mapper)
{
    private readonly SharedModel _model = new();

    public SharedModelBuilder WithName(string value, bool applyValidation = true)
    {
        _model.Name = (applyValidation, value);
        return this;
    }

    public SharedModelBuilder WithEmail(string value, bool applyValidation = true)
    {
        _model.Email = (applyValidation, value);
        return this;
    }

    public SharedModel Build()
    {
        try
        {
            //mapper.Map(,)
        }
        catch (Exception)
        {
            throw;
        }
        return _model;
    }
}
