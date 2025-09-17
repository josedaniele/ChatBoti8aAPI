using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IWspUserService
    {
        Task<WspUserPublicDto?> GetUserByPhoneNumber(string phoneNumber);
        Task<WspUserPublicDto> CreateUser(WspUserDto dto, Guid enterpriseId);
        Task DeleteWspUser(WspUserPublicDto wspUserToDelete);
    }
}
