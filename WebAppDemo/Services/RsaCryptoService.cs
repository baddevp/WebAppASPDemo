using System.Security.Cryptography;
using System.Text;

namespace WebAppDemo.Services
{
    public class RsaCryptoService
    {
        private readonly string _privateKey;
      
        public RsaCryptoService(string privateKey)
        {
           
            _privateKey = privateKey;
        }
        public string Decrypt(string encryptedData)
        {
            var encryptedBytes = Convert.FromBase64String(encryptedData);

            using (var rsa = new RSACryptoServiceProvider())
            {
               
                rsa.FromXmlString(_privateKey);

                var decryptedBytes = rsa.Decrypt(encryptedBytes, false);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }
}
