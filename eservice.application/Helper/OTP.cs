using System.Security.Cryptography;

namespace Services.Helper;

public static class OTP
{
    private static readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();

    public static string Generate()
    {
        var bytes = new byte[4];
        rng.GetBytes(bytes);
        return (Math.Abs(Guid.NewGuid().GetHashCode()) % 10000).ToString("D4");
        // return BitConverter.ToUInt32(bytes, 0).ToString().Substring(0, 4);
    }
}
