using System.Reflection;
using System.Text;
using Newtonsoft.Json.Linq;
using Xunit;

namespace Bootpay.Tests.Wire
{
    /// <summary>
    /// 마켓플레이스(리셀러) API 34개 — 요청 모양 검증 (네트워크 불필요).
    /// </summary>
    public class ResellerWireTest : IDisposable
    {
        private readonly MockServer _server;
        private readonly BootpayApi _api;

        public ResellerWireTest()
        {
            _server = new MockServer();
            _api = BootpayApi.WithClientKey("reseller_ck", "reseller_sk");
            typeof(BootpayObject).GetField("_baseUrl", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(_api, _server.BaseUrl + "v2/");
        }

        public void Dispose() => _server.Dispose();

        private RecordedRequest Assert_(string method, string pathAndQuery)
        {
            var req = _server.LastRequest;
            Assert.Equal(method, req.Method);
            Assert.Equal("/v2/" + pathAndQuery, req.PathAndQuery);
            var basic = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("reseller_ck:reseller_sk"));
            Assert.Equal(basic, req.Headers["Authorization"]);
            return req;
        }

        private static void NoBody(RecordedRequest req) => Assert.Equal("", req.Body);

        private static void BodyEquals(RecordedRequest req, string expectedJson)
        {
            Assert.True(JToken.DeepEquals(JObject.Parse(expectedJson), JObject.Parse(req.Body)), req.Body);
        }

        // ── 가맹점 ──

        [Fact]
        public async Task CreateSeller()
        {
            await _api.CreateSeller(new Dictionary<string, object>
            {
                ["primary_key"] = "pk_1",
                ["company_name"] = "셀러",
                ["email"] = "a@b.com",
                ["resources"] = new[] { new Dictionary<string, object> { ["pg"] = "nicepay", ["method"] = "card", ["sandbox"] = true } }
            });
            var req = Assert_("POST", "reseller/seller");
            BodyEquals(req, "{\"primary_key\":\"pk_1\",\"company_name\":\"셀러\",\"email\":\"a@b.com\",\"resources\":[{\"pg\":\"nicepay\",\"method\":\"card\",\"sandbox\":true}]}");
        }

        [Fact]
        public async Task ListSellers()
        {
            await _api.ListSellers();
            NoBody(Assert_("GET", "reseller/seller"));
            await _api.ListSellers(page: 2);
            Assert_("GET", "reseller/seller?page=2");
        }

        [Fact]
        public async Task LookupSeller_EscapesPath()
        {
            await _api.LookupSeller("prov 1/x");
            NoBody(Assert_("GET", "reseller/seller/prov%201%2Fx"));
        }

