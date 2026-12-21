using MedSlot.Appointments.Contracts;

namespace MedSlot.Appointments.Sus;

public interface ISusClient
{
    Task<SusSession> SignInAsync(SusCredentials credentials, CancellationToken cancellationToken);

    Task<bool> HasOpeningAsync(SusSession session, AppointmentType appointmentType, CancellationToken cancellationToken);
}
