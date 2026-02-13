using cy_api.Domain.Models.Users;
using cy_api.Domain.Records.Location;

namespace cy_api.Domain.Records.Companies;

public record CompanyInformation(
    Guid Id,
    string Name,
    string ContactEmail,
    DateTimeOffset LastUpdatedAt,
    int LocationCount,
    ICollection<LocationSimpleInformation> Locations
    // ICollection<Guid> CompanyAdminIds
    );