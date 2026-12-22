using Mediator;
using MedSlot.Monitoring.Contracts.Events;
using MedSlot.Monitoring.Features;
using MedSlot.Monitoring.Schedule;
using MedSlot.Monitoring.SentAlerts;
using MedSlot.Monitoring.Subscribers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;

namespace MedSlot.Monitoring.Tests.Unit.Features;

public sealed class CheckOpeningsHandlerTests
{
    private readonly List<Subscriber> _subscribers = [];
    private readonly ISusSchedule _schedule = Substitute.For<ISusSchedule>();
    private readonly ISentAlertStore _sentAlerts = Substitute.For<ISentAlertStore>();
    private readonly IPublisher _publisher = Substitute.For<IPublisher>();
    private readonly CheckOpeningsHandler _handler;

    public CheckOpeningsHandlerTests()
    {
        _handler = new CheckOpeningsHandler(
            Options.Create(_subscribers),
            _schedule,
            _sentAlerts,
            _publisher,
            NullLogger<CheckOpeningsHandler>.Instance);
    }

    [Fact]
    public async Task PublishesAnOpeningWhenThereIsOne()
    {
        var subscriber = AddSubscriber("11111111111");
        _schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        await _publisher.Received(1).Publish(
            new OpeningFoundEvent(subscriber.Id, subscriber.TelegramChatId),
            Arg.Any<CancellationToken>());
        await _sentAlerts.Received(1).MarkAsSentAsync(subscriber.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DoesNotPublishAnOpeningAlreadySent()
    {
        var subscriber = AddSubscriber("11111111111");
        _schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, Arg.Any<CancellationToken>()).Returns(true);
        _sentAlerts.WasSentAsync(subscriber.Id, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        await _publisher.DidNotReceive().Publish(Arg.Any<OpeningFoundEvent>(), Arg.Any<CancellationToken>());
        await _sentAlerts.DidNotReceive().ClearAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ClearsTheSentAlertWhenTheOpeningIsGone()
    {
        var subscriber = AddSubscriber("11111111111");
        _schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, Arg.Any<CancellationToken>()).Returns(false);
        _sentAlerts.WasSentAsync(subscriber.Id, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        await _sentAlerts.Received(1).ClearAsync(subscriber.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DoesNotMarkAsSentWhenPublishingFails()
    {
        var subscriber = AddSubscriber("11111111111");
        _schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, Arg.Any<CancellationToken>()).Returns(true);
        _publisher.Publish(Arg.Any<OpeningFoundEvent>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException());

        var result = await _handler.Handle(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        await _sentAlerts.DidNotReceive().MarkAsSentAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DoesNotPublishWhenThereIsNoOpening()
    {
        var subscriber = AddSubscriber("11111111111");
        _schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, Arg.Any<CancellationToken>()).Returns(false);

        var result = await _handler.Handle(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        await _publisher.DidNotReceive().Publish(Arg.Any<OpeningFoundEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SkipsInactiveSubscribers()
    {
        var subscriber = AddSubscriber("11111111111", isActive: false);
        _schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        await _schedule.DidNotReceive().HasOpeningAsync(Arg.Any<string>(), Arg.Any<DateOnly>(), Arg.Any<CancellationToken>());
        await _publisher.DidNotReceive().Publish(Arg.Any<OpeningFoundEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task KeepsCheckingAfterOneSubscriberFails()
    {
        var failing = AddSubscriber("11111111111");
        var working = AddSubscriber("22222222222");
        _schedule.HasOpeningAsync(failing.Cpf, failing.BirthDate, Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException());
        _schedule.HasOpeningAsync(working.Cpf, working.BirthDate, Arg.Any<CancellationToken>()).Returns(true);

        var result = await _handler.Handle(new CheckOpeningsCommand(), TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        await _publisher.Received(1).Publish(
            new OpeningFoundEvent(working.Id, working.TelegramChatId),
            Arg.Any<CancellationToken>());
    }

    private Subscriber AddSubscriber(string cpf, bool isActive = true)
    {
        var subscriber = new Subscriber(
            Guid.CreateVersion7(),
            _subscribers.Count + 1,
            cpf,
            new DateOnly(2000, 1, 1),
            isActive);
        _subscribers.Add(subscriber);

        return subscriber;
    }
}
