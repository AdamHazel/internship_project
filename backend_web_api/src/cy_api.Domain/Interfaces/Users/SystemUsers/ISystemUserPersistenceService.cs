using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users.SystemUsers;

public interface ISystemUserPersistenceService
{
    Task<bool> AddSystemUserAsync(SystemUser systemUser, CancellationToken ct);
    Task<SystemUser> GetSystemUserByAuth0IdAsync(string auth0Id, CancellationToken ct);
    Task<bool> UserExistsByAuth0IdAsync(string auth0Id, CancellationToken ct);
    Task<SystemUser> GetSystemUserByIdAsync(Guid systemUserId, CancellationToken ct);
}