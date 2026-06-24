using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Property;
using ChatBoti8aAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class PropertyController : ControllerBase
{
    private readonly IPropertyService _service;
    private readonly IAdminService _adminService;

    public PropertyController(IPropertyService service, IAdminService adminService)
    {
        _service = service;
        _adminService = adminService;
    }
    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> GetAllProperties()
    {
        var properties = await _service.GetAllPropertiesAsync();
        return Ok(properties);
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("by-enterprise")]
    public async Task<IActionResult> GetAllPropertiesByEnterpriseId()
    {
        var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        string? email = emailClaim?.Value;
        if (email == null) return Unauthorized("No se pudo obtener el email del administrador.");
        Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);
        var properties = await _service.GetAllPropertiesByEnterpriseIdAsync(enterpriseId);
        return Ok(properties);
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPropertyById(Guid id)
    {
        var property = await _service.GetPropertyByIdAsync(id);
        if (property == null) return NotFound();

        return Ok(property);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateProperty([FromBody] PropertyDto propertyDto)
    {
        try
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            string? email = emailClaim?.Value;
            if (email == null) return Unauthorized("No se pudo obtener el email del administrador.");
            Guid enterpriseId = _adminService.GetEnterpriseByEmail(email);

            Property propertyCreated = await _service.CreatePropertyAsync(propertyDto, enterpriseId);

            return CreatedAtAction(nameof(GetPropertyById), new { id = propertyCreated.Id }, propertyCreated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> UpdateProperty([FromBody] EditPropertyDto editedProperty)
    {
        try
        {
            Property propertyUpdated = await _service.UpdatePropertyAsync(editedProperty);
            if (propertyUpdated == null) return NotFound();

            return Ok(propertyUpdated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteProperty([FromBody] Guid id)
    {
        try
        {
            Property property = await _service.GetPropertyByIdAsync(id);

            await _service.DeletePropertyAsync(property.Id);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }

    }
}
