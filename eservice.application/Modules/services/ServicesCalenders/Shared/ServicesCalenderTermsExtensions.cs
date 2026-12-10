using core.Models.Services;
using MediatR;
using services.Modules.services.ServicesCalenders.Queries.GetByRequestNumber;

namespace services.Modules.services.ServicesCalenders.Shared;

internal static class ServicesCalenderTermsExtensions
{
    public static async Task LoadServicesCalenderAsync(
        this ISender sender,
        TermsAndConditionsAgreementModel? terms,
        string? requestNumber,
        CancellationToken cancellationToken
    )
    {
        if (terms is null || string.IsNullOrWhiteSpace(requestNumber))
            return;

        var rows = (await sender.Send(
            new GetServicesCalenderByRequestNumberQuery(requestNumber),
            cancellationToken
        )).ToList();

        var docs = rows
            .Where(row => row.DocType.HasValue)
            .Select(row => new ServicesCalenderDocModel { DocId = row.DocId, DocType = row.DocType.Value })
            .ToList();

        terms.CalenderDocs = docs.Count == 0 ? null : docs;
        terms.CalenderDeclaration = rows.Count > 0 && rows.All(row => row.CalenderDeclaration);
    }
}
