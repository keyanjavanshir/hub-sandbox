using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Todos;

namespace Sandbox.Infrastructure.Persistence;

internal sealed class InMemoryTodoStore : ITodoRepository, ITodoReadModel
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

	public Task<Todo?> GetByIdAsync(TodoId id, CancellationToken cancellationToken)
	{
		lock (_gate)
		{
			return Task.FromResult(_todos.Find(todo => todo.Id == id));
		}
	}

	public Task SaveAsync(Todo todo, CancellationToken cancellationToken)
	{
		lock (_gate)
		{
			_todos[_todos.FindIndex(stored => stored.Id == todo.Id)] = todo;
		}

		return Task.CompletedTask;
	}

	public Task<IReadOnlyList<Todo>> ListAsync(CancellationToken cancellationToken)
	{
		lock (_gate)
		{
			return Task.FromResult<IReadOnlyList<Todo>>([.. _todos]);
		}
	}
}
