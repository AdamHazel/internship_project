namespace cy_api.Infrastructure.Options;

public sealed class SpacesOptions
{
    public string Region { get; set; } = "ams3";
    public string Bucket { get; set; } = "";
    public string? Prefix { get; set; }
    public string? AccessKey { get; set; }
    public string? SecretKey { get; set; }
}