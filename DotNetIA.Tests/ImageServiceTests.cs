using DotNetIA.API.Services;
using Microsoft.Extensions.AI;
using Moq;

namespace DotNetIA.Tests.Services
{
    public class ImageServiceTests
    {
        private readonly Mock<IImageGenerator> _imageGeneratorMock;
        private readonly ImageService _service;

        private static readonly byte[] FakePngBytes = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==");
    
        public ImageServiceTests()
        {
            _imageGeneratorMock = new Mock<IImageGenerator>();
            _service = new ImageService(_imageGeneratorMock.Object);
        }

        public static IEnumerable<object[]> InvalidPromptData =>
        new List<object[]>
        {
            new object[] { null },
            new object[] { "" },
            new object[] { "   " }
        };

        [Theory]
        [MemberData(nameof(InvalidPromptData))]
        public async Task GenerateImageAsync_ShouldThrowArgumentException_WhenPromptIsNullOrWhiteSpace(string prompt)
        {
            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _service.GenerateImageAsync(prompt));
            Assert.Equal("Prompt cannot be null or empty.", exception.Message.Split('(')[0].Trim());
            Assert.Equal("prompt", exception.ParamName);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldPassCorrectImageOptions_WhenCalled()
        {
            // Arrange
            var prompt = "A beautiful sunset over the mountains";

            Microsoft.Extensions.AI.ImageGenerationOptions? capturedOptions = null;

            var contents = new List<AIContent> { new DataContent(FakePngBytes, "image/png") };

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(), 
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .Callback<ImageGenerationRequest, ImageGenerationOptions, CancellationToken>((_, options, _) =>
                {
                    capturedOptions = options;
                })
                .ReturnsAsync(new ImageGenerationResponse(contents));
            // Act
            await _service.GenerateImageAsync(prompt);
            // Assert
            Assert.NotNull(capturedOptions);
            Assert.Equal(1024, capturedOptions.ImageSize.Value.Width);
            Assert.Equal(1024, capturedOptions.ImageSize.Value.Height);
            Assert.Equal("image/png", capturedOptions.MediaType);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldThrowException_WhenResponseIsNull()
        {
            // Arrange
            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((ImageGenerationResponse)null!);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GenerateImageAsync("valid prompt"));

            Assert.Equal("Image generation failed: response is null.", exception.Message);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldThrowInvalidOperationException_WhenContentsIsNull()
        {
            // Arrange
            var response = new ImageGenerationResponse(null!);

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GenerateImageAsync("valid prompt"));

            Assert.Equal("Image generation failed: no content returned.", exception.Message);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldThrowInvalidOperationException_WhenContentsIsEmpty()
        {
            // Arrange
            var response = new ImageGenerationResponse(new List<AIContent>());

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GenerateImageAsync("valid prompt"));

            Assert.Equal("Image generation failed: no content returned.", exception.Message);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldThrowInvalidOperationException_WhenNoDataContentExists()
        {
            // Arrange
            var contents = new List<AIContent>
            {
                new TextContent("something went wrong")
            };

            var response = new ImageGenerationResponse(contents);

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GenerateImageAsync("valid prompt"));

            Assert.Equal("Image generation failed: no valid image data found.", exception.Message);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldThrowInvalidOperationException_WhenDataContentHasEmptyBytes()
        {
            // Arrange
            var contents = new List<AIContent>
            {
                new DataContent(Array.Empty<byte>(), "image/png")
            };

            var response = new ImageGenerationResponse(contents);

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GenerateImageAsync("valid prompt"));

            Assert.Equal("Image generation failed: no valid image data found.", exception.Message);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldReturnBase64DataUri_WhenResponseIsValid()
        {
            // Arrange
            var prompt = "A futuristic city at night";
            var contents = new List<AIContent> { new DataContent(FakePngBytes, "image/png") };
            var response = new ImageGenerationResponse(contents);

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = (await _service.GenerateImageAsync(prompt)).ToList();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.StartsWith("data:image/png;base64,", result[0]);

            var base64Part = result[0].Replace("data:image/png;base64,", "");
            var decodedBytes = Convert.FromBase64String(base64Part);
            Assert.Equal(FakePngBytes, decodedBytes);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldReturnMultipleDataUris_WhenMultipleImagesReturned()
        {
            // Arrange
            var prompt = "Abstract geometric shapes";
            var secondImageBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

            var contents = new List<AIContent>
            {
                new DataContent(FakePngBytes, "image/png"),
                new DataContent(secondImageBytes, "image/png")
            };

            var response = new ImageGenerationResponse(contents);

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = (await _service.GenerateImageAsync(prompt)).ToList();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, uri => Assert.StartsWith("data:image/png;base64,", uri));

            var firstDecoded = Convert.FromBase64String(result[0].Replace("data:image/png;base64,", ""));
            var secondDecoded = Convert.FromBase64String(result[1].Replace("data:image/png;base64,", ""));

            Assert.Equal(FakePngBytes, firstDecoded);
            Assert.Equal(secondImageBytes, secondDecoded);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldReturnOnlyValidImages_WhenMixedContentReturned()
        {
            // Arrange
            var prompt = "Watercolor landscape";

            var contents = new List<AIContent>
            {
                new TextContent("ignore this text"),
                new DataContent(Array.Empty<byte>(), "image/png"),   // byte vazio — inválido
                new DataContent(FakePngBytes, "image/png")            // único válido
            };

            var response = new ImageGenerationResponse(contents);

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var result = (await _service.GenerateImageAsync(prompt)).ToList();

            // Assert
            Assert.Single(result);
            Assert.StartsWith("data:image/png;base64,", result[0]);
        }

        [Fact]
        public async Task GenerateImageAsync_ShouldForwardExactPromptToGenerator()
        {
            // Arrange
            var prompt = "Hyper-realistic portrait of a red panda wearing a tuxedo";
            ImageGenerationRequest? capturedRequest = null;

            var contents = new List<AIContent> { new DataContent(FakePngBytes, "image/png") };

            _imageGeneratorMock
                .Setup(s => s.GenerateAsync(
                    It.IsAny<ImageGenerationRequest>(),
                    It.IsAny<ImageGenerationOptions>(),
                    It.IsAny<CancellationToken>()))
                .Callback<ImageGenerationRequest, ImageGenerationOptions, CancellationToken>((req, _, _) =>
                {
                    capturedRequest = req;
                })
                .ReturnsAsync(new ImageGenerationResponse(contents));

            // Act
            await _service.GenerateImageAsync(prompt);

            // Assert
            Assert.NotNull(capturedRequest);
            Assert.Equal(prompt, capturedRequest.Prompt);
        }
    }
}
