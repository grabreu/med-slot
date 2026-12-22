using Mediator;
using MedSlot.Monitoring.Features;
using MedSlot.Monitoring.Schedule;
using MedSlot.Monitoring.Subscribers;
using MedSlot.Telegram;
using MedSlot.Worker.Tests.Subcutaneous.TestSupport;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;

namespace MedSlot.Worker.Tests.Subcutaneous;

[Collection(nameof(SubcutaneousCollectionFixture))]
public sealed class OpeningAlertTests
{
    private readonly AzuriteFixture _azurite;
    private readonly Subscriber _subscriber = new(Guid.CreateVersion7(), 42, "00000000000", new DateOnly(2000, 1, 31), true);
    private readonly ISusSchedule _schedule = Substitute.For<ISusSchedule>();
    private readonly ITelegramSender _sender = Substitute.For<ITelegramSender>();

    public OpeningAlertTests(AzuriteFixture azurite)
    {
        _azurite = azurite;
        _schedule.HasOpeningAsync(_subscriber.Cpf, _subscriber.BirthDate, Arg.Any<CancellationToken>()).Returns(true);
    }

    [Fact]
    public async Task CheckingOpeningsAgainWhileTheOpeningLastsSendsNoSecondMessage()
    {
        using var host = WorkerHost.Create(_azurite, _subscriber, _schedule, _sender);
        using var scope = host.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<ISender>();
        await mediator.Send(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        var result = await mediator.Send(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsError.ShouldBeFalse();
        await _sender.Received(1).SendAsync(_subscriber.TelegramChatId, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CheckingOpeningsWhenTelegramFailsReportsAFailure()
    {
        _sender.SendAsync(Arg.Any<long>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).ThrowsAsync(new HttpRequestException());
        using var host = WorkerHost.Create(_azurite, _subscriber, _schedule, _sender);
        using var scope = host.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<ISender>();

        var result = await mediator.Send(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
    }
}
