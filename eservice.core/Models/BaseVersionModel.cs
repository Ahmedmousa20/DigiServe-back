namespace Core.Models;

public class BaseVersionModel
{
    public byte[] ConcurrencyUpdateVersion { get; set; } = null!;
}
