using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using PhoneNumbers;
using static core.Enum.Enum;
using ApplicationRequestStatus = core.Enum.Enum.ApplicationRequestStatus;
using EnumClass = System.Enum;

namespace core.Extensions;

public static class StringExtensions
{
    public static bool HasValue(this string value)
    {
        return !string.IsNullOrWhiteSpace(value) && !string.IsNullOrEmpty(value);
    }

    public static bool IsValidPassword(this string password)
    {
        var regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
        return password.HasValue() && regex.IsMatch(password);
    }

    public static bool IsValidEmail(this string email)
    {
        var regex = new Regex(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );
        return email.HasValue() && new EmailAddressAttribute().IsValid(email) && regex.IsMatch(email);
    }

    public static bool IsValidPhone(this string phone)
    {
        try
        {
            var phoneNumberUtil = PhoneNumberUtil.GetInstance();
            var phoneNumber = phoneNumberUtil.Parse(phone, null);
            return phoneNumberUtil.IsValidNumber(phoneNumber);
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static bool IsValidGuid(this string value) => Guid.TryParse(value, out var result);

    private static readonly JsonSerializerSettings _newtonsoftSettings = new()
    {
        Converters = { new TimeOnlyNewtonsoftConverter() },
    };

    public static bool CanDeserialize<TModel>(this string jsonValue)
    {
        try
        {
            var x = JsonConvert.DeserializeObject<TModel>(jsonValue, _newtonsoftSettings);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public static TModel Deserialize<TModel>(this string jsonValue)
    {
        return JsonConvert.DeserializeObject<TModel>(jsonValue, _newtonsoftSettings);
    }

    public static ApplicationRequestStatus ConvertApplicationRequestStatusEnumValue(this string value)
    {
        if (EnumClass.TryParse<ApplicationRequestStatus>(value, out var statusEnum))
        {
            return statusEnum;
        }
        throw new InvalidCastException(
            $"Can't cast enum value => ${value} to value in ${nameof(ApplicationRequestStatus)} enum"
        );
    }

    public static Decision ConvertDecisionEnumValue(this string value)
    {
        if (EnumClass.TryParse<Decision>(value, out var statusEnum))
        {
            return statusEnum;
        }
        throw new InvalidCastException($"Can't cast enum value => ${value} to value in ${nameof(Decision)} enum");
    }

    public static ServiceType ConvertToServiceTypeEnumValue(this string value)
    {
        if (EnumClass.TryParse<ServiceType>(value, out var statusEnum))
        {
            return statusEnum;
        }
        throw new InvalidCastException($"Can't cast enum value => ${value} to value in ${nameof(ServiceType)} enum");
    }

    public static string? ToBase64Utf8(this string value)
    {
        if (!value.HasValue())
            return value;

        var bytes = Encoding.UTF8.GetBytes(value);
        return Convert.ToBase64String(bytes);
    }

    public static string? FromBase64Utf8(this string value)
    {
        if (!value.HasValue())
            return value;

        var bytes = Convert.FromBase64String(value);
        return Encoding.UTF8.GetString(bytes);
    }
}

/// <summary>
/// Newtonsoft.Json converter for <see cref="TimeOnly"/> and <see cref="Nullable{TimeOnly}"/>
/// (not natively supported by Newtonsoft).
/// Handles: "HH:mm:ss", "HH:mm" strings, ISO-8601 datetime strings,
/// and DateTime objects (auto-parsed by Newtonsoft's DateParseHandling).
/// </summary>
public class TimeOnlyNewtonsoftConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(TimeOnly) || objectType == typeof(TimeOnly?);
    }

    public override object? ReadJson(
        JsonReader reader,
        Type objectType,
        object? existingValue,
        JsonSerializer serializer
    )
    {
        if (reader.TokenType == JsonToken.Null)
            return null;

        // Newtonsoft auto-parses date-like strings into DateTime (DateParseHandling.DateTime)
        if (reader.TokenType == JsonToken.Date && reader.Value is DateTime dt)
            return TimeOnly.FromDateTime(dt);

        if (reader.TokenType == JsonToken.String)
        {
            var str = reader.Value?.ToString();
            if (string.IsNullOrWhiteSpace(str))
                return objectType == typeof(TimeOnly?) ? null : TimeOnly.MinValue;

            // Try "HH:mm:ss" or "HH:mm"
            if (
                TimeOnly.TryParseExact(
                    str,
                    new[] { "HH:mm:ss", "HH:mm" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var time
                )
            )
                return time;

            // Fall back: parse as DateTime then extract time
            if (DateTime.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                return TimeOnly.FromDateTime(parsed);

            throw new JsonSerializationException($"Cannot convert \"{str}\" to TimeOnly.");
        }

        throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing TimeOnly.");
    }

    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        if (value is TimeOnly t)
            writer.WriteValue(t.ToString("HH:mm:ss"));
        else
            writer.WriteNull();
    }
}
