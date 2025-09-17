using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IAdminService
    {
        public AdminPublicDto GetAdminByEmail(string email);
        public Guid GetEnterpriseByEmail(string email);
        List<AdminPublicDto> GetAllAdmins();
        AdminPublicDto CreateAdmin(AdminDto userDto);
        AdminPublicDto EditAdmin(EditUserDto adminEdited, string emailClient);

        void DeleteAdmin(AdminPublicDto adminToDelete);
        Task<bool> SaveChangesAsync();
    }
}
