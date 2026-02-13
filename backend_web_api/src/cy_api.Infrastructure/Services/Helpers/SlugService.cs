namespace cy_api.Infrastructure.Services.Helpers;

public static class SlugService
{
    public static string SlugMe(string a)
    {
        return string.Join("-", a
                .ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Replace("--", "-");
    }
}