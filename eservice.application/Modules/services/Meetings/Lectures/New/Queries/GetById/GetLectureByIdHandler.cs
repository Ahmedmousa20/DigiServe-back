using AutoMapper;
using core.Entities.Payments;
using core.Entities.Services;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.Lectures.New.ReadModels;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.Services;
using core.Models.Services.Meetings.Lectures.New.ReadModels;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace services.Modules.services.Meetings.Lectures.New.Queries.GetById;

internal sealed class GetLectureByIdHandler(
    ILectureRepository LectureRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IGenericRepository<ExternalSpeaker> externalSpeaker,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper
) : IRequestHandler<GetLectureByIdQuery, LectureReadModel>
{
    public async Task<LectureReadModel> Handle(GetLectureByIdQuery request, CancellationToken cancellationToken)
    {
        var Lecture = await LectureRepository.GetByIdForReviewByIdAsync(request.Id, cancellationToken);
        var invoice = await invoiceRepository.FindByConditionAsync(
            x => x.FKRequestId == Lecture.RequestNumber,
            cancellationToken
        );

        var LectureModel = mapper.Map<LectureReadModel>(Lecture);
        LectureModel.MeetingHostPlaceModel = mapper.Map<MeetingHostPlaceReadModel>(Lecture);

        if (Lecture.Halls.Any())
        {
            LectureModel.MeetingHostPlaceModel.RequestHalls = mapper.Map<List<HallModel>>(
                Lecture.Halls.Select(x => x.Hall)
            );
        }
        var applicationInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == Lecture.RequestNumber,
            cancellationToken
        );


        var ExternalSpeaker = await externalSpeaker.FindByConditionAsync(
          x => x.RequestNumber == Lecture.RequestNumber,
          cancellationToken
        );



        var relatedRequests = await applicationInboxRequestRepository
            .GetAll()
            .Where(x => x.ParentRequestNumber == Lecture.RequestNumber)
            .ToListAsync();

        var serviceAttachments = await serviceAttachmentRepository
            .GetAll()
            .Where(x => x.RequestNumber == Lecture.RequestNumber)
            .ToListAsync(cancellationToken);

        LectureModel.ServiceAttachment = mapper.Map<List<ServiceAttachmentModel>>(serviceAttachments);

        LectureModel.ExternalSpeakerModel = mapper.Map<ExternalSpeakerModel>(externalSpeaker);

        LectureModel.ApplicationInboxRequest = mapper.Map<ApplicantInboxRequestModel>(applicationInbox);
        LectureModel.RelatedRequestsModel = mapper.Map<List<RelatedRequestsModel>>(relatedRequests);
        LectureModel.MeetingRequestDataModel = mapper.Map<MeetingRequestDataReadModel>(Lecture);
        LectureModel.MeetingRequestOwnerDataModel = mapper.Map<MeetingRequestOwnerDataReadModel>(Lecture);
        LectureModel.MeetingRequestApprovalModel = mapper.Map<MeetingRequestApprovalReadModel>(Lecture);
        LectureModel.MeetingRequestCategoryAndAddressModel = mapper.Map<MeetingRequestCategoryAndAddressReadModel>(
            Lecture
        );
        LectureModel.Invoice = mapper.Map<InvoiceModel>(invoice);
        return LectureModel;
    }
}
