using Mediator;

namespace MedSlot.Appointments.Contracts.Events;

public sealed record AppointmentsCheckedEvent(
    string AccountId,
    AppointmentType AppointmentType,
    bool HasOpening) : INotification;
