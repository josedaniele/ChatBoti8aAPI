using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.DBContext;
using ChatBotAcaciaAPI.Services.Interfaces;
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
        public async Task<WspUserPublicDto> CreateUser(WspUserDto userDto, Guid enterpriseId)
        {
            WspUser? userEntity = _mapper.From(userDto).AdaptToType<WspUser>();
            userEntity.EnterpriseId = enterpriseId;

            _context.WspUsers.Add(userEntity);

            await _context.SaveChangesAsync();
            return _mapper.From(userEntity).AdaptToType<WspUserPublicDto>();
        }
        public async Task DeleteWspUser(WspUserPublicDto wspUserToDelete)
        {
            if (wspUserToDelete == null)
            {
                throw new ArgumentNullException(nameof(wspUserToDelete));
            }
            var wspUsersToDelete = _context.WspUsers
                .Where(u => u.PhoneNumber == wspUserToDelete.PhoneNumber);

            _context.Remove(wspUserToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
