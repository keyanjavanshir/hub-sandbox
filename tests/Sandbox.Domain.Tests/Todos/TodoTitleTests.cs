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

	[Fact]
	public void Create_WhenTitleHas201Characters_ReturnsTitleTooLong()
	{
		var result = TodoTitle.Create(new string('a', 201));

		Assert.Equal("Todo.TitleTooLong", result.Error?.Code);
	}

	[Fact]
	public void Create_WhenTitleHas200Characters_ReturnsTheTitleUnchanged()
	{
		var title = " " + new string('a', 199);

		var result = TodoTitle.Create(title);

		Assert.Equal(title, result.Value.Value);
	}
}
