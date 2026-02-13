using cy_api.Domain.Records.Location;

namespace cy_api.Api.DTO.Company;

public record CompanyInformationWithLocationNamesAndCompanyAdminsDto(
    Guid Id, 
    string Name,
    string ContactEmail,
    DateTimeOffset LastUpdatedOn,
    int LocationCount,
    ICollection<LocationSimpleInformation> Locations
    // ICollection<Guid> CompanyAdminIds
    );