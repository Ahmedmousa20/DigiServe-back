using integration.Service;
using Microsoft.Extensions.DependencyInjection;

namespace eservice_integration;

public static class FlowableDependencies
{
    public static IServiceCollection RegisterFlowable(this IServiceCollection services)
    {
        //services.AddScoped<IApplicantWorkflowService, ApplicantWorkflowService>();
        services.AddScoped<IWorkflowService, WorkflowService>();
        return services;
    }
}
