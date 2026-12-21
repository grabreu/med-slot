namespace MedSlot.Monitoring.Schedule;

public sealed class FakeSusSchedule : ISusSchedule
{
    public Task<bool> HasOpeningAsync(string cpf, DateOnly birthDate, CancellationToken cancellationToken) =>
        Task.FromResult(true);
}
