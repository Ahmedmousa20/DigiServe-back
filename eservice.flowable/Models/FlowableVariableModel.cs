namespace integration.Models;

public class FlowableVariableModel
{
    public FlowableVariableModel()
    {
        Type = "string";
    }

    public string Name { get; set; } = default!;
    public object? Value { get; set; }
    public string Type { get; set; }
}
