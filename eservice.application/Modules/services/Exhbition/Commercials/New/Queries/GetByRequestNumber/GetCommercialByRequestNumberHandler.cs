using AutoMapper;
using core.Entities.Services;
using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.ReadModels;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using infra.Repository.Modules.Services.Exhbition.Commercials.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Exhbition.Commercials.New.Queries.GetByRequestNumber;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Commercials.New.Queries.GetById;

public class GetCommercialByRequestNumberHandler(
    IUserContext userContext,
    ICommercialRepository CommercialRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetCommercialByRequestNumberQuery, CommercialReadModel>
{
    public async Task<CommercialReadModel> Handle(
        GetCommercialByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var Commercial = await CommercialRepository.getByRequestNumberWithIncludes(
            request.RequestNumber,
            cancellationToken
        );

        if (Commercial is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == Commercial.RequestNumber
        );

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new CommercialReadModel
        {
            CommercialClassificationAndTitle = mapper.Map<CommercialClassificationAndTitleModel>(Commercial),
            CommercialAttendance = mapper.Map<CommercialAttendanceModel>(Commercial),
            CommercialDate = mapper.Map<CommercialDateModel>(Commercial),
            CommercialOwnerAndStaff = mapper.Map<CommercialOwnerAndStaffModel>(Commercial),
            CommercialPlace = mapper.Map<CommercialPlaceModel>(Commercial),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(Commercial),
            CommercialParticipantsData = mapper.Map<CommercialParticipantsDataModel>(Commercial),
            CommercialDetails = mapper.Map<CommercialDetailsModel>(Commercial),
        };

        model.RequestNumber = Commercial.RequestNumber;
        model.Id = Commercial.Id;
        model.CreationDate = Commercial.CreationDate;
        model.CreationUserId = Commercial.CreationUserId;
        model.LastUpdateUserId = Commercial.LastUpdateUserId;
        model.LastUpdateDate = Commercial.LastUpdateDate;
        model.CommercialDetails.CityNameAr = Commercial.CityObject.SubLookupAr;
        model.CommercialDetails.CityNameEn = Commercial.CityObject.SubLookupEn;
        model.CommercialDetails.LocationNameAr = Commercial.Location?.NameAr;
        model.CommercialDetails.LocationNameEn = Commercial.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
