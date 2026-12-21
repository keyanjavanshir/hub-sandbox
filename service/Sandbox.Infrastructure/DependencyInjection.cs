using Microsoft.Extensions.DependencyInjection;
using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Infrastructure.Persistence;

namespace Sandbox.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services)
	{
		services.AddSingleton<InMemoryTodoStore>();
		services.AddSingleton<ITodoRepository>(provider => provider.GetRequiredService<InMemoryTodoStore>());
		services.AddSingleton<ITodoReadModel>(provider => provider.GetRequiredService<InMemoryTodoStore>());
		return services;
	}
}
