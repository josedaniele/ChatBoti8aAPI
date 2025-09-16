using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.DBContext;
using ChatBotAcaciaAPI.Services.Interfaces;
using MapsterMapper;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly SystemContext _context;
        private readonly IPasswordService _paswordHasherService;
        private readonly IMapper _mapper;
        public AdminService(SystemContext context, IMapper mapper, IPasswordService paswordHasherService)
        {
            _context = context;
            _mapper = mapper;
            _paswordHasherService = paswordHasherService;
        }
        public User GetAdminByEmail(string email)
        {
            try
            {
                return _context.Admins.FirstOrDefault(u => u.Email == email);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el administrador con Email {email}: {ex.Message}", ex);
            }
        }
        public Guid GetEnterpriseByEmail(string email)
        {
            try
            {
                var admin = _context.Admins.FirstOrDefault(u => u.Email == email);
                if (admin == null)
                {
                    throw new Exception($"No se encontró un administrador con el email {email}");
                }
                return admin.EnterpriseId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la empresa del administrador con Email {email}: {ex.Message}", ex);
            }
        }
        public List<Admin> GetAllAdmins()
        {
            return _context.Admins.Where(u => u.IsDeleted == false).ToList();
        }

        public Admin CreateAdmin(AdminDto userDto)
        {
            string passwordHash = _paswordHasherService.HashPassword(userDto.Password);
            userDto.Password = passwordHash;
            Admin? userEntity = _mapper.From(userDto).AdaptToType<Admin>();
            _context.Admins.Add(userEntity);
            return userEntity;
        }
        public Admin EditAdmin(EditUserDto admin, string emailAdmin)
        {
            Admin adminToEdit = _context.Admins.SingleOrDefault(u => u.Email == emailAdmin);
            if (adminToEdit == null)
            {
                return null;
            }
            Admin adminEdited = _mapper.From(admin).AdaptTo(adminToEdit);
            _context.Admins.Update(adminEdited);
            return adminEdited;
        }
        public void DeleteAdmin(Admin adminToDelete)
        {
            if (adminToDelete == null)
            {
                throw new ArgumentNullException(nameof(adminToDelete));
            }
            _context.Remove(adminToDelete);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }
    }
}
