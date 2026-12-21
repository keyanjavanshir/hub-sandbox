using Sandbox.Domain.Todos;

namespace Sandbox.Domain.Tests.Todos;

public sealed class TodoTests
{
	[Fact]
	public void Create_WithTitle_IsNotDone()
	{
		var todo = Todo.Create(TodoTitle.Create("Buy milk").Value);

		Assert.False(todo.Done);
	}

	[Fact]
	public void MarkDone_OnAnOpenTodo_MakesItDone()
	{
		var todo = Todo.Create(TodoTitle.Create("Buy milk").Value);

		todo.MarkDone();

		Assert.True(todo.Done);
	}

	[Fact]
	public void MarkDone_Twice_KeepsItDone()
	{
		var todo = Todo.Create(TodoTitle.Create("Buy milk").Value);

		todo.MarkDone();
		todo.MarkDone();

		Assert.True(todo.Done);
	}
}