        [Fact]
        public async Task PathIds_BlankIsRejected()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => _api.LookupSeller(" "));
            await Assert.ThrowsAsync<ArgumentException>(() => _api.LookupSeller("\t\n"));
            await Assert.ThrowsAsync<ArgumentException>(() => _api.LookupSellerApp(""));
            await Assert.ThrowsAsync<ArgumentException>(() => _api.DownloadOnboardingDocument("p1", "ob1", "  "));
            Assert.Empty(_server.Requests);
        }

        [Fact]
        public async Task UpdateSeller_SendsOnlyGivenKeysIncludingNull()
        {
            await _api.UpdateSeller("p1", new Dictionary<string, object> { ["homepage"] = "https://x.com", ["biz_tel"] = null! });
            var req = Assert_("PUT", "reseller/seller/p1");
            BodyEquals(req, "{\"homepage\":\"https://x.com\",\"biz_tel\":null}");
            await Assert.ThrowsAsync<ArgumentException>(() => _api.UpdateSeller("p1", new Dictionary<string, object>()));
        }

        [Fact]
        public async Task LookupResellerMe()
        {
            await _api.LookupResellerMe();
            NoBody(Assert_("GET", "reseller/me"));
        }

        [Fact]
        public async Task TestDestroyProvider_EmptyBody200IsSuccess()
        {
            _server.ResponseBytes = Array.Empty<byte>();
            _server.ResponseContentType = null;
            var res = await _api.TestDestroyProvider("p1");
            NoBody(Assert_("DELETE", "reseller/test/seller/p1"));
            Assert.True(res.IsSuccessStatusCode);
            Assert.Equal("", await res.Content.ReadAsStringAsync());
        }

        // ── 프로젝트 ──

        [Fact]
        public async Task ListSellerApps()
        {
            await _api.ListSellerApps("p1");
            NoBody(Assert_("GET", "reseller/seller/app?provider_id=p1"));
            await _api.ListSellerApps("p1", 1, 50);
            Assert_("GET", "reseller/seller/app?provider_id=p1&page=1&limit=50");
            await Assert.ThrowsAsync<ArgumentException>(() => _api.ListSellerApps(null!));
        }

        [Fact]
        public async Task LookupSellerApp()
        {
            await _api.LookupSellerApp("app1");
            NoBody(Assert_("GET", "reseller/seller/app/app1"));
        }

        [Fact]
        public async Task CreateSellerApp_DoesNotForceDefaults()
        {
            await _api.CreateSellerApp("p1");
            BodyEquals(Assert_("POST", "reseller/seller/app"), "{\"provider_id\":\"p1\"}");
            await _api.CreateSellerApp("p1", new Dictionary<string, object> { ["name"] = "앱", ["real"] = "실물" });
            BodyEquals(_server.LastRequest, "{\"provider_id\":\"p1\",\"name\":\"앱\",\"real\":\"실물\"}");
        }

        [Fact]
        public async Task RetrySellerAppCommerce()
        {
            await _api.RetrySellerAppCommerce("app1");
            NoBody(Assert_("PUT", "reseller/seller/app/commerce/app1"));
        }

        [Fact]
        public async Task LookupCommerceWebhook()
        {
            await _api.LookupCommerceWebhook("app1");
            NoBody(Assert_("GET", "reseller/seller/app/commerce/app1/webhook"));
        }

        [Fact]
        public async Task UpdateCommerceWebhook_KeepsEmptyUrl()
        {
            await _api.UpdateCommerceWebhook("app1", "");
            BodyEquals(Assert_("PUT", "reseller/seller/app/commerce/app1/webhook"), "{\"url\":\"\"}");
            await _api.UpdateCommerceWebhook("app1", "https://hook", new List<string> { "order.done" });
            BodyEquals(_server.LastRequest, "{\"url\":\"https://hook\",\"events\":[\"order.done\"]}");
            await Assert.ThrowsAsync<ArgumentNullException>(() => _api.UpdateCommerceWebhook("app1", null!));
        }

        // ── 결제수단 ──

        [Fact]
        public async Task ListSellerAppPaymentMethods()
        {
            await _api.ListSellerAppPaymentMethods("app1");
            NoBody(Assert_("GET", "reseller/seller/app/app1/payment-methods"));
        }

        [Fact]
        public async Task ListPgs()
        {
            await _api.ListPgs();
            NoBody(Assert_("GET", "reseller/pgs"));
            await _api.ListPgs("nicepay");
            Assert_("GET", "reseller/pgs?pg=nicepay");
            await _api.ListPgs("");
            Assert_("GET", "reseller/pgs");
        }

        [Fact]
        public async Task UpdateSellerAppPaymentLock()
        {
            await _api.UpdateSellerAppPaymentLock("app1", false);
            BodyEquals(Assert_("PUT", "reseller/seller/app/app1/payment-lock"), "{\"locked\":false}");
        }

        [Fact]
        public async Task UpdateSellerPaymentResources_UsesPatch()
        {
            var resources = new List<IDictionary<string, object>>
            {
                new Dictionary<string, object> { ["pg"] = "nicepay", ["method"] = "card", ["status"] = "off" }
            };
            await _api.UpdateSellerPaymentResources("app1", resources);
            BodyEquals(Assert_("PATCH", "reseller/seller/app/resource/app1"),
                "{\"resources\":[{\"pg\":\"nicepay\",\"method\":\"card\",\"status\":\"off\"}]}");
        }

        [Fact]
        public async Task UpdateSellerPaymentResources_AcceptsListOfDictionary()
        {
            // List<Dictionary<...>> 를 변환 없이 그대로 넘길 수 있어야 한다 (컴파일이 곧 검증)
            var resources = new List<Dictionary<string, object>>
            {
                new Dictionary<string, object> { ["pg"] = "nicepay", ["method"] = "card", ["status"] = "off" }
            };
            await _api.UpdateSellerPaymentResources("app1", resources);
            BodyEquals(Assert_("PATCH", "reseller/seller/app/resource/app1"),
                "{\"resources\":[{\"pg\":\"nicepay\",\"method\":\"card\",\"status\":\"off\"}]}");
            await Assert.ThrowsAsync<ArgumentException>(() => _api.UpdateSellerPaymentResources("app1", new List<Dictionary<string, object>>()));
        }

        [Fact]
        public async Task LookupResellerBilling()
        {
            await _api.LookupResellerBilling();
            NoBody(Assert_("GET", "reseller/billing"));
            await _api.LookupResellerBilling(sAt: "2026-11-01", limit: 100);
            Assert_("GET", "reseller/billing?s_at=2026-11-01&limit=100");
            await _api.LookupResellerBilling(sAt: "", eAt: "");
            Assert_("GET", "reseller/billing");
        }

        // ── 키 ──

        [Fact]
        public async Task ListSellerAppKeyChains()
        {
            await _api.ListSellerAppKeyChains("app1");
            NoBody(Assert_("GET", "reseller/seller/app/key-chain/app1"));
        }

        [Fact]
        public async Task CreateSellerAppKeyChain()
        {
            await _api.CreateSellerAppKeyChain("app1", "pg", "server", new Dictionary<string, object> { ["api_scopes"] = new[] { "s1" } });
            BodyEquals(Assert_("POST", "reseller/seller/app/key-chain"),
                "{\"app_id\":\"app1\",\"target\":\"pg\",\"name\":\"server\",\"api_scopes\":[\"s1\"]}");
        }

        [Fact]
        public async Task RevokeSellerAppKeyChain()
        {
            await _api.RevokeSellerAppKeyChain("kc1", "app1", "commerce");
            NoBody(Assert_("DELETE", "reseller/seller/app/key-chain/kc1?app_id=app1&target=commerce"));
            await Assert.ThrowsAsync<ArgumentException>(() => _api.RevokeSellerAppKeyChain("kc1", "app1", null!));
        }

        [Fact]
        public async Task ListKeyChainScopes()
        {
            await _api.ListKeyChainScopes("pg");
            NoBody(Assert_("GET", "reseller/scopes?target=pg"));
            await Assert.ThrowsAsync<ArgumentException>(() => _api.ListKeyChainScopes(""));
        }

        [Fact]
        public async Task ReissueSellerAppKeys()
        {
            await _api.ReissueSellerAppKeys("app1", "commerce");
            BodyEquals(Assert_("POST", "reseller/seller/app/keys/reissue"), "{\"app_id\":\"app1\",\"target\":\"commerce\"}");
            await Assert.ThrowsAsync<ArgumentException>(() => _api.ReissueSellerAppKeys("app1", null!));
            await Assert.ThrowsAsync<ArgumentException>(() => _api.ReissueSellerAppKeys(null!, "pg"));
        }

        // ── 초대 ──

        [Fact]
        public async Task MemberInvite_NoInviteTypeByDefault()
        {
            await _api.MemberInvite("app1", "a@b.com");
            BodyEquals(Assert_("POST", "reseller/invite"), "{\"app_id\":\"app1\",\"email\":\"a@b.com\"}");
            await _api.MemberInvite("app1", "a@b.com", new Dictionary<string, object> { ["level"] = "manager", ["provider_level"] = "none" });
            BodyEquals(_server.LastRequest, "{\"app_id\":\"app1\",\"email\":\"a@b.com\",\"level\":\"manager\",\"provider_level\":\"none\"}");
        }

        // ── 온보딩 ──

        [Fact]
        public async Task CreateOnboardingSession()
        {
            await _api.CreateOnboardingSession("p1", "pg_join", new Dictionary<string, object> { ["allowed_pgs"] = new[] { "nicepay" } });
            BodyEquals(Assert_("POST", "reseller/seller/p1/onboarding/session"), "{\"kind\":\"pg_join\",\"allowed_pgs\":[\"nicepay\"]}");
        }

        [Fact]
        public async Task ListSellerOnboardings()
        {
            await _api.ListSellerOnboardings("p1");
            NoBody(Assert_("GET", "reseller/seller/p1/onboarding"));
            await _api.ListSellerOnboardings("p1", "ob1");
            Assert_("GET", "reseller/seller/p1/onboarding?onboarding_id=ob1");
            await _api.ListSellerOnboardings("p1", "");
            Assert_("GET", "reseller/seller/p1/onboarding");
        }

        [Fact]
        public async Task SubmitSellerOnboarding_IdempotencyHeader()
        {
            await _api.SubmitSellerOnboarding("p1", new Dictionary<string, object> { ["pg_alias"] = "nicepay", ["seller_type"] = 4 });
            var req = Assert_("POST", "reseller/seller/p1/onboarding");
            BodyEquals(req, "{\"pg_alias\":\"nicepay\",\"seller_type\":4}");
            Assert.False(req.Headers.ContainsKey("Idempotency-Key"));

            await _api.SubmitSellerOnboarding("p1", new Dictionary<string, object> { ["pg_alias"] = "nicepay" }, "idem-1");
            Assert.Equal("idem-1", _server.LastRequest.Headers["Idempotency-Key"]);
        }

        [Fact]
        public async Task UpdateSellerOnboarding()
        {
            await _api.UpdateSellerOnboarding("p1", "ob1", new Dictionary<string, object> { ["agreements"] = new object[0], ["remove_business_license"] = true });
            var req = Assert_("PUT", "reseller/seller/p1/onboarding/ob1");
            BodyEquals(req, "{\"agreements\":[],\"remove_business_license\":true}");
            Assert.False(req.Headers.ContainsKey("Idempotency-Key"));
        }

        [Fact]
        public async Task CreateSellerFileGrant()
        {
            await _api.CreateSellerFileGrant("p1", "business_license");
            BodyEquals(Assert_("POST", "reseller/seller/p1/files/grant"), "{\"kind\":\"business_license\"}");
            await _api.CreateSellerFileGrant("p1", "business_license", "app1");
            BodyEquals(_server.LastRequest, "{\"kind\":\"business_license\",\"app_id\":\"app1\"}");
        }

        [Fact]
        public async Task ListAgreements_TopLevelArray()
        {
            _server.ResponseBody = "[{\"code\":\"pg_terms\",\"version\":3}]";
            var res = await _api.ListAgreements("pg_terms,privacy_third_party");
            NoBody(Assert_("GET", "reseller/agreements?codes=pg_terms%2Cprivacy_third_party"));
            Assert.Single(JArray.Parse(await res.Content.ReadAsStringAsync()));
            await _api.ListAgreements();
            Assert_("GET", "reseller/agreements");
            await _api.ListAgreements("");
            Assert_("GET", "reseller/agreements");
        }

        [Fact]
        public async Task ListOnboardingDocuments()
        {
            await _api.ListOnboardingDocuments("p1", "ob1");
            NoBody(Assert_("GET", "reseller/seller/p1/onboarding/ob1/documents"));
        }

        [Fact]
        public async Task DownloadOnboardingDocument_ReturnsBytes()
        {
            var pdf = new byte[] { 0x25, 0x50, 0x44, 0x46, 0xff, 0x00 };
            _server.ResponseBytes = pdf;
            _server.ResponseContentType = "application/pdf";
            _server.ResponseHeaders["Content-Disposition"] = "inline; filename=\"license.pdf\"";

            var res = await _api.DownloadOnboardingDocument("p1", "ob1", "business_license");
            NoBody(Assert_("GET", "reseller/seller/p1/onboarding/ob1/documents/business_license"));
            Assert.Equal(pdf, await res.Content.ReadAsByteArrayAsync());
            Assert.Equal("application/pdf", res.Content.Headers.ContentType?.MediaType);
            Assert.Equal("license.pdf", res.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        }

        // ── 리셀러 웹훅 ──

        [Fact]
        public async Task LookupResellerWebhook()
        {
            await _api.LookupResellerWebhook();
            NoBody(Assert_("GET", "reseller/webhook"));
        }

        [Fact]
        public async Task UpdateResellerWebhook()
        {
            await _api.UpdateResellerWebhook("https://hook", new List<string> { "seller.activated" }, true);
            BodyEquals(Assert_("PUT", "reseller/webhook"),
                "{\"url\":\"https://hook\",\"events\":[\"seller.activated\"],\"rotate_secret\":true}");
            await _api.UpdateResellerWebhook("");
            BodyEquals(_server.LastRequest, "{\"url\":\"\"}");

            var before = _server.LastRequest;
            await Assert.ThrowsAsync<ArgumentNullException>(() => _api.UpdateResellerWebhook(null!));
            await Assert.ThrowsAsync<ArgumentNullException>(() => _api.UpdateResellerWebhook(null!, rotateSecret: true));
            Assert.Same(before, _server.LastRequest);
        }

        // ── 알림톡 ──

        [Fact]
        public async Task LinkAlimtalkChannel()
        {
            await _api.LinkAlimtalkChannel("ksp1", new List<string> { "app1", "app2" });
            BodyEquals(Assert_("POST", "reseller/alimtalk/channel/link"), "{\"ksp_id\":\"ksp1\",\"app_ids\":[\"app1\",\"app2\"]}");
        }
    }
}
