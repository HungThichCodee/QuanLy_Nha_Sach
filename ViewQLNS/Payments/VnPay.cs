using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace ViewQLNS.Payments
{
    public class VnPay
    {
        public const string VERSION = "2.1.0";
        private readonly SortedList<string, string> _requestData = new(new VnPayCompare());
        private readonly SortedList<string, string> _responseData = new(new VnPayCompare());

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _requestData[key] = value;
            }
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _responseData[key] = value;
            }
        }

        public string GetResponseData(string key)
        {
            return _responseData.TryGetValue(key, out var retValue) ? retValue : string.Empty;
        }

        #region Request

        public string CreateRequestUrl(string baseUrl, string vnp_HashSecret)
        {
            StringBuilder data = new();
            StringBuilder query = new();

            foreach (var kv in _requestData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    data.Append($"{kv.Key}={kv.Value}&");
                    query.Append($"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}&");
                }
            }

            string rawData = data.ToString().TrimEnd('&');
            string queryUrl = query.ToString().TrimEnd('&');

            // 👉 In ra để debug
            Console.WriteLine("📤 RAW DATA gửi lên VNPAY:");
            Console.WriteLine(rawData);
            Console.WriteLine("🔐 HASH tạo ra:");
            Console.WriteLine(HashAndGetIP.HmacSHA512(vnp_HashSecret, rawData));

            string secureHash = HashAndGetIP.HmacSHA512(vnp_HashSecret, rawData);
            return $"{baseUrl}?{queryUrl}&vnp_SecureHash={secureHash}";
        }


        #endregion

        #region Response

        public bool ValidateSignature(string inputHash, string secretKey)
        {
            string rspRaw = GetResponseData();
            string myChecksum = HashAndGetIP.HmacSHA512(secretKey, rspRaw);
            return myChecksum.Equals(inputHash, StringComparison.InvariantCultureIgnoreCase);
        }

        private string GetResponseData()
        {
            StringBuilder data = new();

            // Bỏ 2 trường hash trước khi tạo rawData
            _responseData.Remove("vnp_SecureHashType");
            _responseData.Remove("vnp_SecureHash");

            foreach (var kv in _responseData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    data.Append($"{kv.Key}={kv.Value}&");
                }
            }

            return data.ToString().TrimEnd('&');
        }

        #endregion
    }

    public class VnPayCompare : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return CompareInfo.GetCompareInfo("en-US")
                .Compare(x, y, CompareOptions.Ordinal);
        }
    }
}
