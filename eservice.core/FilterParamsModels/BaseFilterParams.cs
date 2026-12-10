namespace Core.FilterParamsModels;

public abstract class BaseFilterParams : IFilterMarker
{
    public abstract string Schema { get; }
}
