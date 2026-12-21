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
}
