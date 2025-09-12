using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.DBContext;
using ChatBotAcaciaAPI.Services.Interfaces;
using MapsterMapper;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class SuperAdminService : ISuperAdminService
    {
        private readonly SystemContext _context;
        private readonly IPasswordService _paswordHasherService;
        private readonly IMapper _mapper;
        public SuperAdminService(SystemContext context, IMapper mapper, IPasswordService paswordHasherService)
        {
            _context = context;
            _mapper = mapper;
            _paswordHasherService = paswordHasherService;
        }
        public User GetSuperAdminByEmail(string email)
        {
            try
            {
                return _context.SuperAdmins.FirstOrDefault(u => u.Email == email);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el administrador con Email {email}: {ex.Message}", ex);
            }
        }
        public List<SuperAdmin> GetAllSuperAdmins()
        {
            return _context.SuperAdmins.Where(u => u.IsDeleted == false).ToList();
        }

        public SuperAdmin CreateSuperAdmin(UserDto userDto)
        {
            string passwordHash = _paswordHasherService.HashPassword(userDto.Password);
            userDto.Password = passwordHash;
            SuperAdmin? userEntity = _mapper.From(userDto).AdaptToType<SuperAdmin>();
            _context.SuperAdmins.Add(userEntity);
            return userEntity;
        }
        public SuperAdmin EditSuperAdmin(EditUserDto admin, string emailAdmin)
        {
            SuperAdmin superAdminToEdit = _context.SuperAdmins.SingleOrDefault(u => u.Email == emailAdmin);
            if (superAdminToEdit == null)
            {
                return null;
            }
            SuperAdmin superAdminEdited = _mapper.From(admin).AdaptTo(superAdminToEdit);
            _context.SuperAdmins.Update(superAdminEdited);
            return superAdminEdited;
        }
        public void DeleteSuperAdmin(SuperAdmin superAdminToDelete)
        {
            if (superAdminToDelete == null)
            {
                throw new ArgumentNullException(nameof(superAdminToDelete));
            }
            _context.Remove(superAdminToDelete);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }
    }
}
