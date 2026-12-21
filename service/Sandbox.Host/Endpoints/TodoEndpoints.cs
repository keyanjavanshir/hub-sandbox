using Sandbox.Application.Todos.Commands.AddTodo;
using Sandbox.Application.Todos.Commands.MarkTodoDone;
using Sandbox.Application.Todos.Queries.ListTodos;
using Sandbox.Contracts.Todos;
using Sandbox.Domain.Todos;
using Sandbox.Host.Problems;

namespace Sandbox.Host.Endpoints;

internal static class TodoEndpoints
{
	public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapPost("/todos", AddTodoAsync);
		endpoints.MapGet("/todos", ListTodosAsync);
		endpoints.MapPost("/todos/{id:guid}/done", MarkTodoDoneAsync);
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

	private static async Task<IResult> ListTodosAsync(ListTodosHandler handler, CancellationToken cancellationToken)
	{
		var todos = await handler.HandleAsync(new ListTodosQuery(), cancellationToken).ConfigureAwait(false);
		return TypedResults.Ok(todos.Select(ToResponse).ToList());
	}

	private static async Task<IResult> MarkTodoDoneAsync(Guid id, MarkTodoDoneHandler handler, CancellationToken cancellationToken)
	{
		var result = await handler.HandleAsync(new MarkTodoDoneCommand(id), cancellationToken).ConfigureAwait(false);
		if (!result.IsSuccess)
		{
			return result.Error!.ToProblem();
		}

		return TypedResults.Ok(ToResponse(result.Value));
	}

	private static TodoResponse ToResponse(Todo todo) => new(todo.Id.Value, todo.Title.Value, todo.Done);
}
