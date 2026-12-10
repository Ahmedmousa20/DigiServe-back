using api.Extensions.ApplicationBuilder;
using api.Extensions.ServiceCollection;
using Application;
using integration.Configuration;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Do not advertise the server in the "Server" response header (Kestrel/Docker hosting;
// under IIS the header is removed by requestFiltering removeServerHeader in web.config).
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// Bind Flowable settings
builder.Services.Configure<FlowableConfiguration>(builder.Configuration.GetSection(nameof(FlowableConfiguration)));

// Register FlowableClient as HttpClient

builder.Services.AddControllersAndJson();
builder.Services.AddRateLimiting();
builder.Services.RegisterApplication(builder.Configuration);
builder.Services.AddCachingAndMiddlewares();
builder.Services.AddPersistenceAndIdentity(builder.Configuration);

builder.Services.AddJwtAndNegotiateAuth(builder.Configuration, builder.Environment);
builder.Services.AddAutoMapperProfiles();
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddHttpClients();

if (builder.Environment.IsDevelopment() || builder.Environment.IsStaging() || builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddSwaggerDocs();
}
builder.Services.AddMediatRValidation();
builder.Services.AddIntegrations(builder.Configuration);
builder.Services.AddOTPs(builder.Configuration);
builder.Services.AddFlowable(builder.Configuration);
builder.Services.AddLicenseTemplatesExtensions();

builder.Services.AddAccountTemplatesExtensions();
builder.Services.AddSignalRConfiguration();

builder.Services.AddMemoryCache();
WebApplication app = builder.Build();
app.UseAppPipeline();
app.Run();
