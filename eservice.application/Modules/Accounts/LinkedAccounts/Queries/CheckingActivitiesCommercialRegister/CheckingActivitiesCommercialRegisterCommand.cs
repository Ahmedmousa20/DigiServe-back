using Core.Models.Login;
using MediatR;

public sealed record CheckingActivitiesCommercialRegisterCommand(
    string UnionNumber,
    int entityTypeId
) : IRequest<UserProfileModel>;
