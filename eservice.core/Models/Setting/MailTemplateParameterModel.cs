namespace core.Models.Setting;

public class MailTemplateParameterModel
{
    public int Id { get; set; }
    public int? MessageTypeId { get; set; }
    public string? ParameterName { get; set; }
    public string? ParameterNameDescription { get; set; }
}
