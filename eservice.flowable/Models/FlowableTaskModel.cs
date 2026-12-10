namespace integration.Models;

public class FlowableTaskModel
{
    public FlowableTaskModel()
    {
        Variables = new();
    }

    public string Id { get; set; }
    public string Assignee { get; set; }

    // The BPMN userTask id, e.g. "licenseManagerReviewTask"
    public string TaskDefinitionKey { get; set; }
    public string CreateTime { get; set; }
    public string DueDate { get; set; }
    public string ClaimTime { get; set; }
    public string ProcessInstanceId { get; set; }
    public List<FlowableVariableModel> Variables { get; set; }
}
