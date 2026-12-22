using System.ComponentModel.DataAnnotations;

namespace MedSlot.Monitoring.Schedule.Blumenau;

public sealed class BlumenauSusOptions
{
    public const string SectionName = "BlumenauSus";

    [Required] public string BaseUrl { get; init; } = string.Empty;
    [Required] public string ClientId { get; init; } = string.Empty;
    [Required] public string EmailDomain { get; init; } = string.Empty;
}
