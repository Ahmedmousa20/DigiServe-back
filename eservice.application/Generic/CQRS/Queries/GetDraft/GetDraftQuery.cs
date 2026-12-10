

using MediatR;

namespace services.Generic.CQRS.Queries.GetDraft;


public class GetDraftQuery<TModel> : IRequest<TModel>
{
    public string RequestNumber { get; }

    public GetDraftQuery(string requestNumber)
    {
        RequestNumber = requestNumber;
    }
}

