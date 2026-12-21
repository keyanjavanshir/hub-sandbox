using Sandbox.Domain.Results;

namespace Sandbox.Domain.Todos;

public sealed record TodoTitle
{
	private TodoTitle(string value)
	{
		Value = value;
	}

	public string Value { get; }

	public static Result<TodoTitle> Create(string? value) => string.IsNullOrWhiteSpace(value)
		? Result.Failure<TodoTitle>(TodoErrors.TitleRequired)
		: Result.Success(new TodoTitle(value));
}
