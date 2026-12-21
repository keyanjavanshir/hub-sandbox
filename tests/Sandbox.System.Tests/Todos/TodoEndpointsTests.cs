using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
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
		var todo = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

		Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		Assert.Equal("Buy milk", todo.GetProperty("title").GetString());
		Assert.False(todo.GetProperty("done").GetBoolean());
		Assert.Equal($"/todos/{todo.GetProperty("id").GetGuid()}", response.Headers.Location?.OriginalString);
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

	[Fact]
	public async Task PostTodos_WithBlankTitle_ReturnsTitleRequiredValidationProblem()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();

		using var response = await client.PostAsJsonAsync("/todos", new AddTodoRequest("   "), TestContext.Current.CancellationToken);
		var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.NotNull(problem);
		Assert.Contains("Todo.TitleRequired", problem.Errors.Keys, StringComparer.Ordinal);
	}

	[Fact]
	public async Task PostTodos_WithoutTitleField_ReturnsTitleRequiredValidationProblem()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();

		using var content = new StringContent("{}", global::System.Text.Encoding.UTF8, "application/json");
		using var response = await client.PostAsync("/todos", content, TestContext.Current.CancellationToken);
		var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.NotNull(problem);
		Assert.Contains("Todo.TitleRequired", problem.Errors.Keys, StringComparer.Ordinal);
	}

	[Fact]
	public async Task GetTodos_OnAFreshService_ReturnsAnEmptyList()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(new Uri("/todos", UriKind.Relative), TestContext.Current.CancellationToken);
		var todos = await response.Content.ReadFromJsonAsync<TodoResponse[]>(TestContext.Current.CancellationToken);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.NotNull(todos);
		Assert.Empty(todos);
	}

	[Fact]
	public async Task GetTodos_AfterAddingTwoTodos_ReturnsBothInInsertionOrder()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();
		using var first = await client.PostAsJsonAsync("/todos", new AddTodoRequest("Buy milk"), TestContext.Current.CancellationToken);
		using var second = await client.PostAsJsonAsync("/todos", new AddTodoRequest("Walk the dog"), TestContext.Current.CancellationToken);
		var firstTodo = await first.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken);
		var secondTodo = await second.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken);

		using var response = await client.GetAsync(new Uri("/todos", UriKind.Relative), TestContext.Current.CancellationToken);
		var todos = await response.Content.ReadFromJsonAsync<TodoResponse[]>(TestContext.Current.CancellationToken);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.NotNull(firstTodo);
		Assert.NotNull(secondTodo);
		Assert.NotNull(todos);
		Assert.Equal([firstTodo, secondTodo], todos);
	}

	[Fact]
	public async Task GetTodos_AfterAddingATodo_ShowsItAsNotDone()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();
		using var added = await client.PostAsJsonAsync("/todos", new AddTodoRequest("Buy milk"), TestContext.Current.CancellationToken);

		using var response = await client.GetAsync(new Uri("/todos", UriKind.Relative), TestContext.Current.CancellationToken);
		var todos = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		var todo = Assert.Single(todos.EnumerateArray());
		Assert.False(todo.GetProperty("done").GetBoolean());
	}

	[Fact]
	public async Task GetTodos_AfterConcurrentAdds_ReturnsEveryAddedTodoOnce()
	{
		await using var factory = new WebApplicationFactory<Program>();
		using var client = factory.CreateClient();
		var posts = Enumerable.Range(0, 500).Select(_ => Task.Run(() => PostTodoAsync(client)));
		var added = await Task.WhenAll(posts);

		using var response = await client.GetAsync(new Uri("/todos", UriKind.Relative), TestContext.Current.CancellationToken);
		var todos = await response.Content.ReadFromJsonAsync<TodoResponse[]>(TestContext.Current.CancellationToken);

		Assert.NotNull(todos);
		Assert.Equal(added.Order(), todos.Select(todo => todo.Id).Order());
	}

	private static async Task<Guid> PostTodoAsync(HttpClient client)
	{
		using var response = await client.PostAsJsonAsync("/todos", new AddTodoRequest("Buy milk"), TestContext.Current.CancellationToken).ConfigureAwait(false);
		var todo = await response.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken).ConfigureAwait(false);
		return todo!.Id;
	}
}
