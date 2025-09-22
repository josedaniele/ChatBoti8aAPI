using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.DBContext;
using ChatBotAcaciaAPI.Services.Interfaces;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class UserService:IUserService
    {
        private readonly SystemContext _context;
        private readonly IPasswordService _passwordHasherService;
        private readonly IMapper _mapper;

        public UserService(SystemContext context, IPasswordService passwordHasherService, IMapper mapper)
        {
            _context = context;
            _passwordHasherService = passwordHasherService;
            _mapper = mapper;
        }
        public async Task<BaseResponse> ValidateUser(string email, string password)
        {
            var response = new BaseResponse();
            User? user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
            if (user == null || !_passwordHasherService.VerifyPassword(password, user.Password))
            {
                response.Result = false;
                response.Message = "Wrong Email or Password";
                return response;
            }

            response.Result = true;
            response.Message = "Login successful";
            return response;
        }
        public async Task<UserPublicDto?> GetUserByEmail(string email)
        {
            User? user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;
            return _mapper.From(user).AdaptToType<UserPublicDto>();
        }
        public async Task<string> GeneratePasswordResetToken(User user)
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(16);
            string token = Convert.ToBase64String(tokenBytes);
            user.TokenRecover = token;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return token;
        }
        public async Task<User?> ChangePassword(string token, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.TokenRecover == token);
            if (user == null) return null;

            user.Password = _passwordHasherService.HashPassword(newPassword);
            user.TokenRecover = null;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
