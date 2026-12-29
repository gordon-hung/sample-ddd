using SampleDomainDrivenDesign.Application.Announcement.Log;
using SampleDomainDrivenDesign.Domain.Announcement;
using SampleDomainDrivenDesign.WebApi.MessageConsumers;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace SampleDomainDrivenDesign.IntegrationTests.MessageConsumers;

public class AnnouncementConsumerTests
{
	[Fact]
	public async Task LogConsumer_PublishesTheLogNotification()
	{
		var mediator = Substitute.For<IMediator>();
		var message = new AnnouncementLogDomainEvent(Guid.NewGuid(), Guid.NewGuid(), "Published", DateTimeOffset.UtcNow);
		var context = Substitute.For<ConsumeContext<AnnouncementLogDomainEvent>>();
		context.Message.Returns(message);

		await new AnnouncementLogConsumer(NullLogger<AnnouncementLogConsumer>.Instance, mediator).Consume(context);

		await mediator.Received(1).Publish(
			new LogAnnouncementNotification(message.Id, message.AnnouncementId, AnnouncementStatus.Published, message.LogAt),
			Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task PublishedConsumer_CompletesWithoutSideEffects()
	{
		var context = Substitute.For<ConsumeContext<AnnouncementPublishedDomainEvent>>();
		context.Message.Returns(new AnnouncementPublishedDomainEvent(Guid.NewGuid(), "title"));

		await new AnnouncementPublishedConsumer(NullLogger<AnnouncementPublishedConsumer>.Instance).Consume(context);

		Assert.All(context.ReceivedCalls(), call => Assert.Equal("get_Message", call.GetMethodInfo().Name));
	}
}
