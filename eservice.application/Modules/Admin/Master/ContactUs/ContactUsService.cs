using AutoMapper;
using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Master;

public class ContactUsService(IGenericRepository<ContactUs> repository, IMapper mapper)
    : GenericService<
        ContactUs,
        ContactUsModel,
        IGenericRepository<ContactUs>,
        ContactUsFilterParams
    >(repository, mapper),
        IContactUsService { }
