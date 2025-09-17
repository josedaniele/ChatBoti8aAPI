using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.DBContext;
using ChatBotAcaciaAPI.Services.Interfaces;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace ChatBotAcaciaAPI.Services.Implementations
{
    public class EnterpriseService:IEnterpriseService
    {
        private readonly IMapper _mapper;
        private readonly SystemContext _context;
        private readonly IQdrantService _qdrantService;
        public EnterpriseService(SystemContext context, IMapper mapper, IQdrantService qdrantService)
        {
            _context = context;
            _mapper = mapper;
            _qdrantService = qdrantService;
        }

        public async Task<Enterprise> GetEnterpriseByTaxID(string taxID)
        {
            try
            {
                return await _context.Enterprises.FirstOrDefaultAsync(e => e.TaxIdentifier == taxID);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la empresa con CUIT {taxID}: {ex.Message}", ex);
            }
        }
        public async Task<Guid?> GetEnterpriseById(Guid id)
        {
            try
            {
                Enterprise? enterprise = await _context.Enterprises.FirstOrDefaultAsync(e => e.Id == id);
                if (enterprise == null) return null; 
                return enterprise.Id;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la empresa con ID {id}: {ex.Message}", ex);
            }
        }
        public async Task<Enterprise> CreateEnterprise(EnterpriseDto enterpriseDto)
        {
            Enterprise? enterprise = _mapper.From(enterpriseDto).AdaptToType<Enterprise>();
            _context.Enterprises.Add(enterprise);
            await _qdrantService.CreateCollectionAsync(enterprise.Id, 3072);
            await _context.SaveChangesAsync();
            return enterprise;
        }
    }
}
