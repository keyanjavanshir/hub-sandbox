using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Todos;

namespace Sandbox.Infrastructure.Persistence;

internal sealed class InMemoryTodoStore : ITodoRepository
{
	private readonly Lock _gate = new();
	private readonly List<Todo> _todos = [];

	public Task AddAsync(Todo todo, CancellationToken cancellationToken)
	{
		lock (_gate)
		{
			_todos.Add(todo);
		}

		return Task.CompletedTask;
	}
}
