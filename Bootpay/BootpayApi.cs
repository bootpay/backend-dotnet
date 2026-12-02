using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http; 
using System.Threading.Tasks;
using Bootpay.models;
using Bootpay.models.response;
using Bootpay.service;

namespace Bootpay
{
    /// <summary>
    /// Bootpay PG API client.
    /// </summary>
    public class BootpayApi : BootpayObject
    {
        /// <summary>
        /// Creates a Bootpay PG API client using legacy application_id/private_key credentials.
        /// </summary>
        /// <param name="applicationId">Legacy application_id credential.</param>
        /// <param name="privateKey">Legacy private_key credential.</param>
        /// <param name="mode">Bootpay environment mode.</param>
        public BootpayApi(string applicationId, string privateKey, int mode = MODE_PRODUCTION) : base(applicationId: applicationId, privateKey: privateKey, mode: mode) { }

        private BootpayApi(string clientKey, string secretKey, int mode, bool useClientKey) : base(clientKey: clientKey, secretKey: secretKey, mode: mode) { }

        /// <summary>
        /// Creates a Bootpay PG API client using client_key/secret_key credentials.
        /// </summary>
        /// <remarks>
        /// Prefer this factory for new integrations. The legacy constructor remains supported for existing users.
        /// </remarks>
        /// <param name="clientKey">PG client_key credential.</param>
        /// <param name="secretKey">PG secret_key credential.</param>
        /// <param name="mode">Bootpay environment mode.</param>
        /// <returns>A Bootpay PG API client configured with client_key/secret_key credentials.</returns>
        public static BootpayApi WithClientKey(string clientKey, string secretKey, int mode = MODE_PRODUCTION)
        {
            return new BootpayApi(clientKey, secretKey, mode, true);
        }

     


        /* billing */
        public async Task<HttpResponseMessage> GetBillingKey(Subscribe subsribe) {
            return await BillingService.GetBillingKey(this, subsribe);
        }


        public async Task<HttpResponseMessage> LookupBillingKey(String receiptId)
        {
            return await BillingService.LookupBillingKey(this, receiptId);
        }

        public async Task<HttpResponseMessage> LookupBillingKeyByKey(String billingKey)
        {
            return await BillingService.LookupBillingKeyByKey(this, billingKey);
        }

        /// <summary>
        /// 우선순위(순차) 결제 빌링키 조회
        /// </summary>
        /// <param name="widgetKey">위젯 키</param>
        /// <param name="billingKey">빌링키</param>
        /// <param name="userId">조회 대상 회원 ID (서버가 빌링키 소유자 검증에 사용한다)</param>
        public async Task<HttpResponseMessage> LookupSequentialBillingKey(String widgetKey, String billingKey, String userId)
        {
            return await BillingService.LookupSequentialBillingKey(this, widgetKey, billingKey, userId);
        }

        

        public async Task<HttpResponseMessage> DestroyBillingKey(String billing_key) {
            return await BillingService.DestroyBillingKey(this, billing_key);
        }

        public async Task<HttpResponseMessage> RequestSubscribe(SubscribePayload payload) {
            return await BillingService.RequestSubscribe(this, payload);
        }

        public async Task<HttpResponseMessage> ReserveSubscribe(SubscribePayload payload) {
            return await BillingService.ReserveSubscribe(this, payload);
        }

        public async Task<HttpResponseMessage> ReserveCancelSubscribe(string reserveId) {
            return await BillingService.ReserveCancelSubscribe(this, reserveId);
        }

        /* cancel */
        public async Task<HttpResponseMessage> ReceiptCancel(Cancel cancel) {
            return await CancelService.ReceiptCancel(this, cancel);
        }

        /* easy */
        public async Task<HttpResponseMessage> GetUserToken(UserToken userToken) {
            return await EasyService.GetUserToken(this, userToken);
        }

        /* link */
        public async Task<HttpResponseMessage> RequestPayment(Payload paylod)
        {
            return await LinkService.RequestPayment(this, paylod);
        }

        /* submit */
        public async Task<HttpResponseMessage> Confirm(string receiptId)
        {
            return await ConfirmService.Confirm(this, receiptId);
        }

        /* verification */
        public async Task<HttpResponseMessage> GetReceipt(string receiptId)
        {
            return await VerificationService.GetReceipt(this, receiptId);
        }

        public async Task<HttpResponseMessage> Certificate(string receiptId)
        {
            return await VerificationService.Certificate(this, receiptId);
        }

        public async Task<HttpResponseMessage> PutShippingStart(Shipping shipping)
        {
            return await EscrowService.PutShippingStart(this, shipping);
        }

