namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IQueryService
    {
        Task<string> AnswerUserQueryAsync(string WaId, Guid enterpriseId, string question);
    }
}