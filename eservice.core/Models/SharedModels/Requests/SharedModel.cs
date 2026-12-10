namespace core.Models.SharedModels.Requests;

public class SharedModel
{
    public SharedModel()
    {
        Name = (true, default);
        Email = (true, default);
    }

    public (bool ApplyValidation, string Value) Name { get; set; }
    public (bool ApplyValidation, string Value) Email { get; set; }
}
