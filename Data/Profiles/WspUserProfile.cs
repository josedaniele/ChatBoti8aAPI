using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.WspUser;
using Mapster;

namespace ChatBoti8aAPI.Data.Profiles
{
    public class WspUserProfile
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<WspUserDto, WspUser>.NewConfig()
                .Map(dest => dest.PhoneNumber, src => src.PhoneNumber)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName);
            TypeAdapterConfig<WspUser, WspUserPublicDto>.NewConfig()
                .Map(dest => dest.PhoneNumber, src => src.PhoneNumber)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.LastName, src => src.LastName)
                .Map(dest => dest.EnterpriseId, src => src.EnterpriseId)
                .Map(dest => dest.EnterpriseName, src => src.Enterprise.Name);

        }
    }
}
