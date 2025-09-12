using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IWspUserService
    {
        Task<WspUser?> GetUserByPhoneNumber(string phoneNumber);
        Task<WspUser> CreateUser(WspUserDto dto);
        Task DeleteWspUser(WspUser wspUserToDelete);
    }
}
