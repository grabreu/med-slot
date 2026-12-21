using Mediator;
using MedSlot.Appointments;
using MedSlot.Appointments.Contracts;
using MedSlot.Appointments.Contracts.Events;
using MedSlot.Telegram;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
});

builder.Services.AddAppointmentsModule();
builder.Services.AddTelegramModule();

using var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();

var publisher = scope.ServiceProvider.GetRequiredService<IPublisher>();

await publisher.Publish(new AppointmentsCheckedEvent("account-1", AppointmentType.Medical, false));
