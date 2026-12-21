using Sandbox.Application.Abstractions.Persistence;
using Sandbox.Domain.Results;
using Sandbox.Domain.Todos;

namespace Sandbox.Application.Todos.Commands.AddTodo;

public sealed class AddTodoHandler(ITodoRepository repository)
{
	public async Task<Result<Todo>> HandleAsync(AddTodoCommand command, CancellationToken cancellationToken)
	{
		var title = TodoTitle.Create(command.Title);
		if (!title.IsSuccess)
		{
			return Result.Failure<Todo>(title.Error!);
		}

		var todo = Todo.Create(title.Value);
		await repository.AddAsync(todo, cancellationToken).ConfigureAwait(false);
		return Result.Success(todo);
	}
}
