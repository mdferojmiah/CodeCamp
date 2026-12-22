using Moq;
using TestProject.Models;
using TestProject.Repositories;
using TestProject.Services;

namespace UnitTest.Services;
public class TodoServiceTest
{
    private readonly Mock<ITodoRepository> _mockTodoRepository;
    private readonly ITodoService _todoService;

    public TodoServiceTest()
    {
        _mockTodoRepository = new Mock<ITodoRepository>();
        _todoService = new TodoService(_mockTodoRepository.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateToDo_WithCorrectProperties()
    {
        var todo = new Todo
        {
            //arrange
            Id = new Guid("cc08954c-5aaa-4e02-8e15-42ad1cc2e74f"),
            Title = "Demo Title",
            Description = "Demo descriton.....",
            Priority = Priority.High,
            DueDate = DateTime.Parse("2026-12-22").AddDays(7),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockTodoRepository
            .Setup(repo => repo.CreateAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Todo t, CancellationToken _) => t);

        //act
        var result = await _todoService.CreateAsync(new CreateTodoRequest(
            Title: "Demo Title",
            Description: "Demo description.....",
            Priority: Priority.High,
            DueDate: DateTime.Parse("2026-12-22").AddDays(7)
        ));

        //assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(todo.Title, result.Title);
    }

    [Theory]
    [InlineData("d290f1ee-6c54-4b01-90e6-d701748f0851")]
    [InlineData("3f2504e0-4f89-11d3-9a0c-0305e82c3301")]
    [InlineData("7c9e6679-7425-40de-944b-e07fc1f90ae7")]
    [InlineData("f47ac10b-58cc-4372-a567-0e02b2c3d479")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GetByIdAsync_ShouldThrowKeyNotFoundException_WhenNotExits(string guidString)
    {
        //arrange
        var id = new Guid(guidString);

        _mockTodoRepository
            .Setup(repo => repo.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Todo?)null);

        //act
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _todoService.GetByIdAsync(id)
            );

        //assert
        Assert.Equal($"Todo with id '{id}' was not found.", exception.Message);
    }
}