using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Todos;

namespace Sandbox.Application.Todos.Queries.ListTodos;

public sealed class ListTodosHandler(ITodoReadModel readModel)
{
	public Task<IReadOnlyList<Todo>> HandleAsync(ListTodosQuery query, CancellationToken cancellationToken) =>
		readModel.ListAsync(cancellationToken);
}
