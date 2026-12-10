namespace integration.Models;

public class StartProcessInstancePayloadModel
{
    public string ProcessDefinitionKey { get; set; } = default!;
    public List<FlowableVariableModel> Variables { get; set; } = new();
}
