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

        [HttpGet]
        public async Task<IActionResult> GetAllEnterprises()
        {
            try
            {
                List<Enterprise> enterprises = await _enterpriseService.GetAllEnterprises();
                return Ok(enterprises);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener las empresas: " + ex.Message);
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

        [HttpPut]
        public async Task<IActionResult> EditEnterprise([FromBody] EnterpriseDto enterpriseDto)
        {
            if (enterpriseDto == null)
            {
                return BadRequest("La solicitud no puede ser nula");
            }
            try
            {
                Enterprise enterpriseToEdit = await _enterpriseService.GetEnterpriseByTaxID(enterpriseDto.TaxIdentifier);
                if (enterpriseToEdit == null) 
                {
                    return NotFound("Empresa no encontrada");
                }
                Enterprise updatedEnterprise = await _enterpriseService.EditEnterprise(enterpriseDto, enterpriseToEdit);
                return Ok(updatedEnterprise);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al actualizar la empresa: " + ex.Message);
            }
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteEnterprise(Guid id)
        {
            try
            {
                Guid EnterpiseId = await _enterpriseService.GetEnterpriseById(id);
                
                await _enterpriseService.DeleteEnterprise(EnterpiseId);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
