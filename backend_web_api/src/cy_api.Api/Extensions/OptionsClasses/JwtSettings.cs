namespace cy_api.Api.Extensions.OptionsClasses;

public sealed class JwtSettings
{
    public string Authority { get; init; } = "";
    public string Audience {get; init;} = "";
    public string ClaimsUri { get; init; } = "";
    public string UserEmail { get; init; } = "";
}