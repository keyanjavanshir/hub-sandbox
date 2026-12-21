using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Todos;

namespace Sandbox.Testing.Fakes;

public sealed class FakeTodoReadModel : ITodoReadModel
{
	private readonly List<Todo> _todos = [];

	public void Add(Todo todo) => _todos.Add(todo);

	public Task<IReadOnlyList<Todo>> ListAsync(CancellationToken cancellationToken) =>
		Task.FromResult<IReadOnlyList<Todo>>([.. _todos]);
}
