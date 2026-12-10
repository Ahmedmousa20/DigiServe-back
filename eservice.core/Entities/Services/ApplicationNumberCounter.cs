using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services;

/// <summary>
/// Last application-number sequence issued per prefix and year. Incremented atomically by
/// <c>IApplicationNumberService</c>; never saved through the change tracker.
/// </summary>
[Table(nameof(ApplicationNumberCounter), Schema = "Services")]
public class ApplicationNumberCounter
{
    public string Prefix { get; set; } = null!;
    public int Year { get; set; }
    public long LastSeq { get; set; }
}
