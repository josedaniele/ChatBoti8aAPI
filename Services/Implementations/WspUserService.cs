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
        public async Task<WspUser?> GetUserByPhoneNumber(string phoneNumber)
        {
            return await _context.WspUsers
                .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        }
        public async Task<WspUser> CreateUser(WspUserDto userDto)
        {
            WspUser? userEntity = _mapper.From(userDto).AdaptToType<WspUser>();
            _context.WspUsers.Add(userEntity);
            await _context.SaveChangesAsync();
            return userEntity;
        }
        public async Task DeleteWspUser(WspUser wspUserToDelete)
        {
            if (wspUserToDelete == null)
            {
                throw new ArgumentNullException(nameof(wspUserToDelete));
            }
            _context.Remove(wspUserToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
