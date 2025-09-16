using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IAdminService
    {
        public User GetAdminByEmail(string email);
        public Guid GetEnterpriseByEmail(string email);
        List<Admin> GetAllAdmins();
        Admin CreateAdmin(AdminDto userDto);
        Admin EditAdmin(EditUserDto adminEdited, string emailClient);

        void DeleteAdmin(Admin adminToDelete);
        Task<bool> SaveChangesAsync();
    }
}
