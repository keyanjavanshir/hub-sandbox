using Sandbox.Domain.Todos;

namespace Sandbox.Application.Abstractions.Persistence;

public interface ITodoRepository
{
	Task AddAsync(Todo todo, CancellationToken cancellationToken);

	Task<Todo?> GetByIdAsync(TodoId id, CancellationToken cancellationToken);

	Task SaveAsync(Todo todo, CancellationToken cancellationToken);
}
