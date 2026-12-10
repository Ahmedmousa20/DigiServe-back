using System.Reflection;
using AutoMapper;
using Core.Exceptions;
using core.Entities.Accounts;
using core.Entities.Accounts.Speakers;
using core.Entities.Services.Meetings.Lecture.New;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using core.Models.Services.Meetings.Lectures.New.ReadModels;
using core.Models.Services;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using infra.Repository.Modules.Accounts.ExternalSpeakers;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using Services.Error;
using services.Modules.services.Meetings.Lectures.New.Commands.Create;
using services.Modules.services.Meetings.Lectures.New.Commands.Update;
using services.Modules.services.Shared.Guards.Creation;

namespace eservice.tests;

public class LectureSpeakerRegressionTests
{
    [Fact]
    public async Task Switching_to_external_speaker_creates_the_missing_record()
    {
        var lecture = new Lecture { RequestNumber = "LECT-original", SpeakerId = 42 };
        ExternalSpeaker? savedSpeaker = null;
        var handler = CreateHandler("Commands.Update.UpdateLectureHandler", type =>
        {
            if (type == typeof(ILectureRepository))
                return Stub<ILectureRepository>((method, _) => method.Name == "Update" ? null : Task.FromResult(lecture));
            if (type == typeof(IMapper))
                return Stub<IMapper>((_, args) => args!.Length == 1 ? new ExternalSpeaker() : args[1]);
            if (type == typeof(IGenericRepository<core.Entities.Services.ServiceAttachment>))
                return Stub<IGenericRepository<core.Entities.Services.ServiceAttachment>>((_, _) =>
                    Task.FromResult(Enumerable.Empty<core.Entities.Services.ServiceAttachment>()));
            if (type == typeof(IGenericRepository<ExternalSpeaker>))
                return Stub<IGenericRepository<ExternalSpeaker>>((method, args) =>
                {
                    if (method.Name == "FindByConditionAsync")
                        return Task.FromResult<ExternalSpeaker>(null!);
                    Assert.Equal("AddAsync", method.Name);
                    savedSpeaker = (ExternalSpeaker)args![0]!;
                    return Task.FromResult(savedSpeaker);
                });
            return null;
        });
        var model = new CreateLectureModel { RequestNumber = lecture.RequestNumber };
        model.MeetingHostExternalSpeakerModel!.IsExternalSpeaker = true;
        model.MeetingHostExternalSpeakerModel.countryCodeNumber = "+966";

        await Invoke<Lecture>(handler, "UpdateLectureEntityAsync", new UpdateLectureCommand(model),
            CancellationToken.None);

        Assert.Null(lecture.SpeakerId);
        Assert.NotNull(savedSpeaker);
        Assert.Equal(lecture.RequestNumber, savedSpeaker.RequestNumber);
        Assert.Equal("+966", savedSpeaker.CountryCodeNumber);
    }

