using Sandbox.Domain.Todos;

namespace Sandbox.Application.Abstractions.Persistence;

public interface ITodoRepository
{
	Task AddAsync(Todo todo, CancellationToken cancellationToken);
}
