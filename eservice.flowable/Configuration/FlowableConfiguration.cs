namespace integration.Configuration;

public class FlowableConfiguration
{
    public string BaseUrl { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string NewProcessDefinitionKey { get; set; }
    public string CancellationProcessDefinitionKey { get; set; }
    public string ModificationProcessDefinitionKey { get; set; }
    public string VisaProcessDefinitionKey { get; set; }
}
