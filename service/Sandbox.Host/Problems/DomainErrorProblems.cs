using Sandbox.Domain.Results;

namespace Sandbox.Host.Problems;

internal static class DomainErrorProblems
{
	public static IResult ToProblem(this DomainError error) => error.Type switch
	{
		ErrorType.Validation => TypedResults.ValidationProblem(new Dictionary<string, string[]>(StringComparer.Ordinal)
		{
			[error.Code] = [error.Message],
		}),
		_ => throw new ArgumentOutOfRangeException(nameof(error), error.Type, "Unmapped error type."),
	};
}
