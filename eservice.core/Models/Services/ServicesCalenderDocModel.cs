using static core.Enum.Enum;

namespace core.Models.Services;

public sealed class ServicesCalenderDocModel
{
    public string DocId { get; set; }
    public CalenderDocType DocType { get; set; }
}
