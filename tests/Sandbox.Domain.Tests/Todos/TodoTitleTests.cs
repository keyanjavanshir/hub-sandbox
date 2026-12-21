using Sandbox.Domain.Todos;

namespace Sandbox.Domain.Tests.Todos;

public sealed class TodoTitleTests
{
	[Fact]
	public void Create_WhenTitleIsNull_ReturnsTitleRequired()
	{
		var result = TodoTitle.Create(null);

		Assert.Equal("Todo.TitleRequired", result.Error?.Code);
	}

	[Fact]
	public void Create_WhenTitleIsEmpty_ReturnsTitleRequired()
	{
		var result = TodoTitle.Create(string.Empty);

		Assert.Equal("Todo.TitleRequired", result.Error?.Code);
	}

	[Fact]
	public void Create_WhenTitleIsWhitespaceOnly_ReturnsTitleRequired()
	{
		var result = TodoTitle.Create(" \t\n ");

		Assert.Equal("Todo.TitleRequired", result.Error?.Code);
	}
}
