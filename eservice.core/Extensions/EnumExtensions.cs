using System.Text;
using core.Entities.services;
using static core.Enum.Enum;

namespace core.Extensions;

public static class EnumExtensions
{
    public static string GenerateRequestNumber(this ServiceType serviceType)
    {
        var sequence = new StringBuilder();

        switch (serviceType)
        {
            case ServiceType.Gathering:
                sequence.Append("MEET");
                break;

            case ServiceType.Workshop:
                sequence.Append("WRK");
                break;

            case ServiceType.Internship:
                sequence.Append("TRC");
                break;

            case ServiceType.Lecture:
                sequence.Append("LECT");
                break;

            case ServiceType.Exhibition:
                sequence.Append("EXH");
                break;

            case ServiceType.Informative:
                sequence.Append("INFO");
                break;

            case ServiceType.Awareness:
                sequence.Append("AWARE");
                break;

            case ServiceType.Auction:
                sequence.Append("AUCT");
                break;

            //case ServiceType.VisualArts:
            //    sequence.Append("VART");
            //    break;

            case ServiceType.Commercial:
                sequence.Append("COMM");
                break;

            case ServiceType.Consumptive:
                sequence.Append("CNG");
                break;

            case ServiceType.Employment:
                sequence.Append("EMP");
                break;

            case ServiceType.Charitable:
                sequence.Append("CHAR");
                break;

            case ServiceType.Conference:
                sequence.Append("CONF");
                break;

            case ServiceType.AccompanyingCommercial:
                sequence.Append("ACOM");
                break;
            case ServiceType.AccompanyingConsumptive:
                sequence.Append("ACNG");
                break;

            case ServiceType.Forum:
                sequence.Append("FORUM");
                break;

            case ServiceType.Seminar:
                sequence.Append("SEM");
                break;

            default:
                sequence.Append("GEN");
                break;
        }

        sequence.Append("-");
        sequence.Append(Guid.NewGuid().ToString("N")); // بدون Hyphens

        return sequence.ToString();
    }

    public static string GenerateNextApplicationNumber(this ServiceType serviceType, ApplicationInboxRequest lastInbox)
    {
        var sequence = new StringBuilder();

        var lastNumber = lastInbox.RequestNumber;

        switch (serviceType)
        {
            case ServiceType.Gathering:
                sequence.Append("MEET");
                break;

            case ServiceType.Workshop:
                sequence.Append("WRK");
                break;

            case ServiceType.Internship:
                sequence.Append("TRC");
                break;

            case ServiceType.Lecture:
                sequence.Append("LECT");
                break;

            case ServiceType.Exhibition:
                sequence.Append("EXH");
                break;

            case ServiceType.Informative:
                sequence.Append("INFO");
                break;

            case ServiceType.Awareness:
                sequence.Append("AWARE");
                break;

            case ServiceType.Auction:
                sequence.Append("AUCT");
                break;

            //case ServiceType.VisualArts:
            //    sequence.Append("VART");
            //    break;

            case ServiceType.Commercial:
                sequence.Append("COMM");
                break;

            case ServiceType.Consumptive:
                sequence.Append("CNG");
                break;

            case ServiceType.Employment:
                sequence.Append("EMP");
                break;

            case ServiceType.Charitable:
                sequence.Append("CHAR");
                break;

            case ServiceType.Conference:
                sequence.Append("CONF");
                break;

            case ServiceType.AccompanyingCommercial:
                sequence.Append("ACOM");
                break;
            case ServiceType.AccompanyingConsumptive:
                sequence.Append("ACNG");
                break;

            case ServiceType.Forum:
                sequence.Append("FORUM");
                break;

            case ServiceType.Seminar:
                sequence.Append("SEM");
                break;

            default:
                sequence.Append("GEN");
                break;
        }

        sequence.Append("-");
        sequence.Append(Guid.NewGuid().ToString("N")); // بدون Hyphens

        return sequence.ToString();
    }
}
