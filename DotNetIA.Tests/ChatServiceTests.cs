using DotNetIA.API.Services;
using DotNetIA.API.Settings;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Moq;

namespace DotNetIA.Tests.Services;

public class ChatServiceTests
{
    private readonly Mock<IChatClient> _chatClientMock;
    private readonly IOptions<AISettings> _options;
    private readonly ChatService _service;

    public ChatServiceTests()
    {
        _chatClientMock = new Mock<IChatClient>();
        _options = Options.Create(new AISettings
        {
            Temperature = 0.4f,
            MaxOutputTokens = 200
        });
        _service = new ChatService(_chatClientMock.Object, _options);
    }

    public static IEnumerable<object[]> InvalidPromptData =>
        new List<object[]>
        {
            new object[] { null },
            new object[] { "" },
            new object[] { "   " }
        };

    #region AskSimpleQuestionAsync

    [Theory]
    [MemberData(nameof(InvalidPromptData))]
    public async Task AskSimpleQuestionAsync_ShouldThrowArgumentException_WhenPromptIsNullOrWhiteSpace(string prompt)
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AskSimpleQuestionAsync(prompt));

        Assert.Equal("Prompt cannot be null or empty.", exception.Message.Split('(')[0].Trim());
        Assert.Equal("prompt", exception.ParamName);
    }

    [Fact]
    public async Task AskSimpleQuestionAsync_ShouldReturnResponseText_WhenResponseIsNotNull()
    {
        // Arrange
        var expectedResponse = "Expected response";
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, expectedResponse)));

        // Act
        var result = await _service.AskSimpleQuestionAsync("Test prompt");

        // Assert
        Assert.Equal(expectedResponse, result);
    }

    [Fact]
    public async Task AskSimpleQuestionAsync_ShouldReturnDefaultMessage_WhenResponseTextIsEmpty()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "")));

        // Act
        var result = await _service.AskSimpleQuestionAsync("Test prompt");

        // Assert
        Assert.Equal("No response.", result);
    }

    [Fact]
    public async Task AskSimpleQuestionAsync_ShouldReturnDefaultMessage_WhenResponseTextIsWhitespace()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "   ")));

        // Act
        var result = await _service.AskSimpleQuestionAsync("Test prompt");

        // Assert
        Assert.Equal("No response.", result);
    }

    [Fact]
    public async Task AskSimpleQuestionAsync_ShouldCallClientExactlyOnce_WhenPromptIsValid()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));

        // Act
        await _service.AskSimpleQuestionAsync("Test prompt");

        // Assert
        _chatClientMock.Verify(
            client => client.GetResponseAsync(
                It.IsAny<IEnumerable<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region AskWithSystemPromptAsync

    [Theory]
    [MemberData(nameof(InvalidPromptData))]
    public async Task AskWithSystemPromptAsync_ShouldThrowArgumentException_WhenPromptIsNullOrWhiteSpace(string prompt)
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AskWithSystemPromptAsync(prompt));

        Assert.Equal("Prompt cannot be null or empty.", exception.Message.Split('(')[0].Trim());
        Assert.Equal("prompt", exception.ParamName);
    }

    [Fact]
    public async Task AskWithSystemPromptAsync_ShouldReturnResponseText_WhenResponseIsNotNull()
    {
        // Arrange
        var expectedResponse = "Expected response";
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, expectedResponse)));

        // Act
        var result = await _service.AskWithSystemPromptAsync("Test prompt");

        // Assert
        Assert.Equal(expectedResponse, result);
    }

    [Fact]
    public async Task AskWithSystemPromptAsync_ShouldReturnDefaultMessage_WhenResponseTextIsEmpty()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "")));

        // Act
        var result = await _service.AskWithSystemPromptAsync("Test prompt");

        // Assert
        Assert.Equal("No response.", result);
    }

    [Fact]
    public async Task AskWithSystemPromptAsync_ShouldReturnDefaultMessage_WhenResponseTextIsWhitespace()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "   ")));

        // Act
        var result = await _service.AskWithSystemPromptAsync("Test prompt");

        // Assert
        Assert.Equal("No response.", result);
    }

    [Fact]
    public async Task AskWithSystemPromptAsync_ShouldSendCorrectMessages_WhenPromptIsValid()
    {
        // Arrange
        IList<ChatMessage>? capturedMessages = null;

        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<ChatMessage>, ChatOptions, CancellationToken>(
                (msgs, _, _) => capturedMessages = msgs.ToList())
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));

        // Act
        await _service.AskWithSystemPromptAsync("Test prompt");

        // Assert
        Assert.NotNull(capturedMessages);
        Assert.Equal(2, capturedMessages!.Count);
        Assert.Equal(ChatRole.System, capturedMessages[0].Role);
        Assert.Contains("Provide concise answers", capturedMessages[0].Text);
        Assert.Equal(ChatRole.User, capturedMessages[1].Role);
        Assert.Equal("Test prompt", capturedMessages[1].Text);
    }

    [Fact]
    public async Task AskWithSystemPromptAsync_ShouldPassCorrectChatOptions_WhenPromptIsValid()
    {
        // Arrange
        ChatOptions? capturedOptions = null;

        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<ChatMessage>, ChatOptions, CancellationToken>(
                (_, opts, _) => capturedOptions = opts)
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));

        // Act
        await _service.AskWithSystemPromptAsync("Test prompt");

        // Assert
        Assert.NotNull(capturedOptions);
        Assert.Equal(0.4f, capturedOptions!.Temperature);
        Assert.Equal(200, capturedOptions.MaxOutputTokens);
    }

    [Fact]
    public async Task AskWithSystemPromptAsync_ShouldCallClientExactlyOnce_WhenPromptIsValid()
    {
        // Arrange
        _chatClientMock
            .Setup(client => client.GetResponseAsync(
                It.IsAny<IList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));

        // Act
        await _service.AskWithSystemPromptAsync("Test prompt");

        // Assert
        _chatClientMock.Verify(
            client => client.GetResponseAsync(
                It.IsAny<IList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion
}