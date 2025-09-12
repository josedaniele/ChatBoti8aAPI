using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface ISuperAdminService
    {
        public User GetSuperAdminByEmail(string email);
        List<SuperAdmin> GetAllSuperAdmins();
        SuperAdmin CreateSuperAdmin(UserDto userDto);
        SuperAdmin EditSuperAdmin(EditUserDto superAdminEdited, string emailClient);

        void DeleteSuperAdmin(SuperAdmin superAdminToDelete);
        Task<bool> SaveChangesAsync();
    }
}
