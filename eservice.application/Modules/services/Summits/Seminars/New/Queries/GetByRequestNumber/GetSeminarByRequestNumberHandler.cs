using AutoMapper;
using core.Entities.Services;
using core.Models.Services;
using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Seminars;
using core.Models.Services.Summit.Seminars.New.Steps;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.Seminars.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Seminars.New.Queries.GetByRequestNumber;

public class GetSeminarByRequestNumberHandler(
    IUserContext userContext,
    ISeminarRepository SeminarRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetSeminarByRequestNumberQuery, CreateSeminarModel>
{
    public async Task<CreateSeminarModel> Handle(
        GetSeminarByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var Seminar = await SeminarRepository.getByRequestNumberWithIncludes(request.RequestNumber, cancellationToken);

        if (Seminar is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == Seminar.RequestNumber
        );

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new CreateSeminarModel
        {
            SummitClassificationAndTitle = mapper.Map<SummitClassificationAndTitleModel>(Seminar),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(Seminar),
            SummitDate = mapper.Map<SummitDateModel>(Seminar),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(Seminar),
            SummitPlace = mapper.Map<SummitPlaceModel>(Seminar),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(Seminar),
            SeminarParticipantsData = mapper.Map<SeminarParticipantsDataModel>(Seminar),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(Seminar),
            SummitDetails = mapper.Map<SummitDetailsModel>(Seminar),
        };

        model.RequestNumber = Seminar.RequestNumber;
        model.Id = Seminar.Id;
        model.CreationDate = Seminar.CreationDate;
        model.CreationUserId = Seminar.CreationUserId;
        model.LastUpdateUserId = Seminar.LastUpdateUserId;
        model.LastUpdateDate = Seminar.LastUpdateDate;
        model.SummitDetails.CityNameAr = Seminar.CityObject.SubLookupAr;
        model.SummitDetails.CityNameEn = Seminar.CityObject.SubLookupEn;
        model.SummitDetails.LocationNameAr = Seminar.Location?.NameAr;
        model.SummitDetails.LocationNameEn = Seminar.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
