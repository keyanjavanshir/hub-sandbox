using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Results;
using Sandbox.Domain.Todos;

namespace Sandbox.Application.Todos.Commands.MarkTodoDone;

public sealed class MarkTodoDoneHandler(ITodoRepository repository)
{
	public async Task<Result<Todo>> HandleAsync(MarkTodoDoneCommand command, CancellationToken cancellationToken)
	{
		var todo = await repository.GetByIdAsync(new TodoId(command.Id), cancellationToken).ConfigureAwait(false);
		if (todo is null)
		{
			return Result.Failure<Todo>(TodoErrors.NotFound);
		}

		todo.MarkDone();
		await repository.SaveAsync(todo, cancellationToken).ConfigureAwait(false);
		return Result.Success(todo);
	}
}
