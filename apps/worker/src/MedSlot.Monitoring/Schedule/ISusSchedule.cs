namespace MedSlot.Monitoring.Schedule;

public interface ISusSchedule
{
    Task<bool> HasOpeningAsync(string cpf, DateOnly birthDate, CancellationToken cancellationToken);
}
