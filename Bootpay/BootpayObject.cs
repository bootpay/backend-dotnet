using System;
using System.Collections.Generic;
using System.Net.Http; 
using System.Text; 
using System.Threading.Tasks; 
using Bootpay.models;
using Newtonsoft.Json;

namespace Bootpay
{
    public class BootpayObject
    {
        protected string _applicationId;
        protected string _privateKey;
        protected string _clientKey;
        protected string _secretKey;
        protected string _baseUrl;
        private string _token;


        public const int MODE_DEVELOPMENT = 0;
        public const int MODE_TEST = 1;
        public const int MODE_STAGE = 2;
        public const int MODE_PRODUCTION = 3;

        private const String SDK_VERSION = "5.0.0";
        private const String API_VERSION = "2.1.1";
        private const String SDK_TYPE = "307";


        private readonly Dictionary<int, string> _URL = new Dictionary<int, string>()
        {
            { MODE_DEVELOPMENT, "https://dev-api.bootpay.co.kr/v2/" },
            { MODE_TEST, "https://test-api.bootpay.co.kr/v2/" },
            { MODE_STAGE, "https://stage-api.bootpay.co.kr/v2/" },
            { MODE_PRODUCTION, "https://api.bootpay.co.kr/v2/" },
        };

        public BootpayObject(string applicationId = null, string privateKey = null, string clientKey = null, string secretKey = null, int mode = MODE_PRODUCTION)
        {
            ValidateCredentialPair(applicationId, privateKey, "applicationId", "privateKey");
            ValidateCredentialPair(clientKey, secretKey, "clientKey", "secretKey");

            _applicationId = applicationId;
            _privateKey = privateKey;
            _clientKey = clientKey;
            _secretKey = secretKey;
            _baseUrl = _URL[mode];
        }

        private static void ValidateCredentialPair(string first, string second, string firstName, string secondName)
        {
            if (string.IsNullOrWhiteSpace(first) != string.IsNullOrWhiteSpace(second))
            {
                throw new ArgumentException($"{firstName} and {secondName} must be provided together.");
            }
        }

        private void ValidateConfiguredCredentialPairs()
        {
            ValidateCredentialPair(_applicationId, _privateKey, "applicationId", "privateKey");
            ValidateCredentialPair(_clientKey, _secretKey, "clientKey", "secretKey");
        }

        private void RequireRequestAuthentication()
        {
            ValidateConfiguredCredentialPairs();
            if (!string.IsNullOrWhiteSpace(_clientKey) && !string.IsNullOrWhiteSpace(_secretKey)) return;
            if (!string.IsNullOrWhiteSpace(_applicationId) && !string.IsNullOrWhiteSpace(_privateKey)
                && !string.IsNullOrWhiteSpace(_token)) return;
            if (!string.IsNullOrWhiteSpace(_applicationId) && !string.IsNullOrWhiteSpace(_privateKey))
            {
                throw new InvalidOperationException("legacy applicationId/privateKey authentication requires GetAccessToken() before requests.");
            }
            throw new ArgumentException("Provide clientKey/secretKey or applicationId/privateKey credentials.");
        }

        /***
         * ## 1. 토큰 발급 
         *
         *   부트페이와 서버간 통신을 하기 위해서는 부트페이 서버로부터 토큰을 발급받아야 합니다.  
         *   발급된 토큰은 30분간 유효하며, 최초 발급일로부터 30분이 지날 경우 토큰 발급 함수를 재호출 해주셔야 합니다.
         */
        public async Task<HttpResponseMessage> GetAccessToken()
        {
            ValidateConfiguredCredentialPairs();
            // client_key/secret_key 인증은 매 요청에 Basic Auth 헤더가 자동 부착된다.
            // request/token 호출이 불필요하므로 합성 응답을 즉시 반환한다.
            if (!string.IsNullOrEmpty(_clientKey) && !string.IsNullOrEmpty(_secretKey))
            {
                _token = null;
                var synthetic = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"access_token\":\"\",\"expire_in\":0}", Encoding.UTF8, "application/json")
                };
                return await Task.FromResult(synthetic);
            }

