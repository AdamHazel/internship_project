using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users;

public interface ILocationOperatorsService
{
    Task<LocationOperator> CreateLocationOperatorAsync(string externalId, string email, Guid locationId);
    Task<LocationOperator?> GetLocationOperatorByIdAsync(Guid id);
    Task<IEnumerable<LocationOperator>> GetAllLocationOperatorsAsync();
    Task<LocationOperator> UpdateLocationOperatorAsync(Guid id, string? firstName, string? lastName, string? email, Guid? locationId, bool? isActive);
    Task DeleteLocationOperatorAsync(Guid id);
}
