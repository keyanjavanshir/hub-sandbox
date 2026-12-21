using Sandbox.Domain.Results;

namespace Sandbox.Domain.Todos;

public sealed record TodoTitle
{
	internal const int MaxLength = 200;

	private TodoTitle(string value)
	{
		Value = value;
	}

	public string Value { get; }

	public static Result<TodoTitle> Create(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return Result.Failure<TodoTitle>(TodoErrors.TitleRequired);
		}

		if (value.Length > MaxLength)
		{
			return Result.Failure<TodoTitle>(TodoErrors.TitleTooLong);
		}

		return Result.Success(new TodoTitle(value));
	}
}
