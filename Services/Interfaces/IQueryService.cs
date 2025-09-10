namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IQueryService
    {
        Task<string> AnswerUserQueryAsync(string AccountSid, string question);
    }
}