using Microsoft.Extensions.DependencyInjection;
using Sandbox.Application.Todos.Commands.AddTodo;
using Sandbox.Application.Todos.Commands.MarkTodoDone;
using Sandbox.Application.Todos.Queries.ListTodos;

namespace Sandbox.Application;

public static class DependencyInjection
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddScoped<AddTodoHandler>();
		services.AddScoped<ListTodosHandler>();
		services.AddScoped<MarkTodoDoneHandler>();
		return services;
	}
}
