using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IEnterpriseService
    {
        Task<Enterprise> CreateEnterprise(EnterpriseDto enterpriseDto);
        Task<Enterprise> GetEnterpriseByTaxID(string taxID);

        Task<Guid?> GetEnterpriseById(Guid id);
    }
}