        public async Task<HttpResponseMessage> RequestCashReceiptByBootpay(CashReceipt cashReceipt)
        {
            return await CashReceiptService.RequestCashReceiptByBootpay(this, cashReceipt);
        }

        public async Task<HttpResponseMessage> RequestCashReceiptCancelByBootpay(Cancel cancel)
        {
            return await CashReceiptService.RequestCashReceiptCancelByBootpay(this, cancel);
        }

        public async Task<HttpResponseMessage> RequestCashReceipt(CashReceipt cashReceipt)
        {
            return await CashReceiptService.RequestCashReceipt(this, cashReceipt);
        }

        public async Task<HttpResponseMessage> RequestCashReceiptCancel(Cancel cancel)
        {
            return await CashReceiptService.RequestCashReceiptCancel(this, cancel);
        }

        public async Task<HttpResponseMessage> RequestAuthentication(Authentication authentication)
        {
            return await AuthService.RequestAuthentication(this, authentication);
        }

        public async Task<HttpResponseMessage> ConfirmAuthentication(AuthenticationParams authParams)
        {
            return await AuthService.ConfirmAuthentication(this, authParams);
        }

        public async Task<HttpResponseMessage> RealarmAuthentication(AuthenticationParams authParams)
        {
            return await AuthService.RealarmAuthentication(this, authParams);
        }

        public async Task<HttpResponseMessage> ReserveSubscribeLookup(string reserveId)
        {
            return await BillingService.ReserveSubscribeLookup(this, reserveId);
        }
        

        public async Task<HttpResponseMessage> GetBillingKeyTransfer(Subscribe subscribe)
        {
            return await BillingService.GetBillingKeyTransfer(this, subscribe);
        }

        public async Task<HttpResponseMessage> PublishBillingKeyTransfer(string receiptId)
        {
            return await BillingService.PublishBillingKeyTransfer(this, receiptId);
        }

        /* reseller (marketplace) — 리셀러 본인 키(WithClientKey)로 부른다.
         * parameters 딕셔너리는 넘긴 키만 보낸다(null 값도 그대로). 바꾸지 않을 키는 넣지 않는다. */

        /// <summary>POST reseller/seller — 하위 가맹점 생성 (primary_key · company_name · email 필수). 타임아웃 15초 이상 권장.</summary>
        public async Task<HttpResponseMessage> CreateSeller(IDictionary<string, object> parameters)
        {
            return await ResellerService.CreateSeller(this, parameters);
        }

        /// <summary>GET reseller/seller — 하위 가맹점 목록. null 인 값은 보내지 않는다.</summary>
        public async Task<HttpResponseMessage> ListSellers(int? page = null, int? limit = null)
        {
            return await ResellerService.ListSellers(this, page, limit);
        }

        /// <summary>GET reseller/seller/{provider_id}</summary>
        public async Task<HttpResponseMessage> LookupSeller(string providerId)
        {
            return await ResellerService.LookupSeller(this, providerId);
        }

        /// <summary>PUT reseller/seller/{provider_id} — 넘긴 키만 바뀐다. null 이나 빈 문자열은 그 값을 비운다.</summary>
        public async Task<HttpResponseMessage> UpdateSeller(string providerId, IDictionary<string, object> parameters)
        {
            return await ResellerService.UpdateSeller(this, providerId, parameters);
        }

        /// <summary>GET reseller/me — 리셀러 본인 계약·웹훅·키 현황.</summary>
        public async Task<HttpResponseMessage> LookupResellerMe()
        {
            return await ResellerService.LookupResellerMe(this);
        }

        /// <summary>GET reseller/seller/app?provider_id=&amp;page=&amp;limit=</summary>
        public async Task<HttpResponseMessage> ListSellerApps(string providerId, int? page = null, int? limit = null)
        {
            return await ResellerService.ListSellerApps(this, providerId, page, limit);
        }

        /// <summary>GET reseller/seller/app/{app_id}</summary>
        public async Task<HttpResponseMessage> LookupSellerApp(string appId)
        {
            return await ResellerService.LookupSellerApp(this, appId);
        }

        /// <summary>POST reseller/seller/app — parameters: name · desc · unit · real · timezone · resources (모두 선택). 타임아웃 15초 이상 권장.</summary>
        public async Task<HttpResponseMessage> CreateSellerApp(string providerId, IDictionary<string, object> parameters = null)
        {
            return await ResellerService.CreateSellerApp(this, providerId, parameters);
        }

