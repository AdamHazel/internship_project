using cy_api.Domain.Interfaces.Companies;
using cy_api.Domain.Interfaces.Games;
using cy_api.Domain.Interfaces.PricePlans;
using cy_api.Domain.Models.Company;
using cy_api.Domain.Models.Games;
using cy_api.Domain.Models.Locations;
using cy_api.Domain.Models.Price_Plans;
using cy_api.Infrastructure.Interfaces.Helpers;
using cy_api.Infrastructure.Services.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace cy_api.Infrastructure.Data;

public static class DbSeeder
{
    // IMPORTANT: seed identities must be stable across deployments
    private static readonly Guid Company1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Company2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly Guid Location1Company1 = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    private static readonly Guid Location2Company1 = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
    private static readonly Guid Location1Company2 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
    private static readonly Guid Location2Company2 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2");
    private static readonly Guid Location3Company2 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3");

    // Any constant 64-bit number is fine; keep it stable forever
    private const long SeedLockKey = 739_184_221_901L;

    public static async Task SeedDbAsync(IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;

        var db = provider.GetRequiredService<ApplicationDbContext>();
        var logger = provider.GetRequiredService<ILogger<ApplicationDbContext>>();

        // Prevent multi-replica deploy races (only one instance seeds at a time)
        await db.Database.OpenConnectionAsync(ct);
        try
        {
            logger.LogInformation("Acquiring DB seed lock...");
            await db.Database.ExecuteSqlRawAsync($"SELECT pg_advisory_lock({SeedLockKey});", ct);

            logger.LogInformation("Seeding PricePlans...");
            await SeedPricePlansAsync(provider, ct);

            logger.LogInformation("Seeding Games...");
            await SeedGamesAsync(provider, ct);

            logger.LogInformation("Seeding Companies...");
            await SeedCompaniesAsync(provider, ct);

            logger.LogInformation("Seeding Locations...");
            await SeedLocationsAsync(provider, ct);
        }
        finally
        {
            try
            {
                await db.Database.ExecuteSqlRawAsync($"SELECT pg_advisory_unlock({SeedLockKey});", ct);
            }
            catch
            {
                // ignore unlock failures; connection closing will release advisory locks too
            }

            await db.Database.CloseConnectionAsync();
        }
    }

    private static async Task SeedPricePlansAsync(IServiceProvider p, CancellationToken ct)
    {
        var db = p.GetRequiredService<ApplicationDbContext>();
        var ppgs = p.GetRequiredService<IPricePlanGenerationService>();

        var existing = await db.BasicPricePlans
            .Select(x => x.PricePlanName)
            .ToHashSetAsync(ct);

        var desired = new[]
        {
            ("Basic Plan", 9950, "Perfect for individuals who need essential features.", true),
            ("Default Plan", 0, "Default fallback plan.", false),
            ("Standard Plan", 14990, "Includes additional support and higher limits.", true),
            ("Premium Plan", 24850, "Advanced tools for growing teams and small businesses.", true),
            ("Enterprise Plan", 49900, "Tailored for organizations with advanced needs.", true),
            ("Starter Plan", 4950, "Affordable option for new users.", true),
            ("Pro Plan", 19975, "Professional plan with enhanced features.", true),
            ("Family Plan", 29825, "Up to 5 users under one subscription.", true),
            ("Student Plan", 5875, "Discounted access for verified students.", true),
            ("Ultimate Plan", 79950, "Everything included for power users and enterprises.", true),
        };

        var toAdd = new List<BasicPricePlan>();

        foreach (var (name, price, desc, active) in desired)
        {
            if (existing.Contains(name)) 
                continue;

            var plan = ppgs.CreateBasicPricePlan(name, price, desc, active);
            toAdd.Add(plan);
        }

        if (toAdd.Count == 0)
            return;

        await db.BasicPricePlans.AddRangeAsync(toAdd, ct);
        await db.SaveChangesAsync(ct);
    }


