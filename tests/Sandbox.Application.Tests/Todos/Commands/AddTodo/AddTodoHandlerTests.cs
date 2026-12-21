using Sandbox.Application.Todos.Commands.AddTodo;
using Sandbox.Testing.Fakes;

namespace Sandbox.Application.Tests.Todos.Commands.AddTodo;

public sealed class AddTodoHandlerTests
{
	[Fact]
	public async Task Handle_WithTitle_StoresTheTodoInTheRepository()
	{
		var repository = new FakeTodoRepository();
		var handler = new AddTodoHandler(repository);

		var result = await handler.HandleAsync(new AddTodoCommand("Buy milk"), TestContext.Current.CancellationToken);

		var stored = Assert.Single(repository.Todos);
		Assert.Equal("Buy milk", stored.Title.Value);
		Assert.Equal(stored.Id, result.Value.Id);
	}

	[Fact]
	public async Task Handle_WhenTitleIsMissing_ReturnsTitleRequiredAndStoresNothing()
	{
		var repository = new FakeTodoRepository();
		var handler = new AddTodoHandler(repository);

		var result = await handler.HandleAsync(new AddTodoCommand(null), TestContext.Current.CancellationToken);

		Assert.Equal("Todo.TitleRequired", result.Error?.Code);
		Assert.Empty(repository.Todos);
	}

	[Fact]
	public async Task Handle_WhenTitleIsTooLong_ReturnsTitleTooLongAndStoresNothing()
	{
		var repository = new FakeTodoRepository();
		var handler = new AddTodoHandler(repository);

		var result = await handler.HandleAsync(new AddTodoCommand(new string('a', 201)), TestContext.Current.CancellationToken);

		Assert.Equal("Todo.TitleTooLong", result.Error?.Code);
		Assert.Empty(repository.Todos);
	}
}
