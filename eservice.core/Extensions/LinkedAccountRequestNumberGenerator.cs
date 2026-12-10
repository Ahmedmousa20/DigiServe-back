using System.Text.RegularExpressions;
using core.Extensions;
using static core.Enum.Enum;

public static class LinkedAccountRequestNumberGenerator
{
    private static readonly Regex Rx = new(@"^(?<prefix>[A-Za-z]+)(?<year>\d{4})-(?<seq>\d+)$", RegexOptions.Compiled);

    public static string GenerateRequestNumber(this EntityTypesEnum entityType, string? lastRequestNumber)
    {
        string prefix = entityType.GetPrefix();
        int year = DateTime.UtcNow.Year;

        long nextSeq = 7_0000;

        if (lastRequestNumber.HasValue())
        {
            var m = Rx.Match(lastRequestNumber.Trim());

            if (m.Success)
            {
                string lastPrefix = m.Groups["prefix"].Value;
                int lastYear = int.Parse(m.Groups["year"].Value);
                long lastSeq = long.Parse(m.Groups["seq"].Value);

                if (lastYear == year && string.Equals(lastPrefix, prefix, StringComparison.OrdinalIgnoreCase))
                {
                    nextSeq = lastSeq >= 70000 ? lastSeq + 1 : 70000;
                }
            }
        }

        return $"{prefix}{year}-{nextSeq}";
    }

    public static string GetPrefix(this EntityTypesEnum entityType) =>
        entityType switch
        {
            EntityTypesEnum.Speaker => "UP",
            EntityTypesEnum.GovernmentalOrganization => "UP",
            EntityTypesEnum.CapabilitiesHeadquarter => "UP",
            EntityTypesEnum.Company => "UP",
            EntityTypesEnum.CharitableOrganization => "UP",
            EntityTypesEnum.ProfessionalScientificHealthAssociation => "UP",
            EntityTypesEnum.TrainingCenter => "UP",

            _ => throw new ArgumentOutOfRangeException(nameof(entityType), entityType, "Unknown service type"),
        };
}
