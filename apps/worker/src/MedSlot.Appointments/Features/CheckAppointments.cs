using Mediator;
using MedSlot.Appointments.Contracts;
using MedSlot.Appointments.Contracts.Events;
using MedSlot.Appointments.Sus;
using Microsoft.Extensions.Logging;

namespace MedSlot.Appointments.Features;

public sealed record CheckAppointmentsCommand : ICommand;

public sealed partial class CheckAppointmentsHandler(
    ISusClient susClient,
    IPublisher publisher,
    ILogger<CheckAppointmentsHandler> logger) : ICommandHandler<CheckAppointmentsCommand>
{
    private static readonly Account[] s_accounts =
    [
        new("account-1", new SusCredentials("00000000000", new DateOnly(2000, 1, 1)), [AppointmentType.Medical, AppointmentType.Dental]),
        new("account-2", new SusCredentials("00000000000", new DateOnly(2000, 1, 1)), [AppointmentType.Nursing])
    ];

    public async ValueTask<Unit> Handle(CheckAppointmentsCommand command, CancellationToken cancellationToken)
    {
        var failed = 0;

        foreach (var account in s_accounts)
        {
            try
            {
                var session = await susClient.SignInAsync(account.Credentials, cancellationToken);

                foreach (var appointmentType in account.AppointmentTypes)
                {
                    var hasOpening = await susClient.HasOpeningAsync(session, appointmentType, cancellationToken);
                    await publisher.Publish(new AppointmentsCheckedEvent(account.Id, appointmentType, hasOpening), cancellationToken);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogCheckFailed(exception, account.Id);
                failed++;
            }
        }

        return failed > 0 ? throw new InvalidOperationException($"{failed} account(s) failed.") : Unit.Value;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to check {AccountId}")]
    private partial void LogCheckFailed(Exception exception, string accountId);

    private sealed record Account(string Id, SusCredentials Credentials, AppointmentType[] AppointmentTypes);
}
