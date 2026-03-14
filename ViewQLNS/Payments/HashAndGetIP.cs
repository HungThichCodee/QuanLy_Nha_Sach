using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using System.Text;

namespace ViewQLNS.Payments
{
    public static class HashAndGetIP
    {
        public static string HmacSHA512(string key, string inputData)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);

            using var hmac = new HMACSHA512(keyBytes);
            byte[] hashBytes = hmac.ComputeHash(inputBytes);

            // Convert to hex string (lowercase)
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
        }

        public static string GetIpAddress(HttpContext httpContext)
        {
            try
            {
                var ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

                if (string.IsNullOrWhiteSpace(ip) || ip.ToLower() == "unknown" || ip.Length > 45)
                {
                    ip = httpContext.Connection.RemoteIpAddress?.ToString();
                }

                return ip ?? "0.0.0.0";
            }
            catch (Exception ex)
            {
                return "Invalid IP: " + ex.Message;
            }
        }
    }
}
