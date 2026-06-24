using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Enterprise;
using Mapster;

namespace ChatBoti8aAPI.Data.Profiles
{
    public static class EnterpriseMappingConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<EnterpriseDto, Enterprise>.NewConfig()
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.TaxIdentifier, src => src.TaxIdentifier)
                .Map(dest => dest.TaxIdentifierType, src => src.TaxIdentifierType)
                .Map(dest => dest.CountryCode, src => src.CountryCode)
                .Map(dest => dest.Address, src => src.Address)
                .Map(dest => dest.Industry, src => src.Industry);
        }
    }
}
