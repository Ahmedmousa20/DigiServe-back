using System.Security.Cryptography;

namespace services.Helper;

public static class GlobalFunction
{
    public static DateTime convertUtcToLocalTime()
    {
        //var date = TimeZoneInfo.ConvertTimeFromUtc(
        //utcNow,
        // TimeZoneInfo.Local
        // );
        //return date;
        DateTime utcNow = DateTime.UtcNow;

        // Get server's local time zone dynamically
        TimeZoneInfo localZone = TimeZoneInfo.Local;

        // Convert UTC to local time
        DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, localZone);
        return localTime;
    }

    public static DateTime GetLocalTime(string timeZoneId)
    {
        return DateTime.Now;
        //var t2 = DateTime.UtcNow;
        //var t3 = DateTime.FromOADate;

        //DateTime utcNow = DateTime.Now;
        //TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        //return TimeZoneInfo.ConvertTimeFromUtc(utcNow, zone);
    }

    public static long GenerateSecureLicenseNumber(int length = 10)
    {
        if (length < 1 || length > 18)
            throw new ArgumentException("Length must be between 1 and 18.");

        var bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);

        long result = (bytes[0] % 9) + 1; // First digit: 1-9

        for (int i = 1; i < length; i++)
        {
            result = result * 10 + (bytes[i] % 10);
        }

        return result;
    }

    /// <summary>
    /// Formats a stored Hijri date string (expected "yyyy-MM-dd") as "dd-MM-yyyy".
    /// The parts are reordered as text and never parsed into a <see cref="DateTime"/>, because a Hijri
    /// date such as 1448-02-30 is not a valid Gregorian date and DateTime.Parse throws on it.
    /// Unrecognized or empty values are returned as-is instead of throwing.
    /// </summary>
    public static string FormatHijriDate(string? hijriDate)
    {
        if (string.IsNullOrWhiteSpace(hijriDate))
            return string.Empty;

        // Drop any time component ("1448-02-30 00:00:00" / "1448-02-30T00:00:00").
        var value = hijriDate.Trim().Split(' ', 'T')[0];
        var parts = value.Split('-', '/');

        if (parts.Length == 3 && parts[0].Length == 4)
        {
            return $"{parts[2].PadLeft(2, '0')}-{parts[1].PadLeft(2, '0')}-{parts[0]}";
        }

        return value;
    }

    public static DateTime GetSaudiDateToday()
    {
        var saudiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
        DateTime saudiNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saudiTimeZone);

        return saudiNow.Date;
    }
}
