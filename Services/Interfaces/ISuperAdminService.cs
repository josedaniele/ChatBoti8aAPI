using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.User;
using ChatBoti8aAPI.Data.Models.UserDto;

namespace ChatBoti8aAPI.Services.Interfaces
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
