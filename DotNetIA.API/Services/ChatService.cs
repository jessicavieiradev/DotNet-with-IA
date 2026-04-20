using DotNetIA.API.Settings;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace DotNetIA.API.Services
{
    public class ChatService
    {
        private readonly IChatClient _client;
        private readonly IOptions<AISettings> _options;

        public ChatService(IChatClient client, IOptions<AISettings> options)
        {
            _client = client;
            _options = options;
        }

        public async Task<string> AskSimpleQuestionAsync(string prompt)
        {
            if(string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt cannot be null or empty.", nameof(prompt));
            var response = await _client.GetResponseAsync(prompt);

            return string.IsNullOrWhiteSpace(response.Text)
                ? "No response."
                : response.Text;
        }

        public async Task<string> AskWithSystemPromptAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                throw new ArgumentException("Prompt cannot be null or empty.", nameof(prompt));
            var systemMessage = "Provide concise answers strictly limited to the information requested. Do not include conversational fillers, closing remarks, offers for further assistance, or suggestions for additional topics. End the response immediately after providing the requested data. Prohibited phrases include: 'Let me know if...', 'I can also explain...', 'Would you like to...', or any variation of follow-up engagement.";
            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, systemMessage),
                new(ChatRole.User,prompt)
            };
            var chatOptions = new ChatOptions
            {
                Temperature = _options.Value.Temperature,
                MaxOutputTokens = _options.Value.MaxOutputTokens
            };

            var response = await _client.GetResponseAsync(messages, chatOptions);
            return string.IsNullOrWhiteSpace(response.Text)
                ? "No response."
                : response.Text;
        }
    }
}
