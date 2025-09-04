namespace ChatBotBahiaAPI.Services.Interfaces
{
    public interface IQueryService
    {
        Task<string> AnswerUserQueryAsync(string question);
    }
}