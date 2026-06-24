using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.User;
using ChatBoti8aAPI.Data.Models.UserDto;
using Mapster;

namespace ChatBoti8aAPI.Data.Profiles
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
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName);
            TypeAdapterConfig<SuperAdmin, UserPublicDto>.NewConfig()
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName)
                .Map(dest => dest.UserType, src => src.UserType)
                .IgnoreNonMapped(true);
        }
    }
}
