using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using Mapster;


namespace ChatBotAcaciaAPI.Data.Profiles
{
    public static class AdminMappingConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<AdminDto, Admin>.NewConfig()
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName)
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Password, src => src.Password)
                .Map(dest => dest.EnterpriseId, src => src.EnterpriseId);

            TypeAdapterConfig<EditUserDto, Admin>.NewConfig()
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName);
        }
    }
}