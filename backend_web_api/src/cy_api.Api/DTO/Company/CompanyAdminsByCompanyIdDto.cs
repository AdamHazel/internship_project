using cy_api.Api.DTO.CompanyAdmin;

namespace cy_api.Api.DTO.Company;

public record CompanyAdminsByCompanyIdDto(Dictionary<Guid, HashSet<CompanyAdminBasicInfoDto>> ConnectedAdminsByCompany);