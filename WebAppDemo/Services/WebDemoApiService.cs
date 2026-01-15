using System.Net.Http;
using System.Security.Cryptography;
using System.Text;

namespace WebAppDemo.Services
{
       public interface IWebDemoApiService
    {
        Task<string> GetEncryptedConnectionStringAsync(string projectKey);
    }
    public class WebDemoApiService : IWebDemoApiService
    {
        private readonly HttpClient _httpClient;
        private readonly RsaCryptoService _rsaCryptoService;
        private readonly ILogger<WebDemoApiService> _logger;
        private readonly ConnectionStringProvider _connectionStringProvider;
        public WebDemoApiService(HttpClient httpClient, RsaCryptoService rsaCryptoService, ILogger<WebDemoApiService> logger, ConnectionStringProvider connectionStringProvider    )
        {
            _httpClient = httpClient;
            _rsaCryptoService = rsaCryptoService;
            _logger = logger;
            _connectionStringProvider = connectionStringProvider;
        }

        public async Task<string> GetEncryptedConnectionStringAsync(string projectKey)
        {

            var hmacSecretKey = "kNiF1cAKyx";

            var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(hmacSecretKey));
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(projectKey));
            var token = Convert.ToBase64String(computedHash);

            _httpClient.DefaultRequestHeaders.Add("X-Api-Token", token);

            var encryptedString = await _httpClient.GetStringAsync($"api/Connection/{projectKey}");

            var connectionString =  _rsaCryptoService.Decrypt(encryptedString);

            _connectionStringProvider.SetConnectionString(connectionString);
            return connectionString;
        }
    }

   
    }

