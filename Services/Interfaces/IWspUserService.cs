using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IWspUserService
    {
        Task<WspUserPublicDto?> GetUserByPhoneNumber(string phoneNumber);
        Task<List<WspUserPublicDto>> GetAllUsers();
        Task<List<WspUserPublicDto>> GetAllUsersByEnterprise(Guid userId);
        Task<WspUserPublicDto> CreateUser(WspUserDto dto, Guid enterpriseId);
        Task<WspUserPublicDto?> EditWspUser(WspUserDto dto);
        Task DeleteWspUser(string phoneNumber);
    }
}
