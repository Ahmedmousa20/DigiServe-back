using AutoMapper;
using core.Entities.Services;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services;
using core.Models.Services.Exhibition.Informatives.New.ReadModels;
using infra.Repository.Modules.Services.Exhbition.Informatives.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Informatives.New.Queries.GetById;

public class GetInformativeByRequestNumberHandler(
    IUserContext userContext,
    IInformativeRepository informativeRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetInformativeByRequestNumberQuery, InformativeReadModel>
{
    public async Task<InformativeReadModel> Handle(
        GetInformativeByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var informative = await informativeRepository.getByRequestNumberWithIncludes(
            request.RequestNumber,
            cancellationToken
        );

        if (informative is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == informative.RequestNumber
        );

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new InformativeReadModel
        {
            InformativeMainData = mapper.Map<InformativeMainDataModel>(informative),
            InformativeAttendance = mapper.Map<InformativeAttendanceModel>(informative),
            InformativeDate = mapper.Map<InformativeDateModel>(informative),
            InformativeEventManager = mapper.Map<InformativeEventManagerModel>(informative),
            InformativePlace = mapper.Map<InformativePlaceModel>(informative),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(informative),
            InformativeDetails = mapper.Map<InformativeDetailsModel>(informative),
        };

        model.RequestNumber = informative.RequestNumber;
        model.Id = informative.Id;
        model.CreationDate = informative.CreationDate;
        model.CreationUserId = informative.CreationUserId;
        model.LastUpdateUserId = informative.LastUpdateUserId;
        model.LastUpdateDate = informative.LastUpdateDate;
        model.InformativeDetails.CityNameAr = informative?.CityObject?.SubLookupAr;
        model.InformativeDetails.CityNameEn = informative?.CityObject?.SubLookupEn;
        model.InformativeDetails.LocationNameAr = informative.Location?.NameAr;
        model.InformativeDetails.LocationNameEn = informative.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