        /// <summary>PUT reseller/seller/app/commerce/{app_id} — 커머스 프로젝트 생성 재시도 (본문 없음, 멱등).</summary>
        public async Task<HttpResponseMessage> RetrySellerAppCommerce(string appId)
        {
            return await ResellerService.RetrySellerAppCommerce(this, appId);
        }

        /// <summary>GET reseller/seller/app/commerce/{app_id}/webhook</summary>
        public async Task<HttpResponseMessage> LookupCommerceWebhook(string appId)
        {
            return await ResellerService.LookupCommerceWebhook(this, appId);
        }

        /// <summary>PUT reseller/seller/app/commerce/{app_id}/webhook — url 은 항상 보낸다(빈 문자열이면 끈다). events 가 null 이면 보내지 않는다.</summary>
        public async Task<HttpResponseMessage> UpdateCommerceWebhook(string appId, string url, IList<string> events = null)
        {
            return await ResellerService.UpdateCommerceWebhook(this, appId, url, events);
        }

        /// <summary>GET reseller/seller/app/{app_id}/payment-methods</summary>
        public async Task<HttpResponseMessage> ListSellerAppPaymentMethods(string appId)
        {
            return await ResellerService.ListSellerAppPaymentMethods(this, appId);
        }

        /// <summary>GET reseller/pgs?pg=</summary>
        public async Task<HttpResponseMessage> ListPgs(string pg = null)
        {
            return await ResellerService.ListPgs(this, pg);
        }

        /// <summary>PUT reseller/seller/app/{app_id}/payment-lock</summary>
        public async Task<HttpResponseMessage> UpdateSellerAppPaymentLock(string appId, bool locked)
        {
            return await ResellerService.UpdateSellerAppPaymentLock(this, appId, locked);
        }

        /// <summary>GET reseller/billing?s_at=&amp;e_at=&amp;page=&amp;limit= — 알림톡 이용료 잔액·대납 현황.</summary>
        public async Task<HttpResponseMessage> LookupResellerBilling(string sAt = null, string eAt = null, int? page = null, int? limit = null)
        {
            return await ResellerService.LookupResellerBilling(this, sAt, eAt, page, limit);
        }

        /// <summary>GET reseller/seller/app/key-chain/{app_id}</summary>
        public async Task<HttpResponseMessage> ListSellerAppKeyChains(string appId)
        {
            return await ResellerService.ListSellerAppKeyChains(this, appId);
        }

        /// <summary>POST reseller/seller/app/key-chain — target: pg · commerce. parameters: is_supervisor · api_scopes · expires_at (선택).</summary>
        public async Task<HttpResponseMessage> CreateSellerAppKeyChain(string appId, string target, string name, IDictionary<string, object> parameters = null)
        {
            return await ResellerService.CreateSellerAppKeyChain(this, appId, target, name, parameters);
        }

        /// <summary>DELETE reseller/seller/app/key-chain/{key_chain_id}?app_id=&amp;target=</summary>
        public async Task<HttpResponseMessage> RevokeSellerAppKeyChain(string keyChainId, string appId, string target)
        {
            return await ResellerService.RevokeSellerAppKeyChain(this, keyChainId, appId, target);
        }

        /// <summary>GET reseller/scopes?target=</summary>
        public async Task<HttpResponseMessage> ListKeyChainScopes(string target)
        {
            return await ResellerService.ListKeyChainScopes(this, target);
        }

        /// <summary>POST reseller/seller/app/keys/reissue — 기존 키는 즉시 차단된다.</summary>
        public async Task<HttpResponseMessage> ReissueSellerAppKeys(string appId, string target)
        {
            return await ResellerService.ReissueSellerAppKeys(this, appId, target);
        }

        /// <summary>PATCH reseller/seller/app/resource/{app_id} — 같은 pg+method 의 resource 는 통째로 덮어쓴다.</summary>
        public async Task<HttpResponseMessage> UpdateSellerPaymentResources(string appId, IEnumerable<IDictionary<string, object>> resources)
        {
            return await ResellerService.UpdateSellerPaymentResources(this, appId, resources);
        }

        /// <summary>POST reseller/invite — parameters: level · provider_level (선택). invite_type 은 보내지 않는다.</summary>
        public async Task<HttpResponseMessage> MemberInvite(string appId, string email, IDictionary<string, object> parameters = null)
        {
            return await ResellerService.MemberInvite(this, appId, email, parameters);
        }

        /// <summary>POST reseller/seller/{provider_id}/onboarding/session — kind 는 pg_join.</summary>
        public async Task<HttpResponseMessage> CreateOnboardingSession(string providerId, string kind, IDictionary<string, object> parameters = null)
        {
            return await ResellerService.CreateOnboardingSession(this, providerId, kind, parameters);
        }

