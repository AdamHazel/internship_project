namespace cy_api.Infrastructure.Options;

/*
 * Configuration for Auth0 Management API
 * This API lets our backend create, read, and delete users in Auth0
 * These are Machine-to-Machine credentials for backend-to-Auth0 communication
 */
public sealed class Auth0ManagementSettings
{
    // Auth0 tenant domain (e.g., "tagtwo.eu.auth0.com")
    public string Domain { get; init; } = "";
    
    // Client ID of the M2M application in Auth0
    public string ClientId { get; init; } = "";
    
    // Client Secret - NEVER expose in frontend or commit to git （ꐦ𝅒_𝅒）
    public string ClientSecret { get; init; } = "";
    
    // Management API audience - "https://{tagtwo.eu.auth0.com}/api/v2/"
    public string Audience { get; init; } = "";
    
    // Auth0 Role ID for operators (e.g., "rol_xxxxxx")
    // This role will be assigned to all operator users
    public string OperatorRoleId { get; init; } = "";
}
