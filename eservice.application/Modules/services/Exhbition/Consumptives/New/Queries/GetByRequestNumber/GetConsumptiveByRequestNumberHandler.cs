using AutoMapper;
using core.Entities.Services;
using core.Models.Services;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using infra.Repository.Modules.Services.Exhbition.Consumptives.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using services.Modules.services.Exhbition.Consumptives.New.Queries.GetByRequestNumber;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Consumptives.New.Queries.GetById;

public class GetConsumptiveByRequestNumberHandler(
    IUserContext userContext,
    IConsumptiveRepository ConsumptiveRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IMapper mapper,
    IMediator mediator
) : IRequestHandler<GetConsumptiveByRequestNumberQuery, CreateConsumptiveModel>
{
    public async Task<CreateConsumptiveModel> Handle(
        GetConsumptiveByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var Consumptive = await ConsumptiveRepository.getByRequestNumberWithIncludes(
            request.RequestNumber,
            cancellationToken
        );

        if (Consumptive is null)
            return null;

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == Consumptive.RequestNumber
        );

        var urls = files.Select(x => x.AttachmentUrl).ToList();

        var model = new CreateConsumptiveModel
        {
            ConsumptiveClassificationAndTitle = mapper.Map<ConsumptiveClassificationAndTitleModel>(Consumptive),
            ConsumptiveAttendance = mapper.Map<ConsumptiveAttendanceModel>(Consumptive),
            ConsumptiveDate = mapper.Map<ConsumptiveDateModel>(Consumptive),
            ConsumptiveOwnerAndStaff = mapper.Map<ConsumptiveOwnerAndStaffModel>(Consumptive),
            ConsumptivePlace = mapper.Map<ConsumptivePlaceModel>(Consumptive),
            ServiceAttachmentModel = new ServiceAttachmentModel(urls),
            TermsAndConditionsAgreement = mapper.Map<TermsAndConditionsAgreementModel>(Consumptive),
            ConsumptiveParticipantsData = mapper.Map<ConsumptiveParticipantsDataModel>(Consumptive),
            ConsumptiveDetails = mapper.Map<ConsumptiveDetailsModel>(Consumptive),
        };

        model.RequestNumber = Consumptive.RequestNumber;
        model.Id = Consumptive.Id;
        model.CreationDate = Consumptive.CreationDate;
        model.CreationUserId = Consumptive.CreationUserId;
        model.LastUpdateUserId = Consumptive.LastUpdateUserId;
        model.LastUpdateDate = Consumptive.LastUpdateDate;
        model.ConsumptiveDetails.CityNameAr = Consumptive.CityObject.SubLookupAr;
        model.ConsumptiveDetails.CityNameEn = Consumptive.CityObject.SubLookupEn;
        model.ConsumptiveDetails.LocationNameAr = Consumptive.Location?.NameAr;
        model.ConsumptiveDetails.LocationNameEn = Consumptive.Location?.NameEn;

        await mediator.LoadServicesCalenderAsync(
            model.TermsAndConditionsAgreement,
            model.RequestNumber,
            cancellationToken
        );

        return model;
    }
}
