using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Todos;

namespace Sandbox.Testing.Fakes;

public sealed class FakeTodoRepository : ITodoRepository
{
	private readonly List<Todo> _todos = [];
	private readonly List<Todo> _saved = [];

	public IReadOnlyList<Todo> Todos => _todos;

	public IReadOnlyList<Todo> Saved => _saved;

	public Task AddAsync(Todo todo, CancellationToken cancellationToken)
	{
		_todos.Add(todo);
		return Task.CompletedTask;
	}

	public Task<Todo?> GetByIdAsync(TodoId id, CancellationToken cancellationToken) =>
		Task.FromResult(_todos.Find(todo => todo.Id == id));

	public Task SaveAsync(Todo todo, CancellationToken cancellationToken)
	{
		_saved.Add(todo);
		return Task.CompletedTask;
	}
}
