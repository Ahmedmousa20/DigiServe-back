using AutoMapper;
using core.Entities.Services;
using core.Models.Services;
using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Summit.AccompanyingConsumptive.New.Steps;
using core.Models.Services.Summit.AccompanyingConsumptives;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetByRequestNumber;

public class GetAccompanyingConsumptiveByRequestNumberHandler(
    IUserContext userContext,
    IAccompanyingConsumptiveRepository AccompanyingConsumptiveRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetAccompanyingConsumptiveByRequestNumberQuery, CreateAccompanyingConsumptiveModel>
{
    public async Task<CreateAccompanyingConsumptiveModel> Handle(
        GetAccompanyingConsumptiveByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingConsumptive = await AccompanyingConsumptiveRepository.getByRequestNumberWithIncludes(
            request.RequestNumber,
            cancellationToken
        );

        if (AccompanyingConsumptive is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == AccompanyingConsumptive.RequestNumber
        );

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new CreateAccompanyingConsumptiveModel
        {
            SummitClassificationAndTitle = mapper.Map<SummitClassificationAndTitleModel>(AccompanyingConsumptive),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(AccompanyingConsumptive),
            SummitDate = mapper.Map<SummitDateModel>(AccompanyingConsumptive),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(AccompanyingConsumptive),
            SummitPlace = mapper.Map<SummitPlaceModel>(AccompanyingConsumptive),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(AccompanyingConsumptive),
            AccompanyingConsumptiveParticipantsData = mapper.Map<AccompanyingConsumptiveParticipantsDataModel>(
                AccompanyingConsumptive
            ),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(AccompanyingConsumptive),
            SummitDetails = mapper.Map<SummitDetailsModel>(AccompanyingConsumptive),
        };

        model.RequestNumber = AccompanyingConsumptive.RequestNumber;
        model.Id = AccompanyingConsumptive.Id;
        model.CreationDate = AccompanyingConsumptive.CreationDate;
        model.CreationUserId = AccompanyingConsumptive.CreationUserId;
        model.LastUpdateUserId = AccompanyingConsumptive.LastUpdateUserId;
        model.LastUpdateDate = AccompanyingConsumptive.LastUpdateDate;
        model.SummitDetails.CityNameAr = AccompanyingConsumptive.CityObject.SubLookupAr;
        model.SummitDetails.CityNameEn = AccompanyingConsumptive.CityObject.SubLookupEn;
        model.SummitDetails.LocationNameAr = AccompanyingConsumptive.Location?.NameAr;
        model.SummitDetails.LocationNameEn = AccompanyingConsumptive.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
