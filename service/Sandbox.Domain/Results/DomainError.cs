namespace Sandbox.Domain.Results;

public sealed record DomainError(string Code, string Message, ErrorType Type)
{
	public static DomainError Validation(string code, string message) => new(code, message, ErrorType.Validation);
}
