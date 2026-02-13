/*
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Models.Users;
using Microsoft.Extensions.Logging;

namespace cy_api.Domain.Services.Users;

/* Handles CompanyAdmin accounts across Auth0 and the database.
 * Creates the Auth0 user, creates the DB record, and sends the invite link.
 #1#

public class CompanyAdminManagementService : ICompanyAdminManagementService
{
    private readonly IAuth0ManagementService _auth0Service;
    private readonly ICompanyAdminsService _companyAdminsService;
    private readonly ILogger<CompanyAdminManagementService> _logger;

    public CompanyAdminManagementService(
        IAuth0ManagementService auth0Service,
        ICompanyAdminsService companyAdminsService,
        ILogger<CompanyAdminManagementService> logger)
    {
        _auth0Service = auth0Service;
        _companyAdminsService = companyAdminsService;
        _logger = logger;
    }

    public async Task<CompanyAdmin> CreateCompanyAdminAsync(
        string firstName, 
        string lastName, 
        string email, 
        Guid companyId, 
        string invitationResultUrl)
    {
        try
        {
            var fullName = $"{firstName} {lastName}";
            
            var auth0UserId = await _auth0Service.CreateUserAsync(
                email,
                null,
                fullName,
                new[] { "arcade:CompanyAdmin" }
            );

            try
            {
                var admin = await _companyAdminsService.CreateCompanyAdminAsync(
                    auth0UserId,
                    email,
                    companyId
                );

                await _auth0Service.CreatePasswordChangeTicketAsync(auth0UserId, invitationResultUrl);

                _logger.LogInformation(
                    "Created CompanyAdmin {AdminId} with invitation sent to {Email}", 
                    admin.Id, email);

                return admin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database creation failed for Auth0 user {Auth0UserId}", auth0UserId);
                throw;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to create CompanyAdmin in Auth0");
            throw new InvalidOperationException("Failed to create admin in Auth0", ex);
        }
    }

    public async Task<CompanyAdmin?> GetCompanyAdminByIdAsync(Guid id)
    {
        return await _companyAdminsService.GetCompanyAdminByIdAsync(id);
    }

    public async Task<IEnumerable<CompanyAdmin>> GetAllCompanyAdminsAsync()
    {
        return await _companyAdminsService.GetAllCompanyAdminsAsync();
    }

    public async Task<CompanyAdmin> UpdateCompanyAdminAsync(
        Guid id, 
        string? firstName, 
        string? lastName, 
        string? email, 
        bool? isActive)
    {
        var admin = await _companyAdminsService.GetCompanyAdminByIdAsync(id);
        if (admin == null)
            throw new InvalidOperationException($"CompanyAdmin with ID {id} not found");

        try
        {
            if (firstName != null || lastName != null)
            {
                var currentName = admin.Email;
                var newFirstName = firstName ?? currentName.Split(' ').FirstOrDefault() ?? "";
                var newLastName = lastName ?? currentName.Split(' ').Skip(1).FirstOrDefault() ?? "";
                var fullName = $"{newFirstName} {newLastName}".Trim();

                await _auth0Service.UpdateUsernameAsync(admin.ExternalId, fullName);
            }

            var updatedAdmin = await _companyAdminsService.UpdateCompanyAdminAsync(
                id, firstName, lastName, email, isActive);

            _logger.LogInformation("Updated CompanyAdmin {AdminId}", id);

            return updatedAdmin;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to update CompanyAdmin in Auth0");
            throw new InvalidOperationException("Failed to update admin in Auth0", ex);
        }
    }

    public async Task DeleteCompanyAdminAsync(Guid id)
    {
        var admin = await _companyAdminsService.GetCompanyAdminByIdAsync(id);
        if (admin == null)
            throw new InvalidOperationException($"CompanyAdmin with ID {id} not found");

        try
        {
            await _auth0Service.DeleteUserAsync(admin.ExternalId);
            await _companyAdminsService.DeleteCompanyAdminAsync(id);

            _logger.LogInformation("Deleted CompanyAdmin {AdminId} from Auth0 and database", id);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to delete CompanyAdmin from Auth0");
            throw new InvalidOperationException("Failed to delete admin from Auth0", ex);
        }
    }
}
*/
