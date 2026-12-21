namespace Sandbox.Domain.Results;

public sealed class Result<TValue> : Result
{
	private readonly TValue? _value;

	internal Result(TValue? value, DomainError? error)
		: base(error)
	{
		_value = value;
	}

	public TValue Value => IsSuccess
		? _value!
		: throw new InvalidOperationException("A failed result has no value.");
}
