using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestFeesPaid;

public sealed record ApplicationInboxRequestFeesPaidEvent(string RequestNumber, double Fees) : INotification;
