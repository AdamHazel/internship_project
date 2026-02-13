namespace cy_api.Api.DTO.CompanyAdmin.FormSubmissions;

public record AddCompanyAdminSubmission(Guid CompanyId, string AdminName, string AdminEmail);