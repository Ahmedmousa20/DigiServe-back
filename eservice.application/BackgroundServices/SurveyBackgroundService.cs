using AutoMapper;
using core.Entities.Setting.SurveyTable;
using infra.Repository.Modules.Setting.SurveyDetails;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Service.Admin.Master;
using Services.Email;
using services.Modules.Setting.SurveyDetails.Queries.GetActiveSurveysToSend;
using services.Templates;

namespace services.BackgroundServices;

public class SurveyBackgroundService(IServiceProvider serviceProvider, IConfiguration configuration) : BackgroundService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider; // Inject IServiceProvider
    private readonly IConfiguration _configuration = configuration;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope()) // Create a scope here
            {
                var _subscribeService = scope.ServiceProvider.GetRequiredService<ISubscribeService>();
                var _emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                var _mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var _surveyRepository = scope.ServiceProvider.GetRequiredService<ISurveyRepository>();
                var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
                var surveys = await _mediator.Send(new GetActiveSurveysToSendQuery(), stoppingToken);

                foreach (var survey in surveys)
                {
                    var subscribers = await _subscribeService.GetActiveSubscribers();
                    foreach (var subscriber in subscribers)
                    {
                        var url = _configuration["EnvironmentUrls:PortalBaseUrl"] + "/questionnaire" + "/" + survey.Id;
                        await _emailService.Send(
                            subscriber.Email,
                            "Survey",
                            EmailTemplates.BuildSurveyEmailTemplate(survey, url)
                        );
                    }

                    survey.IsSendToAll = true;
                    _surveyRepository.Update(mapper.Map<Survey>(survey));
                }
                await _unitOfWork.SaveChangesAsync(stoppingToken);
            }
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // Delay before next execution
        }
    }
}
