using System.Reflection;
using Services.Error;

namespace eservice.tests;

/// <summary>
/// Error keys are the API contract: the backend returns the key, and eservice_external
/// and eservice_internal look it up in their i18n files. A renamed, blank or duplicated
/// key is a breaking change for both frontends that no compiler catches.
/// </summary>
public class ErrorKeyContractTests
{
    private static IReadOnlyList<(string Name, string Value)> Keys()
    {
        return typeof(ErrorMessages)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(f => f is { IsLiteral: true, IsInitOnly: false } && f.FieldType == typeof(string))
            .Select(f => (f.Name, (string)f.GetRawConstantValue()!))
            .ToList();
    }

    [Fact]
    public void There_are_error_keys_to_check()
    {
        // Guards against the reflection above silently finding nothing after a refactor.
        Assert.NotEmpty(Keys());
    }

    [Fact]
    public void No_error_key_is_blank()
    {
        string[] blank = Keys()
            .Where(k => string.IsNullOrWhiteSpace(k.Value))
            .Select(k => k.Name)
            .ToArray();

        Assert.True(
            blank.Length == 0,
            $"These error keys have no value, so the frontends receive an empty key: {string.Join(", ", blank)}"
        );
    }

    /// <summary>
    /// Keys that already violate the convention on 2026-09-30. They are frozen here so a
    /// <em>new</em> malformed key fails the build while the existing ones do not. Renaming
    /// any of them is a breaking change for both frontends, so each removal from this list
    /// needs a matching i18n change in eservice_external and eservice_internal.
    /// This list should only ever get shorter.
    /// </summary>
    private static readonly HashSet<string> GrandfatheredKeys = new(StringComparer.Ordinal)
    {
        "EmailAlreadyExists",
        "Number_NOT_VALID",
        "Name_NOT_VALID",
        "Name_NOT_EXIST",
        "FKRequestId_RQUIERD",
        "InvoiceNumber",
        "InvoiceAmount",
        "Not_IS_REQUIRED",
        "EditReason_IS_REQUIRED",
        "Guarantee_Request_ModificationOrCancellation_NotAllowed_ForCancelledOrRejected",
        "Guarantee_Request_Modification_LimitExceeded",
        "Guarantee_Request_Cancellation_LimitExceeded",
        "Guarantee_Request_Modification_NotAllowed_InProgressExists",
        "Guarantee_Request_CANCELLATION_NotAllowed_InProgressExists",
        "MUST_BE_BETWEEN_RANGE",
    };

    [Fact]
    public void New_error_keys_are_upper_snake_case()
    {
        string[] offenders = Keys()
            .Where(k => !GrandfatheredKeys.Contains(k.Name))
            .Where(k => !IsUpperSnakeCase(k.Value))
            .Select(k => $"{k.Name} = \"{k.Value}\"")
            .ToArray();

        Assert.True(
            offenders.Length == 0,
            "Error keys must be UPPER_SNAKE_CASE so the frontend i18n files stay predictable:"
                + Environment.NewLine
                + string.Join(Environment.NewLine, offenders)
        );
    }

    [Fact]
    public void The_grandfathered_list_has_no_stale_entries()
    {
        // Once a key is cleaned up, its entry has to leave the list above, otherwise the
        // list stops describing reality and quietly excuses future mistakes.
        (string Name, string Value)[] all = Keys().ToArray();

        string[] stale = GrandfatheredKeys
            .Where(name =>
            {
                (string Name, string Value) match = all.FirstOrDefault(k => k.Name == name);
                return match.Name is null || IsUpperSnakeCase(match.Value);
            })
            .ToArray();

        Assert.True(
            stale.Length == 0,
            "These keys no longer need grandfathering; remove them from GrandfatheredKeys: "
                + string.Join(", ", stale)
        );
    }

    /// <summary>
    /// Placeholders such as <c>{PropertyName}</c> and <c>{MaxLength}</c> are substituted
    /// before the key reaches the client, so they are removed before the check.
    /// </summary>
    private static bool IsUpperSnakeCase(string key)
    {
        string withoutPlaceholders = System.Text.RegularExpressions.Regex.Replace(
            key,
            @"\{[A-Za-z0-9]*\}",
            string.Empty
        );

        return System.Text.RegularExpressions.Regex.IsMatch(withoutPlaceholders, @"^[A-Z0-9_]*$");
    }

    [Fact]
    public void No_two_constants_share_the_same_error_key()
    {
        // Two names mapping to one key means two different failures are indistinguishable
        // to the user, and whoever localizes them cannot tell them apart.
        string[] duplicates = Keys()
            .GroupBy(k => k.Value, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .Select(g => $"\"{g.Key}\" <- {string.Join(", ", g.Select(k => k.Name))}")
            .ToArray();

        Assert.True(
            duplicates.Length == 0,
            "These error keys are declared more than once:"
                + Environment.NewLine
                + string.Join(Environment.NewLine, duplicates)
        );
    }
}
