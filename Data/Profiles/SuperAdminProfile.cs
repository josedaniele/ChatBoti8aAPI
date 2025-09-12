using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using Mapster;

namespace ChatBotAcaciaAPI.Data.Profiles
{
    public class SuperAdminProfile
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<UserDto, SuperAdmin>.NewConfig()
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName)
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Password, src => src.Password);
            TypeAdapterConfig<EditUserDto, SuperAdmin>.NewConfig()
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName);
        }
    }
}
