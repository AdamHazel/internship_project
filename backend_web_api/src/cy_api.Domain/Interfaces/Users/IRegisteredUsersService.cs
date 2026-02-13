using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users;

public interface IRegisteredUsersService
{
    Task<IEnumerable<RegisteredUser>> GetAllRegisteredUsersAsync();
    Task<RegisteredUser?> GetRegisteredUserByIdAsync(Guid id);
    Task<RegisteredUser> CreateRegisteredUserAsync(string externalAuthId, string name, string? email);
    Task<RegisteredUser> SetRegisteredUserActiveStatusAsync(Guid id, bool isActive);
    Task DeleteRegisteredUserAsync(Guid id);
}
