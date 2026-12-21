using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Sandbox.Contracts.Todos;

namespace Sandbox.System.Tests.Todos;

public sealed class TodoEndpointsTests
{
	[Fact]
	public async Task PostTodos_WithTitle_ReturnsTheCreatedTodoAtItsLocation()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();

		using var response = await client.PostAsJsonAsync("/todos", new AddTodoRequest("Buy milk"), TestContext.Current.CancellationToken);
		var todo = await response.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken);

		Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		Assert.NotNull(todo);
		Assert.Equal("Buy milk", todo.Title);
		Assert.Equal($"/todos/{todo.Id}", response.Headers.Location?.OriginalString);
	}

	[Fact]
	public async Task PostTodos_Twice_ReturnsDifferentIds()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();

		using var first = await client.PostAsJsonAsync("/todos", new AddTodoRequest("Buy milk"), TestContext.Current.CancellationToken);
		using var second = await client.PostAsJsonAsync("/todos", new AddTodoRequest("Buy milk"), TestContext.Current.CancellationToken);
		var firstTodo = await first.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken);
		var secondTodo = await second.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken);

		Assert.NotEqual(firstTodo?.Id, secondTodo?.Id);
	}
}
