using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Property;
using ChatBoti8aAPI.DBContext;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

public class PropertyService: IPropertyService 
{
    private readonly SystemContext _context;
    private readonly IMapper _mapper;

    public PropertyService(SystemContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PropertyPublicDto>> GetAllPropertiesAsync()
    {
        try
        {
            List<Property> properties = await _context.Properties.Include(p => p.WspUser).ToListAsync();
            if (properties == null) return null;

            return _mapper.From(properties).AdaptToType<List<PropertyPublicDto>>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al obtener los inmuebles: {ex.Message}", ex);
        }
    }
    public async Task<IEnumerable<PropertyPublicDto>> GetAllPropertiesByEnterpriseIdAsync(Guid enterpriseId)
    {
        try
        {
            List<Property> properties = await _context.Properties
                .Where(u => u.EnterpriseId == enterpriseId)
                .Include(p => p.WspUser)
                .ToListAsync();
            if (properties == null) return null;

            return _mapper.From(properties).AdaptToType<List<PropertyPublicDto>>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al obtener los inmuebles: {ex.Message}", ex);
        }
    }

    public async Task<Property?> GetPropertyByIdAsync(Guid id)
    {
        try
        {
            Property? property = await _context.Properties.Include(p => p.WspUser).FirstOrDefaultAsync(p => p.Id == id);
            if (property == null)
            {
                throw new KeyNotFoundException($"No se encontró el inmueble con ID {id}");
            }
            return property;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al obtener el inmueble con {id}: {ex.Message}", ex);
        }
    }

    public async Task<Property> CreatePropertyAsync(PropertyDto propertyDto, Guid enterpriseId)
    {
        if (propertyDto.WspUserId != null)
        {
            bool wspUserExists = await _context.WspUsers
                .AnyAsync(u => u.Id == propertyDto.WspUserId);

            if (!wspUserExists)
                throw new KeyNotFoundException("El usuario de WhatsApp no existe.");
        }

        Property property = propertyDto.Adapt<Property>();
        property.EnterpriseId = enterpriseId;

        _context.Properties.Add(property);
        await _context.SaveChangesAsync();

        return property;
    }

    public async Task<Property?> UpdatePropertyAsync(EditPropertyDto editedProperty)
    {
        Property property = await _context.Properties.FindAsync(editedProperty.Id);
        if (property == null) return null;
        if (editedProperty.WspUserId != null)
        {
            bool wspUserExists = await _context.WspUsers
                .AnyAsync(u => u.Id == editedProperty.WspUserId);

            if (!wspUserExists)
                throw new KeyNotFoundException("El usuario de WhatsApp no existe.");
        }

        editedProperty.Adapt(property);

        await _context.SaveChangesAsync();
        
        return property;
    }

    public async Task DeletePropertyAsync(Guid id)
    {
        Property property = await _context.Properties.FindAsync(id);
        if (property == null)

        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();
    }
}
