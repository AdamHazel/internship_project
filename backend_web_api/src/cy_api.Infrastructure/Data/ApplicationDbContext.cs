using cy_api.Domain.Models.ArcadeMachine;
using cy_api.Domain.Models.Company;
using cy_api.Domain.Models.Games;
using cy_api.Domain.Models.Price_Plans;
using cy_api.Domain.Models.Locations;
using cy_api.Domain.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace cy_api.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Ignore<LocationAdmin>();
        modelBuilder.Ignore<LocationOperator>();
        modelBuilder.Ignore<RegisteredUser>();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
    
    // Users
    public DbSet<NewbringerAdmin>  NewbringerAdmins { get; set; }
    public DbSet<CompanyAdmin>  CompanyAdmins { get; set; }
    /*public DbSet<LocationOperator>  LocationOperators { get; set; }
    public DbSet<LocationAdmin>  LocationAdmins { get; set; }
    public DbSet<RegisteredUser>  RegisteredUsers { get; set; }*/
    public DbSet<SystemUser>  SystemUsers { get; set; }
    
    // Games
    public DbSet<Game> Games { get; set; }
    public DbSet<BasicPricePlan>  BasicPricePlans { get; set; }
    
    // ArcadeMachine
    public DbSet<ArcadeMachine> ArcadeMachines { get; set; }
    
    // Company
    public DbSet<Company> Companies { get; set; }
    public DbSet<CompanyGame> CompanyGames { get; set; }
    
    // Locations
    public DbSet<Location> Locations { get; set; }
}