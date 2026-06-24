using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Data.Models.User;

namespace ChatBoti8aAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<BaseResponse> ValidateUser(string email, string password);
        Task<UserPublicDto?> GetUserByEmail(string email);
        Task<string> GeneratePasswordResetToken(UserPublicDto user);
        Task<string> ValidateToken(string token);
        Task<User?> ChangePassword(string token, string newPassword);
    }
}
