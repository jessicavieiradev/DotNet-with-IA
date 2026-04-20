using Microsoft.Extensions.AI;
using OpenAI.Chat;
using OpenAI.Images;

namespace DotNetIA.API.Extentions
{
    public static class AiExtentions
    {
        public static WebApplicationBuilder AddAI(this WebApplicationBuilder builder)
        {
            var apiKey = builder.Configuration["OpenAI:ApiKey"]
                 ?? builder.Configuration["OpenAI__ApiKey"];
            var chatModel = builder.Configuration["OpenAI:ChatModel"] ?? "gpt-5.4-mini";
            var imageModel = builder.Configuration["OpenAI:ImageModel"] ?? "gpt-image-1-mini";

            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("OpenAI API key is not set.");

            builder.Services.AddSingleton<IChatClient>(sp =>
            {
                var client = new ChatClient(chatModel, apiKey);
                return client.AsIChatClient();
            });
            builder.Services.AddSingleton<IImageGenerator>(sp =>
            {
                var client = new ImageClient(imageModel, apiKey);
                return client.AsIImageGenerator();
            });

            return builder;
        }
    }   
}
