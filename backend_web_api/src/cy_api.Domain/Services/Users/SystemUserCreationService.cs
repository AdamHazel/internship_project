using cy_api.Domain.Interfaces.Users.SystemUsers;
using cy_api.Domain.Models.Users;

namespace cy_api.Domain.Services.Users;

public class SystemUserCreationService : ISystemUserCreationService
{
    public SystemUser CreateSystemUser(string auth0Id)
    {
        return new SystemUser
        {
            ExternalId = auth0Id,
        };
    }
}