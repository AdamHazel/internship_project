using cy_api.Domain.Models.Locations;

namespace cy_api.Domain.Interfaces.Locations;

public interface ILocationsService
{
    Task<Location> CreateLocationAsync(string name, string address, string city, string postalCode, string country, Guid companyId, List<Guid> locationAdminIds);
    Task<Location?> GetLocationByIdAsync(Guid id);
    Task<IEnumerable<Location>> GetAllLocationsAsync();
    Task<Location> UpdateLocationAsync(Guid id, string? name, string? address, string? city, string? postalCode, string? country, bool? isActive);
    Task DeleteLocationAsync(Guid id);
}
