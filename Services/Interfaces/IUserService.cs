using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<BaseResponse> ValidateUser(string email, string password);
        Task<User?> GetUserByEmail(string email);
        Task<string> GeneratePasswordResetToken(User user);
        Task<User?> ChangePassword(string token, string newPassword);

    }
}
