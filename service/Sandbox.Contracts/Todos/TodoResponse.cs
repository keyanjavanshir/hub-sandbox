namespace Sandbox.Contracts.Todos;

public sealed record TodoResponse(Guid Id, string Title, bool Done);
