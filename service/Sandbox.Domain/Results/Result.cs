namespace Sandbox.Domain.Results;

public class Result
{
	protected Result(DomainError? error)
	{
		Error = error;
	}

	public DomainError? Error { get; }

	public bool IsSuccess => Error is null;

	public static Result<TValue> Success<TValue>(TValue value) => new(value, null);

	public static Result<TValue> Failure<TValue>(DomainError error) => new(default, error);
}
