namespace Sandbox.Domain.Todos;

public sealed class Todo
{
	private Todo(TodoId id, TodoTitle title)
	{
		Id = id;
		Title = title;
	}

	public TodoId Id { get; }

	public TodoTitle Title { get; }

	public bool Done { get; }

	public static Todo Create(TodoTitle title) => new(TodoId.New(), title);
}
