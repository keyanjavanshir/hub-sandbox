using Sandbox.Domain.Results;

namespace Sandbox.Domain.Todos;

internal static class TodoErrors
{
	public static readonly DomainError TitleRequired = DomainError.Validation("Todo.TitleRequired", "A todo needs a title.");

	public static readonly DomainError TitleTooLong = DomainError.Validation("Todo.TitleTooLong", $"A todo title can be at most {TodoTitle.MaxLength} characters.");
}
