namespace integration.Models;

public class CompleteTaskPayloadModel
{
    public string Action { get; set; } = "complete";
    public List<FlowableVariableModel> Variables { get; set; } = new();
}
