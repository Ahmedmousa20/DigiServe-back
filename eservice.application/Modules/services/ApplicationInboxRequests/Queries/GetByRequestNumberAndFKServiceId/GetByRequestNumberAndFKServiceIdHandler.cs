using core.Entities.Services.Exhibition.Commercials.New;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Entities.Services.Meetings;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Entities.Services.Meetings.Internships.New;
using core.Entities.Services.Meetings.Lecture.New;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Entities.Services.Summit.Conferences.New;
using core.Entities.Services.Summit.Forums.New;
using core.Entities.Services.Summit.Seminars.New;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CoreEnums = core.Enum.Enum; // alias للكلاس اللي فيه ServiceType

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumberAndFKServiceId;

public sealed class GetByRequestNumberAndFKServiceIdHandler
    : IRequestHandler<GetByRequestNumberAndFKServiceIdQuery, object?>
{
    private readonly IGenericRepository<Workshop> _workshopRepo;
    private readonly IGenericRepository<Informative> _informativeRepo;
    private readonly IGenericRepository<MeetingRequest> _meetingRepo;
    private readonly IGenericRepository<Internship> _internshipRepo;
    private readonly IGenericRepository<Lecture> _lectureRepo;
    private readonly IGenericRepository<Commercial> _commercialRepo;
    private readonly IGenericRepository<Gathering> _genericRepository;
    private readonly IGenericRepository<Consumptive> _consumptiveRepo;
    private readonly IGenericRepository<AccompanyingCommercial> _accompanyingCommercialRepo;
    private readonly IGenericRepository<AccompanyingConsumptive> _accompanyingConsumptiveRepo;
    private readonly IGenericRepository<Seminar> _seminarRepo;
    private readonly IGenericRepository<Conference> _conferenceRepo;
    private readonly IGenericRepository<Forum> _forumRepo;

    public GetByRequestNumberAndFKServiceIdHandler(
        IGenericRepository<Workshop> workshopRepo,
        IGenericRepository<Informative> informativeRepo,
        IGenericRepository<MeetingRequest> meetingRepo,
        IGenericRepository<Internship> internshipRepo,
        IGenericRepository<Lecture> lectureRepo,
        IGenericRepository<Commercial> commercialRepo,
        IGenericRepository<Gathering> genericRepository,
        IGenericRepository<Consumptive> consumptiveRepo,
        IGenericRepository<AccompanyingCommercial> accompanyingCommercialRepo,
        IGenericRepository<AccompanyingConsumptive> accompanyingConsumptiveRepo,
        IGenericRepository<Seminar> seminarRepo,
        IGenericRepository<Conference> conferenceRepo,
        IGenericRepository<Forum> forumRepo
    )
    {
        _workshopRepo = workshopRepo;
        _informativeRepo = informativeRepo;
        _meetingRepo = meetingRepo;
        _internshipRepo = internshipRepo;
        _lectureRepo = lectureRepo;
        _commercialRepo = commercialRepo;
        _genericRepository = genericRepository;
        _consumptiveRepo = consumptiveRepo;
        _accompanyingCommercialRepo = accompanyingCommercialRepo;
        _accompanyingConsumptiveRepo = accompanyingConsumptiveRepo;
        _seminarRepo = seminarRepo;
        _conferenceRepo = conferenceRepo;
        _forumRepo = forumRepo;
    }

    public async Task<object?> Handle(
        GetByRequestNumberAndFKServiceIdQuery request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.RequestNumber))
            throw new ArgumentException("RequestNumber is required.", nameof(request.RequestNumber));

        // نستخدم System.Enum صراحة عشان ما يحصلش تضارب أسماء
        if (!System.Enum.IsDefined(typeof(CoreEnums.ServiceType), request.FkServiceId))
            throw new NotSupportedException($"Service ID '{request.FkServiceId}' is not recognized.");

        var serviceType = (CoreEnums.ServiceType)request.FkServiceId;

        switch (serviceType)
        {
            case CoreEnums.ServiceType.Workshop:
                return await _workshopRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );

            case CoreEnums.ServiceType.Informative:
                return await _informativeRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );

            case CoreEnums.ServiceType.Gathering:
                return await _genericRepository.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.Internship:
                return await _internshipRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.Lecture:
                return await _lectureRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );

            case CoreEnums.ServiceType.Commercial:
                return await _commercialRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );

            case CoreEnums.ServiceType.Consumptive:
                return await _consumptiveRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.Conference:
                return await _conferenceRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.AccompanyingCommercial:
                return await _accompanyingCommercialRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.AccompanyingConsumptive:
                return await _accompanyingConsumptiveRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.Seminar:
                return await _seminarRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.Forum:
                return await _forumRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            case CoreEnums.ServiceType.VisaAttestationRequest:
                return await _forumRepo.FindByConditionAsync(
                    x => x.RequestNumber == request.RequestNumber,
                    q => q.Include(x => x.Location),
                    cancellationToken
                );
            default:
                throw new NotSupportedException(
                    $"Service type '{serviceType}' is not supported in GetByRequestNumberAndFKServiceIdHandler."
                );
        }
    }
}
