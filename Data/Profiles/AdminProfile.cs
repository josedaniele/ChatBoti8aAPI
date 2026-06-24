using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Admin;
using ChatBoti8aAPI.Data.Models.User;
using Mapster;


namespace ChatBoti8aAPI.Data.Profiles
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
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName);

            TypeAdapterConfig<Admin, AdminPublicDto>.NewConfig()
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName)
                .Map(dest => dest.UserType, src => src.UserType)
                .Map(dest => dest.EnterpriseName, src => src.Enterprise.Name);
        }
    }
}