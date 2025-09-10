using ChatBotAcaciaAPI.Services.Interfaces;
using OpenAI.Chat;




namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class AIService : IAIService
    {
        private readonly ChatClient _chatClient;
        private readonly List<ChatMessage> _conversationHistory = new();
        private readonly int _maxHistoryMessages = 10;

        public AIService(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        public async Task<string> GetResponseAsync(string userMessage)
        {   
            _conversationHistory.Add(new UserChatMessage(userMessage));
            if (_conversationHistory.Count > _maxHistoryMessages)
                _conversationHistory.RemoveAt(0);

            ChatCompletion completion = await _chatClient.CompleteChatAsync(_conversationHistory.ToArray());
            var botMessage = completion.Content.FirstOrDefault()?.Text ?? "No response"; ;

            if (botMessage != null)
                _conversationHistory.Add(new AssistantChatMessage(botMessage));

            return botMessage;


        }
    }
}