using Mediator;
using MedSlot.Monitoring;
using MedSlot.Monitoring.Features;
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

builder.Services.AddMonitoringModule();
builder.Services.AddTelegramModule();

using var host = builder.Build();

await host.StartAsync();

var cancellationToken = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;

using var scope = host.Services.CreateScope();
var sender = scope.ServiceProvider.GetRequiredService<ISender>();
var result = await sender.Send(new CheckOpeningsCommand(), cancellationToken);

if (result.IsError)
{
    Environment.ExitCode = 1;
}

await host.StopAsync();
