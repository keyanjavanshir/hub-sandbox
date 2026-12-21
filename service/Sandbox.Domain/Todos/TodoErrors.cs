using Sandbox.Domain.Results;

namespace Sandbox.Domain.Todos;

internal static class TodoErrors
{
	public static readonly DomainError TitleRequired = DomainError.Validation("Todo.TitleRequired", "A todo needs a title.");
}
