using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Enterprise;
using ChatBoti8aAPI.DBContext;
using ChatBoti8aAPI.Services.Interfaces;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace ChatBoti8aAPI.Services.Implementations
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
        public async Task<Guid> GetEnterpriseById(Guid id)
        {
            Enterprise? enterprise = await _context.Enterprises.FirstOrDefaultAsync(e => e.Id == id);
            if (enterprise == null)
            {
                throw new KeyNotFoundException($"No se encontró la empresa con ID {id}");
            }
            return enterprise.Id;
        }

        public async Task<List<Enterprise>> GetAllEnterprises()
        {
            try
            {
                return await _context.Enterprises.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las empresas: {ex.Message}", ex);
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

        public async Task<Enterprise> EditEnterprise(EnterpriseDto enterpriseDto, Enterprise enterpriseToEdit)
        {
            try
            {
                Enterprise enterpriseEdited = _mapper.From(enterpriseDto).AdaptTo(enterpriseToEdit);
                _context.Enterprises.Update(enterpriseEdited);
                await _context.SaveChangesAsync();

                return enterpriseEdited;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al editar la empresa {enterpriseToEdit.Name}: {ex.Message}", ex);
            }
        }
        public async Task DeleteEnterprise(Guid enterpriseId)
        {
            try
            {
                Enterprise enterpriseToDelete = await _context.Enterprises.FirstOrDefaultAsync(e => e.Id == enterpriseId);
                await _qdrantService.DeleteCollectionAsync(enterpriseToDelete.Id);
                _context.Enterprises.Remove(enterpriseToDelete);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar la empresa con ID {enterpriseId}: {ex.Message}", ex);
            }
        }
    }
}
