using Microsoft.Extensions.AI;
using System.Drawing;

namespace DotNetIA.API.Services
{
    public class ImageService
    {
        private readonly IImageGenerator _generator;

        public ImageService(IImageGenerator generator)
        {
            _generator = generator;
        }

        public async Task<IEnumerable<string>> GenerateImageAsync(
            string prompt
        )
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt cannot be null or empty.", nameof(prompt));
            var options = new Microsoft.Extensions.AI.ImageGenerationOptions
            {
                ImageSize = new Size(1024, 1024),
                MediaType = "image/png"
            };

            var request = new ImageGenerationRequest(prompt);
            var response = await _generator.GenerateAsync(request, options);

            if (response == null)
                throw new InvalidOperationException("Image generation failed: response is null.");

            if (response.Contents == null || !response.Contents.Any())
                throw new InvalidOperationException("Image generation failed: no content returned.");

            var images = response.Contents
                .OfType<DataContent>()
                .Where(c => c?.Data != null && c.Data.Length > 0)
                .Select(content =>
                    $"data:image/png;base64,{Convert.ToBase64String(content.Data.ToArray())}"
                )
                .ToList();

            if (!images.Any())
                throw new InvalidOperationException("Image generation failed: no valid image data found.");

            return images;
        }
    }
}