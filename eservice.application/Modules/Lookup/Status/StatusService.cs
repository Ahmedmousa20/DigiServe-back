using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Admin.Lookup;
using Services.Generic;

public class StatusService
    : GenericService<Status, StatusModel, IGenericRepository<Status>, StatusFilterParams>,
        IStatusService
{
    private readonly IGenericRepository<Status> _repository;
    private readonly IMapper _mapper;

    public StatusService(IGenericRepository<Status> repository, IMapper mapper)
        : base(repository, mapper)
    {
        _repository = repository;
    }
}
