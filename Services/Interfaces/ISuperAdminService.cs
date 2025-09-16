using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface ISuperAdminService
    {
        public UserPublicDto GetSuperAdminByEmail(string email);
        List<UserPublicDto> GetAllSuperAdmins();
        UserPublicDto CreateSuperAdmin(UserDto userDto);
        UserPublicDto EditSuperAdmin(EditUserDto superAdminEdited, string emailClient);

        void DeleteSuperAdmin(UserPublicDto superAdminToDelete);
        Task<bool> SaveChangesAsync();
    }
}
