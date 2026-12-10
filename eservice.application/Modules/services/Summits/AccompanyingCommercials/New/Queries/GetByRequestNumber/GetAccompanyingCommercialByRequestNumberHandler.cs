using AutoMapper;
using core.Entities.Services;
using core.Models.Services;
using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Summit.AccompanyingCommercial.New;
using core.Models.Services.Summit.AccompanyingCommercial.New.Steps;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetByRequestNumber;

public class GetAccompanyingCommercialByRequestNumberHandler(
    IUserContext userContext,
    IAccompanyingCommercialRepository AccompanyingCommercialRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetAccompanyingCommercialByRequestNumberQuery, CreateAccompanyingCommercialModel>
{
    public async Task<CreateAccompanyingCommercialModel> Handle(
        GetAccompanyingCommercialByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingCommercial = await AccompanyingCommercialRepository.getByRequestNumberWithIncludes(
            request.RequestNumber,
            cancellationToken
        );

        if (AccompanyingCommercial is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == AccompanyingCommercial.RequestNumber
        );

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new CreateAccompanyingCommercialModel
        {
            SummitClassificationAndTitle = mapper.Map<SummitClassificationAndTitleModel>(AccompanyingCommercial),
            SummitAttendance = mapper.Map<SummitAttendanceModel>(AccompanyingCommercial),
            SummitDate = mapper.Map<SummitDateModel>(AccompanyingCommercial),
            SummitOwnerAndStaff = mapper.Map<SummitOwnerAndStaffModel>(AccompanyingCommercial),
            SummitPlace = mapper.Map<SummitPlaceModel>(AccompanyingCommercial),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(AccompanyingCommercial),
            AccompanyingCommercialParticipantsData = mapper.Map<AccompanyingCommercialParticipantsDataModel>(
                AccompanyingCommercial
            ),
            SummitSpeakersParticipants = mapper.Map<SummitSpeakersParticipantsModel>(AccompanyingCommercial),
            SummitDetails = mapper.Map<SummitDetailsModel>(AccompanyingCommercial),
        };

        model.RequestNumber = AccompanyingCommercial.RequestNumber;
        model.Id = AccompanyingCommercial.Id;
        model.CreationDate = AccompanyingCommercial.CreationDate;
        model.CreationUserId = AccompanyingCommercial.CreationUserId;
        model.LastUpdateUserId = AccompanyingCommercial.LastUpdateUserId;
        model.LastUpdateDate = AccompanyingCommercial.LastUpdateDate;
        model.SummitDetails.CityNameAr = AccompanyingCommercial.CityObject.SubLookupAr;
        model.SummitDetails.CityNameEn = AccompanyingCommercial.CityObject.SubLookupEn;
        model.SummitDetails.LocationNameAr = AccompanyingCommercial.Location?.NameAr;
        model.SummitDetails.LocationNameEn = AccompanyingCommercial.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
