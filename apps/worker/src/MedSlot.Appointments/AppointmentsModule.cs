using MedSlot.Appointments.Sus;
using Microsoft.Extensions.DependencyInjection;

namespace MedSlot.Appointments;

public static class AppointmentsModule
{
    public static IServiceCollection AddAppointmentsModule(this IServiceCollection services)
    {
        services.AddTransient<ISusClient, FakeSusClient>();

        return services;
    }
}
