using WebAppDemo.Services;

public class ConnectionStringProvider
{
    public string ConnectionString { get; set; }
    private readonly ILogger<ConnectionStringProvider> _logger;

    public ConnectionStringProvider(IConfiguration configuration, RsaCryptoService rsaCryptoService, ILogger<ConnectionStringProvider> logger)
    {
        var encryptedString = configuration.GetConnectionString("Connection");
        var privateKey = configuration["RsaPrivateKey"];

        if (!string.IsNullOrEmpty(encryptedString) && !string.IsNullOrEmpty(privateKey))
        {
            try
            {
                this.ConnectionString = rsaCryptoService.Decrypt(encryptedString);
             
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Don't have connectionString or rsaKey");
            }
        
        }
    }

    public void SetConnectionString(string newConnectionString)
    {
        this.ConnectionString = newConnectionString;
    }
}