        /// <summary>GET reseller/seller/{provider_id}/onboarding?onboarding_id=</summary>
        public async Task<HttpResponseMessage> ListSellerOnboardings(string providerId, string onboardingId = null)
        {
            return await ResellerService.ListSellerOnboardings(this, providerId, onboardingId);
        }

        /// <summary>POST reseller/seller/{provider_id}/onboarding — idempotencyKey 는 Idempotency-Key 헤더로 보낸다.</summary>
        public async Task<HttpResponseMessage> SubmitSellerOnboarding(string providerId, IDictionary<string, object> parameters, string idempotencyKey = null)
        {
            return await ResellerService.SubmitSellerOnboarding(this, providerId, parameters, idempotencyKey);
        }

        /// <summary>PUT reseller/seller/{provider_id}/onboarding/{onboarding_id} — 넘긴 칸만 바뀐다.</summary>
        public async Task<HttpResponseMessage> UpdateSellerOnboarding(string providerId, string onboardingId, IDictionary<string, object> parameters)
        {
            return await ResellerService.UpdateSellerOnboarding(this, providerId, onboardingId, parameters);
        }

        /// <summary>POST reseller/seller/{provider_id}/files/grant — kind 는 business_license.</summary>
        public async Task<HttpResponseMessage> CreateSellerFileGrant(string providerId, string kind, string appId = null)
        {
            return await ResellerService.CreateSellerFileGrant(this, providerId, kind, appId);
        }

        /// <summary>GET reseller/agreements?codes= — codes 는 쉼표 구분. 응답 본문은 최상위 배열이다.</summary>
        public async Task<HttpResponseMessage> ListAgreements(string codes = null)
        {
            return await ResellerService.ListAgreements(this, codes);
        }

        /// <summary>GET reseller/seller/{provider_id}/onboarding/{onboarding_id}/documents</summary>
        public async Task<HttpResponseMessage> ListOnboardingDocuments(string providerId, string onboardingId)
        {
            return await ResellerService.ListOnboardingDocuments(this, providerId, onboardingId);
        }

        /// <summary>
        /// GET reseller/seller/{provider_id}/onboarding/{onboarding_id}/documents/{kind}.
        /// 성공하면 본문이 파일 바이트다 — Content.ReadAsByteArrayAsync(), Content.Headers.ContentType, Content.Headers.ContentDisposition 로 읽는다. 실패는 JSON 오류.
        /// 2xx 라도 Content-Type 이 JSON 이면 파일이 아니라 오류 본문이다 — 바이트로 저장하기 전에 Content-Type 을 확인한다.
        /// </summary>
        public async Task<HttpResponseMessage> DownloadOnboardingDocument(string providerId, string onboardingId, string kind)
        {
            return await ResellerService.DownloadOnboardingDocument(this, providerId, onboardingId, kind);
        }

        /// <summary>GET reseller/webhook</summary>
        public async Task<HttpResponseMessage> LookupResellerWebhook()
        {
            return await ResellerService.LookupResellerWebhook(this);
        }

        /// <summary>PUT reseller/webhook — 보낸 값으로 설정 전체를 바꾼다. 비밀만 교체할 때도 지금 url·events 를 함께 넘긴다. url 이 null 이면 예외(빈 문자열이면 끈다).</summary>
        public async Task<HttpResponseMessage> UpdateResellerWebhook(string url, IList<string> events = null, bool? rotateSecret = null)
        {
            return await ResellerService.UpdateResellerWebhook(this, url, events, rotateSecret);
        }

        /// <summary>POST reseller/alimtalk/channel/link</summary>
        public async Task<HttpResponseMessage> LinkAlimtalkChannel(string kspId, IList<string> appIds)
        {
            return await ResellerService.LinkAlimtalkChannel(this, kspId, appIds);
        }

        /// <summary>DELETE reseller/test/seller/{provider_id} — 개발 환경 전용. 성공 응답은 본문 없는 200.</summary>
        public async Task<HttpResponseMessage> TestDestroyProvider(string providerId)
        {
            return await ResellerService.TestDestroyProvider(this, providerId);
        }

        /* wallet */
        /// <summary>
        /// 사용자 지갑 목록 조회.
        /// </summary>
        [Obsolete("다음 메이저 버전에서 제거 예정. wallet 엔드포인트는 폐기 예정이며, 결제는 Request::PaymentController#create 의 wallet_id + user_token 으로 처리됩니다.")]
        public async Task<HttpResponseMessage> GetUserWallets(string userId, bool sandbox)
        {
            return await WalletService.GetUserWallets(this, userId, sandbox);
        }

    }
}
