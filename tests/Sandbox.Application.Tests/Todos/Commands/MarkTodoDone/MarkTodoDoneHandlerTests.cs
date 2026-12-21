using Sandbox.Application.Todos.Commands.MarkTodoDone;
using Sandbox.Domain.Todos;
using Sandbox.Testing.Fakes;

namespace Sandbox.Application.Tests.Todos.Commands.MarkTodoDone;

public sealed class MarkTodoDoneHandlerTests
{
	[Fact]
	public async Task Handle_WithAKnownId_SavesTheTodoAsDone()
	{
		var repository = new FakeTodoRepository();
		var todo = Todo.Create(TodoTitle.Create("Buy milk").Value);
		await repository.AddAsync(todo, TestContext.Current.CancellationToken);
		var handler = new MarkTodoDoneHandler(repository);

		var result = await handler.HandleAsync(new MarkTodoDoneCommand(todo.Id.Value), TestContext.Current.CancellationToken);

		var saved = Assert.Single(repository.Saved);
		Assert.Equal(todo.Id, saved.Id);
		Assert.True(saved.Done);
		Assert.True(result.Value.Done);
	}

	[Fact]
	public async Task Handle_WithAnUnknownId_ReturnsNotFoundAndSavesNothing()
	{
		var repository = new FakeTodoRepository();
		await repository.AddAsync(Todo.Create(TodoTitle.Create("Buy milk").Value), TestContext.Current.CancellationToken);
		var handler = new MarkTodoDoneHandler(repository);

		var result = await handler.HandleAsync(new MarkTodoDoneCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

		Assert.Equal("Todo.NotFound", result.Error?.Code);
		Assert.Empty(repository.Saved);
	}
}
