using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace IAM.Infrastructure
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<IamDbContext>
    {
        public IamDbContext CreateDbContext(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../IAM.Api"))
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<IamDbContext>();
            optionsBuilder.UseSqlServer(configuration["ConnectionStrings:IAMDatabase"]);

            return new IamDbContext(optionsBuilder.Options);
        }
    }
}
