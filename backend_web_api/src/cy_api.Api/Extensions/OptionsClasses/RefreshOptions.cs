namespace cy_api.Api.Extensions.OptionsClasses;

public sealed class RefreshOptions
{
    public int Days { get; set; }
    public string CookieName  { get; init; } = default!;
    public string CookiePath { get; init; } = default!;
    public string SameSite { get; init; } = default!;
    public bool Secure { get; init; }
    public bool HttpOnly { get; init; }
}