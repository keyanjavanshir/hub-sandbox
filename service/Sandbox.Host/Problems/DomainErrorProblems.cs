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
		ErrorType.NotFound => TypedResults.Problem(
			statusCode: StatusCodes.Status404NotFound,
			title: error.Message,
			extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = error.Code }),
		_ => throw new ArgumentOutOfRangeException(nameof(error), error.Type, "Unmapped error type."),
	};
}
