using System.Data;
using AutoMapper;
using core.Extensions;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.services.Meetings.Internships.Modification.Commands.Update.UpdateInternshipModificationRequest;

internal class UpdateInternshipModificationRequestHandler(
    IInternshipModificationRepository internshipModificationRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IApplicationInboxRequestRepository applicationInboxRequestRepository
) : IRequestHandler<UpdateInternshipModificationRequestCommand, bool>
{
    public async Task<bool> Handle(
        UpdateInternshipModificationRequestCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        var entity = await internshipModificationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == entity.RequestNumber,
            cancellationToken
        );

        if (request.Model.NameModel.HasValue())
        {
            mapper.Map(request.Model.NameModel, entity);
            mapper.Map(request.Model.NameModel, inbox);
        }

        if (request.Model.DateModel.HasValue())
        {
            mapper.Map(request.Model.DateModel, entity);
            mapper.Map(request.Model.DateModel, inbox);
        }

        internshipModificationRepository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
