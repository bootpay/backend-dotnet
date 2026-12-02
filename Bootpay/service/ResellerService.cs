using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Bootpay.service
{
    /// <summary>
    /// 마켓플레이스(리셀러) API. 리셀러 본인 키(client_key/secret_key)로 부른다.
    /// body 로 받는 딕셔너리는 넘긴 키만 그대로 보낸다 — 값이 null 인 키도 보낸다.
    /// </summary>
    public class ResellerService
    {
        private static readonly HttpMethod Patch = new HttpMethod("PATCH");

        private static string Seg(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException(name + " 값이 비어있습니다.", name);
            return Uri.EscapeDataString(value);
        }

        private static void Require(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException(name + " 값이 비어있습니다.", name);
        }

        // null · 빈 문자열 · 빈 컬렉션은 쿼리에서 뺀다
        private static string Query(string path, params object[] pairs)
        {
            var parts = new List<string>();
            for (var i = 0; i + 1 < pairs.Length; i += 2)
            {
                var value = pairs[i + 1];
                if (value == null) continue;
                if (value is string s && s.Length == 0) continue;
                if (value is System.Collections.ICollection c && c.Count == 0) continue;
                var text = value is bool b ? (b ? "true" : "false") : Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
                parts.Add(Uri.EscapeDataString((string)pairs[i]) + "=" + Uri.EscapeDataString(text));
            }
            return parts.Count == 0 ? path : path + "?" + string.Join("&", parts);
        }

        private static string Json(IDictionary<string, object> body)
        {
            return JsonConvert.SerializeObject(body, Formatting.None);
        }

        private static Dictionary<string, object> Merge(Dictionary<string, object> body, IDictionary<string, object> parameters)
        {
            if (parameters != null)
            {
                foreach (var pair in parameters) body[pair.Key] = pair.Value;
            }
            return body;
        }

        // ── 가맹점 ──

        public static async Task<HttpResponseMessage> CreateSeller(BootpayObject bootpay, IDictionary<string, object> parameters)
        {
            if (parameters == null) throw new ArgumentNullException(nameof(parameters));
            return await bootpay.SendAsync("reseller/seller", HttpMethod.Post, Json(parameters));
        }

        public static async Task<HttpResponseMessage> ListSellers(BootpayObject bootpay, int? page, int? limit)
        {
            return await bootpay.SendAsync(Query("reseller/seller", "page", page, "limit", limit), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> LookupSeller(BootpayObject bootpay, string providerId)
        {
            return await bootpay.SendAsync("reseller/seller/" + Seg(providerId, nameof(providerId)), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> UpdateSeller(BootpayObject bootpay, string providerId, IDictionary<string, object> parameters)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId));
            if (parameters == null || parameters.Count == 0) throw new ArgumentException("바꿀 값을 하나 이상 넣어주세요.", nameof(parameters));
            return await bootpay.SendAsync(path, HttpMethod.Put, Json(parameters));
        }

        public static async Task<HttpResponseMessage> LookupResellerMe(BootpayObject bootpay)
        {
            return await bootpay.SendAsync("reseller/me", HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> TestDestroyProvider(BootpayObject bootpay, string providerId)
        {
            return await bootpay.SendAsync("reseller/test/seller/" + Seg(providerId, nameof(providerId)), HttpMethod.Delete);
        }

        // ── 프로젝트 ──

        public static async Task<HttpResponseMessage> ListSellerApps(BootpayObject bootpay, string providerId, int? page, int? limit)
        {
            Require(providerId, nameof(providerId));
            return await bootpay.SendAsync(Query("reseller/seller/app", "provider_id", providerId, "page", page, "limit", limit), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> LookupSellerApp(BootpayObject bootpay, string appId)
        {
            return await bootpay.SendAsync("reseller/seller/app/" + Seg(appId, nameof(appId)), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> CreateSellerApp(BootpayObject bootpay, string providerId, IDictionary<string, object> parameters)
        {
            Require(providerId, nameof(providerId));
            var body = Merge(new Dictionary<string, object> { { "provider_id", providerId } }, parameters);
            return await bootpay.SendAsync("reseller/seller/app", HttpMethod.Post, Json(body));
        }

        public static async Task<HttpResponseMessage> RetrySellerAppCommerce(BootpayObject bootpay, string appId)
        {
            return await bootpay.SendAsync("reseller/seller/app/commerce/" + Seg(appId, nameof(appId)), HttpMethod.Put);
        }

        public static async Task<HttpResponseMessage> LookupCommerceWebhook(BootpayObject bootpay, string appId)
        {
            return await bootpay.SendAsync("reseller/seller/app/commerce/" + Seg(appId, nameof(appId)) + "/webhook", HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> UpdateCommerceWebhook(BootpayObject bootpay, string appId, string url, IList<string> events)
        {
            var path = "reseller/seller/app/commerce/" + Seg(appId, nameof(appId)) + "/webhook";
            if (url == null) throw new ArgumentNullException(nameof(url), "웹훅을 끄려면 빈 문자열을 넣어주세요.");
            var body = new Dictionary<string, object> { { "url", url } };
            if (events != null) body["events"] = events;
            return await bootpay.SendAsync(path, HttpMethod.Put, Json(body));
        }

        // ── 결제수단 ──

        public static async Task<HttpResponseMessage> ListSellerAppPaymentMethods(BootpayObject bootpay, string appId)
        {
            return await bootpay.SendAsync("reseller/seller/app/" + Seg(appId, nameof(appId)) + "/payment-methods", HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> ListPgs(BootpayObject bootpay, string pg)
        {
            return await bootpay.SendAsync(Query("reseller/pgs", "pg", pg), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> UpdateSellerAppPaymentLock(BootpayObject bootpay, string appId, bool locked)
        {
            var path = "reseller/seller/app/" + Seg(appId, nameof(appId)) + "/payment-lock";
            return await bootpay.SendAsync(path, HttpMethod.Put, Json(new Dictionary<string, object> { { "locked", locked } }));
        }

        public static async Task<HttpResponseMessage> UpdateSellerPaymentResources(BootpayObject bootpay, string appId, IEnumerable<IDictionary<string, object>> resources)
        {
            var path = "reseller/seller/app/resource/" + Seg(appId, nameof(appId));
            var list = resources?.ToList();
            if (list == null || list.Count == 0) throw new ArgumentException("resources 값이 비어있습니다.", nameof(resources));
            return await bootpay.SendAsync(path, Patch, Json(new Dictionary<string, object> { { "resources", list } }));
        }

        public static async Task<HttpResponseMessage> LookupResellerBilling(BootpayObject bootpay, string sAt, string eAt, int? page, int? limit)
        {
            return await bootpay.SendAsync(Query("reseller/billing", "s_at", sAt, "e_at", eAt, "page", page, "limit", limit), HttpMethod.Get);
        }

        // ── 키 ──

        public static async Task<HttpResponseMessage> ListSellerAppKeyChains(BootpayObject bootpay, string appId)
        {
            return await bootpay.SendAsync("reseller/seller/app/key-chain/" + Seg(appId, nameof(appId)), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> CreateSellerAppKeyChain(BootpayObject bootpay, string appId, string target, string name, IDictionary<string, object> parameters)
        {
            Require(appId, nameof(appId));
            Require(target, nameof(target));
            Require(name, nameof(name));
            var body = Merge(new Dictionary<string, object> { { "app_id", appId }, { "target", target }, { "name", name } }, parameters);
            return await bootpay.SendAsync("reseller/seller/app/key-chain", HttpMethod.Post, Json(body));
        }

        public static async Task<HttpResponseMessage> RevokeSellerAppKeyChain(BootpayObject bootpay, string keyChainId, string appId, string target)
        {
            var path = "reseller/seller/app/key-chain/" + Seg(keyChainId, nameof(keyChainId));
            Require(appId, nameof(appId));
            Require(target, nameof(target));
            return await bootpay.SendAsync(Query(path, "app_id", appId, "target", target), HttpMethod.Delete);
        }

        public static async Task<HttpResponseMessage> ListKeyChainScopes(BootpayObject bootpay, string target)
        {
            Require(target, nameof(target));
            return await bootpay.SendAsync(Query("reseller/scopes", "target", target), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> ReissueSellerAppKeys(BootpayObject bootpay, string appId, string target)
        {
            Require(appId, nameof(appId));
            Require(target, nameof(target));
            var body = new Dictionary<string, object> { { "app_id", appId }, { "target", target } };
            return await bootpay.SendAsync("reseller/seller/app/keys/reissue", HttpMethod.Post, Json(body));
        }

        // ── 초대 ──

        public static async Task<HttpResponseMessage> MemberInvite(BootpayObject bootpay, string appId, string email, IDictionary<string, object> parameters)
        {
            Require(appId, nameof(appId));
            Require(email, nameof(email));
            var body = Merge(new Dictionary<string, object> { { "app_id", appId }, { "email", email } }, parameters);
            return await bootpay.SendAsync("reseller/invite", HttpMethod.Post, Json(body));
        }

        // ── 온보딩 ──

        public static async Task<HttpResponseMessage> CreateOnboardingSession(BootpayObject bootpay, string providerId, string kind, IDictionary<string, object> parameters)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId)) + "/onboarding/session";
            Require(kind, nameof(kind));
            var body = Merge(new Dictionary<string, object> { { "kind", kind } }, parameters);
            return await bootpay.SendAsync(path, HttpMethod.Post, Json(body));
        }

        public static async Task<HttpResponseMessage> ListSellerOnboardings(BootpayObject bootpay, string providerId, string onboardingId)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId)) + "/onboarding";
            return await bootpay.SendAsync(Query(path, "onboarding_id", onboardingId), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> SubmitSellerOnboarding(BootpayObject bootpay, string providerId, IDictionary<string, object> parameters, string idempotencyKey)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId)) + "/onboarding";
            if (parameters == null) throw new ArgumentNullException(nameof(parameters));
            IDictionary<string, string> headers = null;
            if (!string.IsNullOrEmpty(idempotencyKey)) headers = new Dictionary<string, string> { { "Idempotency-Key", idempotencyKey } };
            return await bootpay.SendAsync(path, HttpMethod.Post, Json(parameters), headers);
        }

        public static async Task<HttpResponseMessage> UpdateSellerOnboarding(BootpayObject bootpay, string providerId, string onboardingId, IDictionary<string, object> parameters)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId)) + "/onboarding/" + Seg(onboardingId, nameof(onboardingId));
            if (parameters == null) throw new ArgumentNullException(nameof(parameters));
            return await bootpay.SendAsync(path, HttpMethod.Put, Json(parameters));
        }

        public static async Task<HttpResponseMessage> CreateSellerFileGrant(BootpayObject bootpay, string providerId, string kind, string appId)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId)) + "/files/grant";
            Require(kind, nameof(kind));
            var body = new Dictionary<string, object> { { "kind", kind } };
            if (appId != null) body["app_id"] = appId;
            return await bootpay.SendAsync(path, HttpMethod.Post, Json(body));
        }

        public static async Task<HttpResponseMessage> ListAgreements(BootpayObject bootpay, string codes)
        {
            return await bootpay.SendAsync(Query("reseller/agreements", "codes", codes), HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> ListOnboardingDocuments(BootpayObject bootpay, string providerId, string onboardingId)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId)) + "/onboarding/" + Seg(onboardingId, nameof(onboardingId)) + "/documents";
            return await bootpay.SendAsync(path, HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> DownloadOnboardingDocument(BootpayObject bootpay, string providerId, string onboardingId, string kind)
        {
            var path = "reseller/seller/" + Seg(providerId, nameof(providerId)) + "/onboarding/" + Seg(onboardingId, nameof(onboardingId))
                + "/documents/" + Seg(kind, nameof(kind));
            return await bootpay.SendAsync(path, HttpMethod.Get);
        }

        // ── 리셀러 웹훅 ──

        public static async Task<HttpResponseMessage> LookupResellerWebhook(BootpayObject bootpay)
        {
            return await bootpay.SendAsync("reseller/webhook", HttpMethod.Get);
        }

        public static async Task<HttpResponseMessage> UpdateResellerWebhook(BootpayObject bootpay, string url, IList<string> events, bool? rotateSecret)
        {
            if (url == null) throw new ArgumentNullException(nameof(url), "웹훅을 끄려면 빈 문자열을 넣어주세요.");
            var body = new Dictionary<string, object> { { "url", url } };
            if (events != null) body["events"] = events;
            if (rotateSecret.HasValue) body["rotate_secret"] = rotateSecret.Value;
            return await bootpay.SendAsync("reseller/webhook", HttpMethod.Put, Json(body));
        }

        // ── 알림톡 ──

        public static async Task<HttpResponseMessage> LinkAlimtalkChannel(BootpayObject bootpay, string kspId, IList<string> appIds)
        {
            Require(kspId, nameof(kspId));
            if (appIds == null || appIds.Count == 0) throw new ArgumentException("appIds 값이 비어있습니다.", nameof(appIds));
            var body = new Dictionary<string, object> { { "ksp_id", kspId }, { "app_ids", appIds.ToList() } };
            return await bootpay.SendAsync("reseller/alimtalk/channel/link", HttpMethod.Post, Json(body));
        }
    }
}
