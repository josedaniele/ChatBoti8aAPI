using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.User;
using ChatBoti8aAPI.Data.Models.UserDto;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using DocumentFormat.OpenXml.Spreadsheet;
using Mapster;
using MapsterMapper;

namespace ChatBoti8aAPI.Services.Implementations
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
        public UserPublicDto GetSuperAdminByEmail(string email)
        {
            try
            {
                User? superAdmin =_context.SuperAdmins.FirstOrDefault(u => u.Email == email);
                
                if (superAdmin == null) return null;

                return _mapper.From(superAdmin).AdaptToType<UserPublicDto>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el administrador con Email {email}: {ex.Message}", ex);
            }
        }
        public List<UserPublicDto> GetAllSuperAdmins()
        {
            return _context.SuperAdmins
                .Where(u => !u.IsDeleted)
                .ProjectToType<UserPublicDto>() 
                .ToList();
        }

        public UserPublicDto CreateSuperAdmin(UserDto userDto)
        {
            string passwordHash = _paswordHasherService.HashPassword(userDto.Password);
            userDto.Password = passwordHash;

            SuperAdmin? userEntity = _mapper.From(userDto).AdaptToType<SuperAdmin>();
            _context.SuperAdmins.Add(userEntity);

            return _mapper.From(userEntity).AdaptToType<UserPublicDto>();
        }
        public UserPublicDto EditSuperAdmin(EditUserDto admin, string emailAdmin)
        {
            SuperAdmin? superAdminToEdit = _context.SuperAdmins.SingleOrDefault(u => u.Email == emailAdmin);
            
            if (superAdminToEdit == null) return null;

            SuperAdmin superAdminEdited = _mapper.From(admin).AdaptTo(superAdminToEdit);
            _context.SuperAdmins.Update(superAdminEdited);

            return _mapper.From(superAdminEdited).AdaptToType<UserPublicDto>();
        }
        public void DeleteSuperAdmin(UserPublicDto superAdminToDelete)
        {
            if (superAdminToDelete == null)
            {
                throw new ArgumentNullException(nameof(superAdminToDelete));
            }
            var adminsToDelete = _context.SuperAdmins
            .Where(u => u.Email == superAdminToDelete.Email);

             _context.SuperAdmins.RemoveRange(adminsToDelete);
        }
        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }
    }
}
