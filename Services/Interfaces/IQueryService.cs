using ChatBoti8aAPI.Data.Models.WspUser;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IQueryService
    {
        Task<string> AnswerUserQueryAsync( WspUserPublicDto user, string question);
    }
}