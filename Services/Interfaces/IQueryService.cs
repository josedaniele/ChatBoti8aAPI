namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IQueryService
    {
        Task<string> AnswerUserQueryAsync(string WaId, Guid enterpriseId, string question);
    }
}