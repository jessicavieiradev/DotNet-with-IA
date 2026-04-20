using DotNetIA.API.Settings;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace DotNetIA.API.Services
{
    public class RecipeService
    {
        private readonly IChatClient _client;
        private readonly IOptions<AISettings> _options;

        public RecipeService(IChatClient client, IOptions<AISettings> options)
        {
            _client = client;
            _options = options;
        }

        public async Task<string> GenerateRecipe(
            string ingredients,
            string cuisine,
            string dietaryRestrictions
        )
        {
            var systemMessage = "You are a professional chef who creates simple, creative, and concise recipes.";

            var userMessage = $"""
                I want to create a recipe using the following ingredients: {ingredients}.
                Cuisine preference: {cuisine}.
                Dietary restrictions: {dietaryRestrictions}.

                RULES:
                - Keep the entire response under 450 tokens
                - Use a maximum of 6 main ingredients
                - If more ingredients are provided, select the most relevant ones
                - Briefly mention if some ingredients were not used
                - Keep the recipe simple and practical
                - Use short and clear sentences

                FORMAT:
                Title: (short and creative)

                Ingredients:
                - (max 6 items)

                Instructions:
                1. (max 5 steps, concise)

                Optional Tip: (1 short tip)
                """;

            IEnumerable<Microsoft.Extensions.AI.ChatMessage> messages = new List<Microsoft.Extensions.AI.ChatMessage>
            {
                new(ChatRole.System, systemMessage),
                new(ChatRole.User,userMessage)
            };
            var chatOptions = new ChatOptions
            {
                Temperature = _options.Value.Temperature,
                MaxOutputTokens = _options.Value.MaxOutputTokens
            };

            var response = await _client.GetResponseAsync(messages, chatOptions);

            return string.IsNullOrWhiteSpace(response.Text) ? "No recipe generated." : response.Text;
        }
    }
}