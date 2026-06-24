using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Enterprise;
using System.Runtime.CompilerServices;

namespace ChatBoti8aAPI.Services.Interfaces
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
