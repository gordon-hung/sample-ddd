namespace SampleDomainDrivenDesign.Domain.SeedWork;

public interface IRepository : IAggregateRoot
{
	IUnitOfWork UnitOfWork { get; }
}