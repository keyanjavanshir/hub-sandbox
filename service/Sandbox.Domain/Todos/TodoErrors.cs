using Sandbox.Domain.Results;

namespace Sandbox.Domain.Todos;

public static class TodoErrors
{
	public static readonly DomainError TitleRequired = DomainError.Validation("Todo.TitleRequired", "A todo needs a title.");

	public static readonly DomainError TitleTooLong = DomainError.Validation("Todo.TitleTooLong", $"A todo title can be at most {TodoTitle.MaxLength} characters.");

	public static readonly DomainError NotFound = DomainError.NotFound("Todo.NotFound", "No todo has this id.");
}
