using Microsoft.Extensions.DependencyInjection;
using Sandbox.Application.Todos.Commands.AddTodo;

namespace Sandbox.Application;

public static class DependencyInjection
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddScoped<AddTodoHandler>();
		return services;
	}
}
