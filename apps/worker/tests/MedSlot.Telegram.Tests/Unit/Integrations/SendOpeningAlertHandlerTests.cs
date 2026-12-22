using MedSlot.Monitoring.Contracts.Events;
using MedSlot.Telegram.Integrations;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace MedSlot.Telegram.Tests.Unit.Integrations;

public class SendOpeningAlertHandlerTests
{
    private readonly ITelegramSender _sender = Substitute.For<ITelegramSender>();
    private readonly SendOpeningAlertHandler _handler;

    public SendOpeningAlertHandlerTests()
    {
        _handler = new SendOpeningAlertHandler(_sender, NullLogger<SendOpeningAlertHandler>.Instance);
    }

    [Fact]
    public async Task SendsTheAlertToTheSubscriberChat()
    {
        var notification = new OpeningFoundEvent(Guid.CreateVersion7(), 123456789);

        await _handler.Handle(notification, TestContext.Current.CancellationToken);

        await _sender.Received(1).SendAsync(
            notification.TelegramChatId,
            Arg.Is<string>(text => text.Contains("vaga")),
            Arg.Any<CancellationToken>());
    }
}
