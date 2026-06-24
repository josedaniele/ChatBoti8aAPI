using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Admin;
using ChatBoti8aAPI.Data.Models.User;

namespace ChatBoti8aAPI.Services.Interfaces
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
