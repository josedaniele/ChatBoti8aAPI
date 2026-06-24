using ChatBoti8aAPI.Data.Entities;
using ChatBoti8aAPI.Data.Models.Property;

public interface IPropertyService
{
    Task<IEnumerable<PropertyPublicDto>> GetAllPropertiesAsync();
    Task<IEnumerable<PropertyPublicDto>> GetAllPropertiesByEnterpriseIdAsync(Guid enterpriseId);
    Task<Property?> GetPropertyByIdAsync(Guid id);
    Task<Property> CreatePropertyAsync(PropertyDto propertyDto,Guid enterpriseId);
    Task<Property?> UpdatePropertyAsync(EditPropertyDto editedProperty);
    Task DeletePropertyAsync(Guid id);
}
