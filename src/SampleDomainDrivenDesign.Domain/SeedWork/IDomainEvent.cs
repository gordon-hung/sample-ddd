namespace SampleDomainDrivenDesign.Domain.SeedWork;

public interface IDomainEvent
{
	DateTimeOffset PublishAt { get; }
}