using cy_api.Api.Extensions.OptionsClasses;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;


namespace cy_api.Api.Extensions.ConfigurationClasses;

public sealed class ConfigureJwtBearerFromAuth0 : IConfigureNamedOptions<JwtBearerOptions>
{
    private readonly IOptions<JwtSettings> _jwt;
    private readonly IHostEnvironment _env;
    
    public ConfigureJwtBearerFromAuth0(IOptions<JwtSettings> jwt,  IHostEnvironment env)
    {
        _jwt = jwt;
        _env = env;
    }

    public void Configure(string? name, JwtBearerOptions options)
    {
        Configure(options);
    }

    public void Configure(JwtBearerOptions options)
    {
        var jwt = _jwt.Value;
        
        options.Authority = jwt.Authority;
        options.Audience = jwt.Audience;
        
        options.MapInboundClaims = false;
        
        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = "sub",
            RoleClaimType = jwt.ClaimsUri,
            
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            
            ClockSkew = TimeSpan.Zero
        };
        
        options.RequireHttpsMetadata = !_env.IsDevelopment();
    }
}