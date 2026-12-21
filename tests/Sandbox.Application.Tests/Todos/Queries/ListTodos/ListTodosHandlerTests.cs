using Sandbox.Application.Todos.Queries.ListTodos;
using Sandbox.Domain.Todos;
using Sandbox.Testing.Fakes;

namespace Sandbox.Application.Tests.Todos.Queries.ListTodos;

public sealed class ListTodosHandlerTests
{
	[Fact]
	public async Task Handle_WithTodos_ReturnsThemInInsertionOrder()
	{
		var readModel = new FakeTodoReadModel();
		readModel.Add(Todo.Create(TodoTitle.Create("Buy milk").Value));
		readModel.Add(Todo.Create(TodoTitle.Create("Walk the dog").Value));
		readModel.Add(Todo.Create(TodoTitle.Create("Call mum").Value));
		var handler = new ListTodosHandler(readModel);

		var todos = await handler.HandleAsync(new ListTodosQuery(), TestContext.Current.CancellationToken);

		Assert.Equal(["Buy milk", "Walk the dog", "Call mum"], todos.Select(todo => todo.Title.Value), StringComparer.Ordinal);
	}
}
