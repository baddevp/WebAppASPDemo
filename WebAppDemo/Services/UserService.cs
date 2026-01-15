using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Polly;
using System;
using WebAppDemo.Models;

namespace WebAppDemo.Services
{

    public interface IUserService
    {
        Task<User> ValidateUserAsync(string username, string password);
    }

    public class UserService : IUserService
    {
        private readonly ConnectionStringProvider _connectionStringProvider;
        private readonly WebDemoApiService _webDemoApiService;
        private readonly RsaCryptoService _rsaCryptoService;
        private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UserService> _logger;

        public UserService(
            ConnectionStringProvider connectionStringProvider,
            WebDemoApiService webDemoApiService,
            RsaCryptoService rsaCryptoService,
            IDbContextFactory<ApplicationDbContext> dbContextFactory,
            IConfiguration configuration,
            ILogger<UserService> logger)
        {
            _connectionStringProvider = connectionStringProvider;
            _webDemoApiService = webDemoApiService;
            _rsaCryptoService = rsaCryptoService;
            _dbContextFactory = dbContextFactory;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<User> ValidateUserAsync(string username, string password)
        {
            var projectKey = _configuration["ProjectKey"];

            try
            {

                var user = await TryConnectAndGetUserAsync(username, password, _connectionStringProvider.ConnectionString);
                if (user != null)
                {
                    _logger.LogInformation("Successfully connected with the initial connection string.");
                    return user;
                }

                _logger.LogWarning("Initial connection failed. Attempting to get a new connection string from the API.");


                var decryptedConnectionString = await _webDemoApiService.GetEncryptedConnectionStringAsync(projectKey);
                _logger.LogWarning($"Received encrypted string from API: {decryptedConnectionString}");
 
                _connectionStringProvider.SetConnectionString(decryptedConnectionString);

                return await TryConnectAndGetUserAsync(username, password, decryptedConnectionString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled error occurred during user validation.");
                return null;
            }
        }

        private async Task<User> TryConnectAndGetUserAsync(string username, string password, string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                _logger.LogError("Connection string is empty or null. Cannot attempt to connect.");
                return null;
            }

            try
            {
                var retryPolicy = Policy
                    .Handle<Microsoft.Data.SqlClient.SqlException>()
                    .WaitAndRetryAsync(3,
                        retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                        (exception, timeSpan, retryCount, context) =>
                        {
                            _logger.LogWarning(exception, "Database connection failed. Retrying in {TimeSpan}...", timeSpan);
                        });

                return await retryPolicy.ExecuteAsync(async () =>
                {
                    await using var dbContext = _dbContextFactory.CreateDbContext();
                     

                    var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);

                    if (user != null)
                    {
                        _logger.LogInformation("Successfully connected to the database and found user {Username}.", username);
                    }

                    return user;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to establish a database connection.");
                return null;
            }
        }

        private bool VerifyPassword(string enteredPassword, string passwordHash)
        {
           
            return enteredPassword == passwordHash; 
        }
    }
}