            if (string.IsNullOrWhiteSpace(_applicationId) || string.IsNullOrWhiteSpace(_privateKey))
            {
                throw new ArgumentException("Provide clientKey/secretKey or applicationId/privateKey credentials.");
            }

            Token token = new Token()
            {
                applicationId = _applicationId,
                privateKey = _privateKey
            };

            string json = JsonConvert.SerializeObject(token,
                        Newtonsoft.Json.Formatting.None,
                        new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        });


            var res = await SendAsync("request/token", HttpMethod.Post, json);
            if (res.IsSuccessStatusCode) {
                string resJson = await res.Content.ReadAsStringAsync();
                var resToken = JsonConvert.DeserializeObject<ResToken>(resJson);
                _token = resToken.access_token;
            }
            return res;
        }
         

        //public async Task<TRes> SendAsync<TRes>(string url, HttpMethod method, string json = "")
        ////public async Task<string> SendAsync(string url, HttpMethod method, string json = "")
        //{ 
        //    using (HttpRequestMessage request = new HttpRequestMessage())
        //    using (HttpClient client = new HttpClient())
        //    {                     
        //        request.Method = method;
        //        request.RequestUri = new Uri(_baseUrl + url);
        //        //Console.WriteLine("json length: " + json.Length);

        //        if (json.Length > 0) {
        //            request.Content = new StringContent(json, Encoding.UTF8, "application/json");  
        //        } 

        //        if (_token != null && _token.Length > 0) { client.DefaultRequestHeaders.Add("Authorization", getTokenValue()); }
                
        //        var res = await client.SendAsync(request); 

        //        string resJson = await res.Content.ReadAsStringAsync();
                 
                

        //        return JsonConvert.DeserializeObject<TRes>(resJson); 
        //    }
        //}

        public async Task<HttpResponseMessage> SendAsync(string url, HttpMethod method, string json = "")
        //public async Task<string> SendAsync(string url, HttpMethod method, string json = "")
        {
            return await SendAsync(url, method, json, null);
        }

        /// <summary>
        /// 추가 요청 헤더(예: Idempotency-Key)를 실어 보낸다. 값이 null 인 헤더는 빼고 보낸다.
        /// </summary>
        public async Task<HttpResponseMessage> SendAsync(string url, HttpMethod method, string json, IDictionary<string, string> headers)
        {
            if (url != "request/token") RequireRequestAuthentication();
            json = json ?? "";
            using (HttpRequestMessage request = new HttpRequestMessage())
            using (HttpClient client = new HttpClient())
            {
                request.Method = method;
                request.RequestUri = new Uri(_baseUrl + url);
                //Console.WriteLine("json length: " + json.Length);

                if (json.Length > 0)
                {
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }

                var authHeader = getAuthorizationValue();
                if (!string.IsNullOrEmpty(authHeader)) { client.DefaultRequestHeaders.Add("Authorization", authHeader); }

                
                // client.DefaultRequestHeaders.Add("Accept", "application/json");

                // client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("BOOTPAY-SDK-VERSION", SDK_VERSION);
                client.DefaultRequestHeaders.Add("BOOTPAY-API-VERSION", API_VERSION);
                client.DefaultRequestHeaders.Add("BOOTPAY-SDK-TYPE", SDK_TYPE);

                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        if (header.Value != null) request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                    }
                }

                return await client.SendAsync(request); 
            }
        }

        private String getTokenValue()
        {
            return "Bearer " + _token;
        }

        private String getBasicAuthValue()
        {
            if (!string.IsNullOrEmpty(_clientKey) && !string.IsNullOrEmpty(_secretKey))
            {
                return "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(_clientKey + ":" + _secretKey));
            }

            return null;
        }

        private String getAuthorizationValue()
        {
            var clientBasic = getBasicAuthValue();
            if (!string.IsNullOrEmpty(clientBasic))
            {
                return clientBasic;
            }

            if (!string.IsNullOrEmpty(_applicationId) && !string.IsNullOrEmpty(_token))
            {
                return getTokenValue();
            }

            return null;
        }
    }
}
