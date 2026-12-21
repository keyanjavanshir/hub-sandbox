using Sandbox.Domain.Todos;

namespace Sandbox.Application.Abstractions.Persistence;

public interface ITodoReadModel
{
	Task<IReadOnlyList<Todo>> ListAsync(CancellationToken cancellationToken);
}
