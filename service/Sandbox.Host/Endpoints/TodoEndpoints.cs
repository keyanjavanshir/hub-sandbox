using Sandbox.Application.Todos.Commands.AddTodo;
using Sandbox.Contracts.Todos;
using Sandbox.Domain.Todos;
using Sandbox.Host.Problems;

namespace Sandbox.Host.Endpoints;

internal static class TodoEndpoints
{
	public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapPost("/todos", AddTodoAsync);
		return endpoints;
	}

	private static async Task<IResult> AddTodoAsync(AddTodoRequest request, AddTodoHandler handler, CancellationToken cancellationToken)
	{
		var result = await handler.HandleAsync(new AddTodoCommand(request.Title), cancellationToken).ConfigureAwait(false);
		if (!result.IsSuccess)
		{
			return result.Error!.ToProblem();
		}

		var response = ToResponse(result.Value);
		return TypedResults.Created($"/todos/{response.Id}", response);
	}

	private static TodoResponse ToResponse(Todo todo) => new(todo.Id.Value, todo.Title.Value);
}
