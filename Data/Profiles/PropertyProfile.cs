using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Property;
using Mapster;

namespace ChatBoti8aAPI.Data.Profiles
{
    public class PropertyProfile
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Property, PropertyPublicDto>.NewConfig()
                .Map(dest => dest.Address, src => src.Address)
                .Map(dest => dest.TgiAccountNumber, src => src.TgiAccountNumber)
                .Map(dest => dest.TgiManagementCode, src => src.TgiManagementCode)
                .Map(dest => dest.WspUserId, src => src.WspUserId)
                .Map(dest => dest.WspUserId, src => src.WspUserId)
                .Map(dest => dest.WspUserName, src => src.WspUser != null ? src.WspUser.Name : null)
                .Map(dest => dest.WspUserLastName, src => src.WspUser != null ? src.WspUser.LastName : null)
                .Map(dest => dest.WspUserPhoneNumber, src => src.WspUser != null ? src.WspUser.PhoneNumber : null);
        }
    }
}
