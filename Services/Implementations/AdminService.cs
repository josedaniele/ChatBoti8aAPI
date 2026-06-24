using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Admin;
using ChatBoti8aAPI.Data.Models.User;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace ChatBoti8aAPI.Services.Implementations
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
        public AdminPublicDto GetAdminByEmail(string email)
        {
            try
            {
                Admin? admin= _context.Admins
                        .Include(u => u.Enterprise)
                        .FirstOrDefault(u => u.Email == email);

                if (admin == null) return null;

                return _mapper.From(admin).AdaptToType<AdminPublicDto>();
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
                Admin? admin = _context.Admins.FirstOrDefault(u => u.Email == email);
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
        public List<AdminPublicDto> GetAllAdmins()
        {
            return _context.Admins
                .Where(u => u.IsDeleted == false)
                .ProjectToType<AdminPublicDto>()
                .ToList();
        }

        public AdminPublicDto CreateAdmin(AdminDto userDto)
        {
            string passwordHash = _paswordHasherService.HashPassword(userDto.Password);
            userDto.Password = passwordHash;

            Admin? userEntity = _mapper.From(userDto).AdaptToType<Admin>();

            _context.Admins.Add(userEntity);

            return _mapper.From(userEntity).AdaptToType<AdminPublicDto>();
        }
        public AdminPublicDto EditAdmin(EditUserDto admin, string emailAdmin)
        {
            Admin? adminToEdit = _context.Admins.SingleOrDefault(u => u.Email == emailAdmin);

            if (adminToEdit == null) return null;

            Admin adminEdited = _mapper.From(admin).AdaptTo(adminToEdit);
            _context.Admins.Update(adminEdited);
            return _mapper.From(adminEdited).AdaptToType<AdminPublicDto>();
        }
        public void DeleteAdmin(AdminPublicDto adminToDelete)
        {
            if (adminToDelete == null)
            {
                throw new ArgumentNullException(nameof(adminToDelete));
            }
            var adminsToDelete = _context.Admins
            .FirstOrDefault(u => u.Email == adminToDelete.Email);

            _context.Admins.Remove(adminsToDelete);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }
    }
}
