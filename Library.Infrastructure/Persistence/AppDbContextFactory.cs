using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Library.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        var basePath = Directory.GetCurrentDirectory();
        var configFile = "appsettings.json";
        
        string configPath = basePath;
        if (!File.Exists(Path.Combine(basePath, configFile)))
        {
            basePath = Path.Combine(basePath, "..");
            if (!File.Exists(Path.Combine(basePath, configFile)))
            {
                basePath = Directory.GetCurrentDirectory();
            }
        }
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile(configFile, optional: true, reloadOnChange: true)
            .Build();
        
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=ratings.db";
        
        optionsBuilder.UseSqlite(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}



