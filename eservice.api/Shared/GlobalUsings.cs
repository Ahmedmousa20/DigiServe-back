//NewsController ,MainServiceController
//MAIL
global using System.ComponentModel.DataAnnotations;
global using api.Constants;
//non-objection
global using api.Controllers.GenericBase;
global using AutoMapper;
global using core.Entities.Lookup;
global using core.Entities.Master;
global using core.Entities.Setting;
//SurveyQuestion
global using core.Entities.Setting.SurveyDetails;
//SurveyQuestion
//Survey
global using core.Entities.Setting.SurveyTable;
global using core.FilterParamsModels.Lookup;
global using core.FilterParamsModels.Master;
//Profile
global using core.FilterParamsModels.Setting;
//Profile
global using core.FilterParamsModels.Setting.SurveyDetails;
global using core.Models.Admin.Lookup;
global using core.Models.Setting;
global using core.Models.Setting.SurveyDetails;
//Status
global using Core.Entities.Admin.Lookup;
global using Core.Entities.Admin.Setting;
global using Core.Entities.Auth;
global using Core.Entities.Setting;
//Survey
global using Core.FilterParamsModels;
global using Core.FilterParamsModels.Master;
global using Core.Models.Admin.Lookup;
global using Core.Models.Admin.Master;
global using Core.Models.Auth;
//Profile
global using Core.Models.Login;
global using Core.Models.Setting;
global using Core.SharedModels.Response;
global using eservice_api.Controllers.Shared;
global using MediatR;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc;
global using Service.Admin.Master;
global using services.Generic.CQRS.Queries.GetActive;
global using services.Modules.Admin.Login;
global using services.Modules.Lookup.LookUp.Query;
global using services.Modules.Lookup.Queries.GetAllBYRoleId;
//EnumValue
global using services.Modules.Setting.EnumValue;
global using services.Modules.Setting.Queries.GetMailTemplate;
global using Services.Admin.Lookup;
global using Services.Constants;
global using WebApi.Controllers.GenericBase;
global using static eservice.application.Enum.StatusCode;
