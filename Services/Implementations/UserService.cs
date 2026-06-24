using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models;
using ChatBoti8aAPI.Data.Models.User;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ChatBoti8aAPI.Services.Implementations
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
            BaseResponse response = new BaseResponse();
            User? user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
            if (user == null || !_passwordHasherService.VerifyPassword(password, user.Password))
            {
                response.Result = false;
                response.Message = "Email o contraseña incorrecto";
                return response;
            }

            response.Result = true;
            response.Message = "Inicio de sesion exitoso";
            return response;
        }
        public async Task<UserPublicDto?> GetUserByEmail(string email)
        {
            User? user = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;
            return _mapper.From(user).AdaptToType<UserPublicDto>();
        }
        public async Task<string> GeneratePasswordResetToken(UserPublicDto user)
        {
            User userEntity = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
            var tokenBytes = RandomNumberGenerator.GetBytes(16);
            string token = Convert.ToBase64String(tokenBytes);
            userEntity.TokenRecover = token;
            _context.Users.Update(userEntity);
            await _context.SaveChangesAsync();
            return token;
        }
        public async Task<User?> ChangePassword(string token, string newPassword)
        {
            User? user = await _context.Users.FirstOrDefaultAsync(u => u.TokenRecover == token);
            if (user == null) return null;

            user.Password = _passwordHasherService.HashPassword(newPassword);
            user.TokenRecover = null;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<string?> ValidateToken(string token)
        {
            User? user = _context.Users.FirstOrDefault(u => u.TokenRecover == token);
            if (user == null) return null;
            return user?.TokenRecover;
        }
    }
}
