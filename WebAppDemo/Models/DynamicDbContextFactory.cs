using Microsoft.EntityFrameworkCore;

namespace WebAppDemo.Models
{
    public class DynamicDbContextFactory : IDbContextFactory<ApplicationDbContext>
    {
        private readonly ConnectionStringProvider _connectionStringProvider;
        private readonly ILogger<DynamicDbContextFactory> _logger;

        public DynamicDbContextFactory(ConnectionStringProvider connectionStringProvider, ILogger<DynamicDbContextFactory> logger)
        {
            _connectionStringProvider = connectionStringProvider;
            _logger = logger;
        }

        public ApplicationDbContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            var connectionString = _connectionStringProvider.ConnectionString;
            _logger.LogWarning($"------------------connectionString : {connectionString}");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is not configured.");
            }

            optionsBuilder.UseSqlServer(connectionString);
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
