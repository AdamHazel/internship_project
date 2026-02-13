using Amazon.S3;
using cy_api.Infrastructure.Interfaces.Helpers;
using cy_api.Infrastructure.Options;
using cy_api.Infrastructure.Services.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace cy_api.Infrastructure.Extensions;

public static class SpacesServiceCollectionExtensions
{
    /// <summary>
    /// Configures service for Digital Ocean spaces interface
    /// </summary>
    /// <param name="services"></param>
    /// <param name="config"></param>
    public static IServiceCollection AddSpaces(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<SpacesOptions>(config.GetSection("Spaces"));
            
        services.AddSingleton<IAmazonS3>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<SpacesOptions>>().Value;

            if (string.IsNullOrEmpty(options.AccessKey) || string.IsNullOrEmpty(options.SecretKey))
            {
                throw new InvalidOperationException(
                    "DigitalOcean spaces credentials are missing. Spaces:AccessKey and Spaces:SecretKey are set via user-secrets or environment variables ");
            }

            var s3Config = new AmazonS3Config
            {
                ServiceURL = $"https://{options.Region}.digitaloceanspaces.com",
                ForcePathStyle = true
            };
            return new AmazonS3Client(options.AccessKey, options.SecretKey, s3Config);
        });

        services.AddScoped<ISpacesService, SpacesService>();
        return services;
    }
}