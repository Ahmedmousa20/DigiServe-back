namespace integration.Models;

public class ExecutionQueryResponse<TModel>
{
    public List<TModel> Data { get; set; } = new();
}
