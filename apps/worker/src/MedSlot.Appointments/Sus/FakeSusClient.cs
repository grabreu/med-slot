using MedSlot.Appointments.Contracts;

namespace MedSlot.Appointments.Sus;

public sealed class FakeSusClient : ISusClient
{
    public Task<SusSession> SignInAsync(SusCredentials credentials, CancellationToken cancellationToken)
    {
        return Task.FromResult(new SusSession("fake-token", "fake-user"));
    }

    public Task<bool> HasOpeningAsync(SusSession session, AppointmentType appointmentType, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }
}
