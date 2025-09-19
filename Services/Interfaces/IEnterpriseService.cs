using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using System.Runtime.CompilerServices;

namespace ChatBotAcaciaAPI.Services.Interfaces
{
    public interface IEnterpriseService
    {
        Task<Enterprise> GetEnterpriseByTaxID(string taxID);
        Task<Guid> GetEnterpriseById(Guid id);
        Task<List<Enterprise>> GetAllEnterprises();
        Task<Enterprise> CreateEnterprise(EnterpriseDto enterpriseDto);
        Task<Enterprise> EditEnterprise(EnterpriseDto enterpriseDto, Enterprise enterpriseToEdit);
        Task DeleteEnterprise(Guid enterpriseId);
    }
}