    private static async Task SeedGamesAsync(IServiceProvider p, CancellationToken ct)
    {
        var db = p.GetRequiredService<ApplicationDbContext>();
        var spaces = p.GetRequiredService<ISpacesService>();
        var gameCreator = p.GetRequiredService<IGameCreationService>();
        var logger = p.GetRequiredService<ILogger<ApplicationDbContext>>();

        var keys = await spaces.ListFoldersInArcadeSpaceAsync("games", ct);
        if (keys.Count == 0) return;

        var defaultPlanId = await db.BasicPricePlans
            .Where(plan => plan.PricePlanName == "Default Plan")
            .Select(plan => plan.Id)
            .FirstOrDefaultAsync(ct);

        if (defaultPlanId == Guid.Empty)
            throw new InvalidOperationException("Default Plan not found; cannot seed games.");

        // Existing games by ManifestKey (treat ManifestKey as the natural unique key)
        var existingKeys = await db.Games.Select(g => g.ManifestKey).ToHashSetAsync(ct);

        // Also avoid duplicates within the same run
        var seenThisRun = new HashSet<string>(StringComparer.Ordinal);

        var toAdd = new List<Game>();

        foreach (var key in keys)
        {
            if (existingKeys.Contains(key)) continue;
            if (!seenThisRun.Add(key)) continue;

            var json = await spaces.GetJsonDocumentAsStringAsync(key, "manifest.json", ct);
            if (string.IsNullOrEmpty(json)) continue;

            var manifest = JsonToObject.JsonToObjectConvert<GameManifest>(json);
            if (manifest is null)
            {
                logger.LogWarning("Manifest not found or invalid for key: {Key}", key);
                continue;
            }

            var game = gameCreator.CreateGameFromManifest(manifest, key, defaultPlanId);
            if (game is not null)
                toAdd.Add(game);
        }

        if (toAdd.Count == 0) return;

        await db.Games.AddRangeAsync(toAdd, ct);
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedCompaniesAsync(IServiceProvider p, CancellationToken ct)
    {
        var db = p.GetRequiredService<ApplicationDbContext>();
        var cs = p.GetRequiredService<ICompanyCreationService>();
        var logger = p.GetRequiredService<ILogger<ApplicationDbContext>>();

        // idempotent: check by stable natural keys (email) OR by fixed ids
        var existingEmails = await db.Companies.Select(c => c.ContactEmail).ToHashSetAsync(ct);

        var toAdd = new List<Company>();

        if (!existingEmails.Contains("contact@skyline.no"))
            toAdd.Add(cs.CreateCompany(Company1Id, "Skyline Gaming As", "contact@skyline.no"));

        if (!existingEmails.Contains("info@crazyhouse.no"))
            toAdd.Add(cs.CreateCompany(Company2Id, "Crazy House AS", "info@crazyhouse.no"));

        if (toAdd.Count == 0) return;

        await db.Companies.AddRangeAsync(toAdd, ct);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Seeded {Count} companies", toAdd.Count);
    }

    private static async Task SeedLocationsAsync(IServiceProvider p, CancellationToken ct)
    {
        var db = p.GetRequiredService<ApplicationDbContext>();
        var logger = p.GetRequiredService<ILogger<ApplicationDbContext>>();

        // idempotent: assume (CompanyId, Name) is stable identity for a location
        var existing = await db.Locations
            .Select(l => new { l.CompanyId, l.Name })
            .ToListAsync(ct);

        var existingSet = existing
            .Select(x => (x.CompanyId, x.Name))
            .ToHashSet();

        var now = DateTime.UtcNow;

        var desired = new[]
        {
            new Location
            {
                Id = Location1Company1,
                Name = "Oslo Skyline",
                Address = "123 Main Street",
                City = "Oslo",
                PostalCode = "0150",
                Country = "Norway",
                IsActive = true,
                CompanyId = Company1Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Location
            {
                Id = Location2Company1,
                Name = "Bergen Skyline",
                Address = "32 Skyline Avenue",
                City = "Bergen",
                PostalCode = "5003",
                Country = "Norway",
                IsActive = true,
                CompanyId = Company1Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Location
            {
                Id = Location1Company2,
                Name = "Crazy House - Bergen",
                Address = "456 West Avenue",
                City = "Bergen",
                PostalCode = "5003",
                Country = "Norway",
                IsActive = true,
                CompanyId = Company2Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Location
            {
                Id = Location2Company2,
                Name = "Crazy House - Trondheim",
                Address = "45 East Avenue",
                City = "Trondheim",
                PostalCode = "3453",
                Country = "Norway",
                IsActive = true,
                CompanyId = Company2Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Location
            {
                Id = Location3Company2,
                Name = "Crazy House - Tromso",
                Address = "356 North Avenue",
                City = "Tromso",
                PostalCode = "8213",
                Country = "Norway",
                IsActive = true,
                CompanyId = Company2Id,
                CreatedAt = now,
                UpdatedAt = now
            },
        };

        var toAdd = desired
            .Where(loc => !existingSet.Contains((loc.CompanyId, loc.Name)))
            .ToList();

        if (toAdd.Count == 0) return;

        await db.Locations.AddRangeAsync(toAdd, ct);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Seeded {Count} locations", toAdd.Count);
    }
}
