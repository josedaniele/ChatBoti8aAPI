using ChatBoti8aAPI.Services.Interfaces;
using OpenAI.Chat;
using System.Collections.Concurrent;




namespace ChatBoti8aAPI.Services.Implementations
{
    public class AIService : IAIService
    {
        private readonly ChatClient _chatClient;
        private readonly int _maxHistoryMessages = 5;
        private readonly ConcurrentDictionary<string, List<ChatMessage>> _userHistories = new();

        public AIService(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }

        public async Task<string> GetResponseAsync(string AccountSid, string userMessage, string systemInstructions)
        {
            var history = _userHistories.GetOrAdd(AccountSid, _ => new List<ChatMessage>());
            
            history.Add(new UserChatMessage(userMessage));
            
            if (history.Count > _maxHistoryMessages)
            {
                history.RemoveAt(0);
            }
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(systemInstructions)
            };
            messages.AddRange(history.ToArray());

            ChatCompletion completion = await _chatClient.CompleteChatAsync(messages.ToArray());
            var botMessage = completion.Content.FirstOrDefault()?.Text ?? "No response"; ;

            history.Add(new AssistantChatMessage(botMessage));

            return botMessage;


        }
    }
}