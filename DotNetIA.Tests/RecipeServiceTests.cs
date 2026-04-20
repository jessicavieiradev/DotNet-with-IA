using DotNetIA.API.Services;
using DotNetIA.API.Settings;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Moq;

namespace DotNetIA.Tests.Services;

public class RecipeServiceTests
{
    private readonly Mock<IChatClient> _chatClientMock;
    private readonly IOptions<AISettings> _options;
    private readonly RecipeService _service;

    public RecipeServiceTests()
    {
        _chatClientMock = new Mock<IChatClient>();
        _options = Options.Create(new AISettings
        {
            Temperature = 0.4f,
            MaxOutputTokens = 200
        });
        _service = new RecipeService(_chatClientMock.Object, _options);
    }

   [Fact]
    public async Task GenerateRecipe_ShouldReturnRecipeText_WhenResponseIsValid()
    {
        // Arrange
        var expectedRecipe = "Title: Quick Pasta\n\nIngredients:\n- Pasta\n- Tomato";

        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, expectedRecipe)));

        // Act
        var result = await _service.GenerateRecipe("pasta, tomato", "Italian", "none");

        // Assert
        Assert.Equal(expectedRecipe, result);
    }

    [Fact]
    public async Task GenerateRecipe_ShouldReturnDefaultMessage_WhenResponseTextIsNull()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "")));

        // Act
        var result = await _service.GenerateRecipe("pasta", "Italian", "none");

        // Assert
        Assert.Equal("No recipe generated.", result);
    }

    [Fact]
    public async Task GenerateRecipe_ShouldSendCorrectMessages_WhenCalled()
    {
        // Arrange
        IList<ChatMessage>? capturedMessages = null;

        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<ChatMessage>, ChatOptions, CancellationToken>(
                (msgs, _, _) => capturedMessages = msgs.ToList())
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));

        // Act
        await _service.GenerateRecipe("eggs, cheese", "French", "gluten-free");

        // Assert
        Assert.NotNull(capturedMessages);
        Assert.Equal(2, capturedMessages!.Count);
        Assert.Equal(ChatRole.System, capturedMessages[0].Role);
        Assert.Contains("professional chef", capturedMessages[0].Text);
        Assert.Equal(ChatRole.User, capturedMessages[1].Role);
        Assert.Contains("eggs, cheese", capturedMessages[1].Text);
        Assert.Contains("French", capturedMessages[1].Text);
        Assert.Contains("gluten-free", capturedMessages[1].Text);
    }

    [Fact]
    public async Task GenerateRecipe_ShouldPassCorrectChatOptions_WhenCalled()
    {
        // Arrange
        ChatOptions? capturedOptions = null;

        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<ChatMessage>, ChatOptions, CancellationToken>(
                (_, opts, _) => capturedOptions = opts)
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));

        // Act
        await _service.GenerateRecipe("pasta", "Italian", "none");

        // Assert
        Assert.NotNull(capturedOptions);
        Assert.Equal(0.4f, capturedOptions!.Temperature);
        Assert.Equal(200, capturedOptions.MaxOutputTokens);
    }

    [Fact]
    public async Task GenerateRecipe_ShouldCallClientExactlyOnce_WhenCalled()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));

        // Act
        await _service.GenerateRecipe("pasta", "Italian", "none");

        // Assert
        _chatClientMock.Verify(
            client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}