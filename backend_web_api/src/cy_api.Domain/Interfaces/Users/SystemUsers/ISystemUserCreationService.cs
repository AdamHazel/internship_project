using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Interfaces.Users.SystemUsers;

public interface ISystemUserCreationService
{
    SystemUser CreateSystemUser(string auth0Id);
}