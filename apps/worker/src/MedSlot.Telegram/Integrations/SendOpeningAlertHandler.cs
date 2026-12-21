using Mediator;
using MedSlot.Appointments.Contracts;
using MedSlot.Appointments.Contracts.Events;
using Microsoft.Extensions.Logging;

namespace MedSlot.Telegram.Integrations;

public sealed partial class SendOpeningAlertHandler(ILogger<SendOpeningAlertHandler> logger)
    : INotificationHandler<AppointmentsCheckedEvent>
{
    public ValueTask Handle(AppointmentsCheckedEvent notification, CancellationToken cancellationToken)
    {
        LogAppointmentsChecked(notification.AccountId, notification.AppointmentType, notification.HasOpening);

        return ValueTask.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Checked {AppointmentType} for {AccountId}, has opening: {HasOpening}")]
    private partial void LogAppointmentsChecked(string accountId, AppointmentType appointmentType, bool hasOpening);
}
