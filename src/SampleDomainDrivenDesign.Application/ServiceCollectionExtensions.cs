using System.Reflection;
using SampleDomainDrivenDesign.Application.Abstractions.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace SampleDomainDrivenDesign.Application;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddMediatR(cfg =>
		{
			cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
			cfg.AddOpenBehavior(typeof(HandleTracingPipelineBehavior<,>));
			cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
		});
		return services;
	}
}