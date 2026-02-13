namespace cy_api.Domain.Records.Users;

public record Auth0UserInfo(
    string Email, 
    bool EmailVerified,
    string Name,
    DateTime? CreatedAt, 
    DateTime? UpdatedAt, 
    DateTime? LastLogin);