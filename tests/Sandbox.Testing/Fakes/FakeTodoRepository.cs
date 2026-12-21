using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Todos;

namespace Sandbox.Testing.Fakes;

public sealed class FakeTodoRepository : ITodoRepository
{
	private readonly List<Todo> _todos = [];

	public IReadOnlyList<Todo> Todos => _todos;

	public Task AddAsync(Todo todo, CancellationToken cancellationToken)
	{
		_todos.Add(todo);
		return Task.CompletedTask;
	}
}