    [Fact]
    public async Task Unknown_parent_returns_a_not_found_error_before_creating_a_modification()
    {
        var handler = CreateHandler("Commands.Create.CreateLectureModificationHandler", type =>
        {
            if (type == typeof(IUserContext))
                return Stub<IUserContext>((_, _) => (true, 10));
            if (type == typeof(IApplicationInboxRequestCreationPolicyGuard))
                return Stub<IApplicationInboxRequestCreationPolicyGuard>((_, _) => Task.FromResult(false));
            if (type == typeof(ILinkedAccountRepository))
                return Stub<ILinkedAccountRepository>((_, _) => Task.FromResult(new LinkedAccount()));
            if (type == typeof(ILectureRepository))
                return Stub<ILectureRepository>((_, _) => Task.FromResult<Lecture>(null!));
            return null;
        });

        var error = await Assert.ThrowsAsync<NotFoundException>(() => Invoke<ApplicationRequestResponseModel>(
            handler, "Handle", new CreateLectureModificationCommand(new CreateLectureModificationModel()),
            CancellationToken.None));
        Assert.Equal(ErrorMessages.NotFound, error.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(42)]
    public async Task Missing_speaker_does_not_block_loading_the_original_request(int? speakerId)
    {
        var handler = CreateHandler("Queries.GetToComplete.GetLectureToCompleteDataHandler", type =>
        {
            if (type == typeof(IExternalSpeakerRepository))
                return Stub<IExternalSpeakerRepository>((_, _) => Task.FromResult<ExternalSpeaker>(null!));
            if (type == typeof(IGenericRepository<Speaker>))
                return Stub<IGenericRepository<Speaker>>((_, _) => Task.FromResult<Speaker>(null!));
            return null;
        });
        var lecture = new Lecture { Id = 19, RequestNumber = "LECT-original", SpeakerId = speakerId };

        var result = await Invoke<ExternalSpeakerModel>(handler, "GetSpeakerAsync", lecture, CancellationToken.None);

        Assert.Equal(lecture.Id, result.LectureId);
        Assert.Equal(lecture.RequestNumber, result.RequestNumber);
        Assert.Equal(!speakerId.HasValue, result.IsExternalSpeaker);
        Assert.Null(result.Id);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Speaker_and_attachments_use_the_final_request_number_when_submitting(bool existingInbox)
    {
        var speakers = new List<ExternalSpeaker>();
        var attachments = new List<core.Entities.Services.ServiceAttachment>();
        var handler = CreateHandler("Commands.Create.CreateLectureHandler", type =>
        {
            if (type == typeof(IApplicationInboxRequestRepository))
                return Stub<IApplicationInboxRequestRepository>((_, _) => Task.FromResult(existingInbox));
            if (type == typeof(IMapper))
                return Stub<IMapper>((_, args) => args![1]);
            if (type == typeof(ILectureRepository))
                return Stub<ILectureRepository>((_, args) => Task.FromResult((Lecture)args![0]!));
            if (type == typeof(IGenericRepository<ExternalSpeaker>))
                return Stub<IGenericRepository<ExternalSpeaker>>((_, args) =>
                {
                    var speaker = (ExternalSpeaker)args![0]!;
                    speakers.Add(speaker);
                    return Task.FromResult(speaker);
                });
            if (type == typeof(IGenericRepository<core.Entities.Services.ServiceAttachment>))
                return Stub<IGenericRepository<core.Entities.Services.ServiceAttachment>>((_, args) =>
                {
                    attachments.AddRange((IEnumerable<core.Entities.Services.ServiceAttachment>)args![0]!);
                    return Task.FromResult((ICollection<core.Entities.Services.ServiceAttachment>)attachments);
                });
            return null;
        });
        var model = new CreateLectureModel { RequestNumber = "LECT-draft" };
        model.MeetingHostExternalSpeakerModel!.IsExternalSpeaker = true;
        model.ServiceAttachmentModel!.Urls.Add("attachment.pdf");

        var lecture = await Invoke<Lecture>(handler, "CreateLectureEntityAsync",
            new CreateLectureCommand(model), new LinkedAccount { Id = 10 }, CancellationToken.None);

        if (existingInbox)
            Assert.Equal(model.RequestNumber, lecture.RequestNumber);
        else
            Assert.NotEqual(model.RequestNumber, lecture.RequestNumber);
        Assert.Equal(lecture.RequestNumber, Assert.Single(speakers).RequestNumber);
        Assert.Equal(lecture.RequestNumber, Assert.Single(attachments).RequestNumber);
    }

    // Handlers are internal; construct them without exposing production internals for tests.
    private static object CreateHandler(string suffix, Func<Type, object?> dependency)
    {
        var type = typeof(CreateLectureCommand).Assembly.GetType(
            "services.Modules.services.Meetings.Lectures.New." + suffix, throwOnError: true)!;
        var constructor = type.GetConstructors().Single();
        return constructor.Invoke(constructor.GetParameters().Select(p => dependency(p.ParameterType)).ToArray());
    }

    private static async Task<T> Invoke<T>(object handler, string method, params object[] args) =>
        await (Task<T>)handler.GetType().GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(handler, args)!;

    private static T Stub<T>(Func<MethodInfo, object?[]?, object?> invoke) where T : class
    {
        var proxy = DispatchProxy.Create<T, RepositoryProxy>();
        ((RepositoryProxy)(object)proxy).Implementation = invoke;
        return proxy;
    }

    public class RepositoryProxy : DispatchProxy
    {
        public Func<MethodInfo, object?[]?, object?> Implementation { get; set; } = null!;
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            Implementation(targetMethod!, args);
    }
}
