using ChatBotAcaciaAPI.Data.Entities;
using ChatBotAcaciaAPI.Data.Models;
using ChatBotAcaciaAPI.Services.Implementations;
using ChatBotAcaciaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotAcaciaAPI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    [ApiController]
    [Route("api/[controller]")]
    public class EnterpriseController : ControllerBase
    {
        private readonly IEnterpriseService _enterpriseService;

        public EnterpriseController(IEnterpriseService enterpriseService)
        {
            _enterpriseService = enterpriseService;
        }

        [HttpGet("{taxID}", Name = nameof(GetEnterpriseByTaxID))]
        public async Task<IActionResult> GetEnterpriseByTaxID(string taxID)
        {
            try
            {
                Enterprise enterprise = await _enterpriseService.GetEnterpriseByTaxID(taxID);
                if (enterprise == null)
                {
                    return NotFound("Empresa no encontrada");
                }
                return Ok(enterprise);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener la empresa por su ID: " + ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateEnterprise([FromBody] EnterpriseDto enterpriseDto)
        {
            if (enterpriseDto == null)
            {
                return BadRequest("La solicitud no puede ser nula");
            }
            Enterprise enterpriseInUse = await _enterpriseService.GetEnterpriseByTaxID(enterpriseDto.TaxIdentifier);
            if (enterpriseInUse != null)
            {
                return Conflict("Este cuit ya esta en uso");
            }
            Enterprise createdEnterprise = await _enterpriseService.CreateEnterprise(enterpriseDto);
            return CreatedAtRoute(nameof(GetEnterpriseByTaxID), new { taxID = enterpriseDto.TaxIdentifier }, createdEnterprise);
        }
    }
}
