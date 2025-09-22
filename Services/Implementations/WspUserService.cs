using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.DBContext;
using ChatBotAcaciaAPI.Services.Interfaces;
using DocumentFormat.OpenXml.Spreadsheet;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class WspUserService:IWspUserService
    {
        private readonly SystemContext _context;
        private readonly IMapper _mapper;
        public WspUserService(SystemContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<WspUserPublicDto?> GetUserByPhoneNumber(string phoneNumber)
        {
            WspUser? wspUser = await _context.WspUsers
                .Include(u=>u.Enterprise)
                .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
            
            if (wspUser == null) return null;

            return _mapper.From(wspUser).AdaptToType<WspUserPublicDto>();
        }
        public async Task<List<WspUserPublicDto>> GetAllUsers()
        {
            try
            {
                List<WspUser> wspUsers = await _context.WspUsers
                    .Include(u => u.Enterprise)
                    .ToListAsync();
                return _mapper.From(wspUsers).AdaptToType<List<WspUserPublicDto>>();
            }
            catch(Exception ex)
            {
                throw new Exception($"Error al obtener los usuarios: {ex.Message}", ex);
            }
        }
        public async Task<List<WspUserPublicDto>> GetAllUsersByEnterprise(Guid enterpriseId)
        {
            try
            {
                List<WspUser> wspUsers = await _context.WspUsers
                    .Where(u => u.EnterpriseId == enterpriseId)
                    .Include(u => u.Enterprise)
                    .ToListAsync();
                return _mapper.From(wspUsers).AdaptToType<List<WspUserPublicDto>>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los usuarios: {ex.Message}", ex);
            }
        }
        public async Task<WspUserPublicDto> CreateUser(WspUserDto userDto, Guid enterpriseId)
        {
            WspUser? userEntity = _mapper.From(userDto).AdaptToType<WspUser>();
            userEntity.EnterpriseId = enterpriseId;

            _context.WspUsers.Add(userEntity);

            await _context.SaveChangesAsync();
            return _mapper.From(userEntity).AdaptToType<WspUserPublicDto>();
        }
        public async Task<WspUserPublicDto?> EditWspUser(WspUserDto wspUserDto)
        {
            WspUser? wspUserToEdit = _context.WspUsers.SingleOrDefault(u => u.PhoneNumber == wspUserDto.PhoneNumber );

            if (wspUserToEdit == null) return null;

            WspUser wspUserEdited = _mapper.From(wspUserDto).AdaptTo(wspUserToEdit);
            _context.WspUsers.Update(wspUserEdited);
            await _context.SaveChangesAsync();
            return _mapper.From(wspUserEdited).AdaptToType<WspUserPublicDto>();
        }
        public async Task DeleteWspUser(string phoneNumber)
        {
            WspUser wspUserToDelete = _context.WspUsers
                .FirstOrDefault(u => u.PhoneNumber == phoneNumber);

            _context.Remove(wspUserToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
