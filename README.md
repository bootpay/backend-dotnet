# Bootpay ASP.NET 패키지

Bootpay 패키지는 ASP.NET 언어로 작성된 어플리케이션, 프레임워크 등에서 사용가능합니다.
.NET Standard 2.0 이상부터 지원합니다.

> 개발/테스트 프로젝트는 .NET 9 SDK 기준으로 검증합니다. 패키지 본체(`Bootpay`)는 `netstandard2.0` 타겟을 유지하므로 기존 .NET Framework/.NET Core 사용자 호환성을 보존합니다.


> 권장 인증 방식은 `client_key/secret_key`입니다. 기존 `application_id/private_key` 생성자도 하위 호환을 위해 계속 동작합니다.

* PG 결제창 연동은 클라이언트 라이브러리에서 수행됩니다. (Javascript, Android, iOS, React Native, Flutter 등)
* 결제 검증 및 취소, 빌링키 발급, 본인인증 등의 수행은 서버사이드에서 진행됩니다. (Java, PHP, Python, Ruby, Node.js, Go, ASP.NET 등)

- [PG API 사용하기](#사용하기)
  - [1. 토큰 발급](#1-토큰-발급)
  - [2. 결제 단건 조회](#2-결제-단건-조회)
  - [3. 결제 취소 (전액 취소 / 부분 취소)](#3-결제-취소-전액-취소--부분-취소)
  - [4. 자동/빌링/정기 결제](#4-자동빌링정기-결제)
    - [4-1. 카드 빌링키 발급](#4-1-카드-빌링키-발급)
    - [4-2. 계좌 빌링키 발급](#4-2-계좌-빌링키-발급)
    - [4-3. 결제 요청하기](#4-3-결제-요청하기)
    - [4-4. 결제 예약하기](#4-4-결제-예약하기)
    - [4-5. 예약 조회하기](#4-5-예약-조회하기)
    - [4-6. 예약 취소하기](#4-6-예약-취소하기)
    - [4-7. 빌링키 삭제하기](#4-7-빌링키-삭제하기)
    - [4-8. 빌링키 조회하기](#4-8-빌링키-조회하기)
  - [5. 회원 토큰 발급요청](#5-회원-토큰-발급요청)
  - [6. 서버 승인 요청](#6-서버-승인-요청)
  - [7. 본인 인증 결과 조회](#7-본인-인증-결과-조회)
  - [8. 에스크로 이용시 PG사로 배송정보 보내기](#8-에스크로-이용시-pg사로-배송정보-보내기)
  - [9-1. 현금영수증 발행하기](#9-1-현금영수증-발행하기)
  - [9-2. 현금영수증 발행 취소](#9-2-현금영수증-발행-취소)
  - [9-3. 별건 현금영수증 발행](#9-3-별건-현금영수증-발행)
  - [9-4. 별건 현금영수증 발행 취소](#9-4-별건-현금영수증-발행-취소)
- [Commerce API 사용하기](#10-commerce-api)
  - [10-1. Commerce API 초기화](#10-1-commerce-api-초기화)
  - [10-2. 사용자 관리](#10-2-사용자-관리)
  - [10-3. 상품 관리](#10-3-상품-관리)
  - [10-4. 주문 관리](#10-4-주문-관리)
  - [10-5. 정기구독 관리](#10-5-정기구독-관리)
  - [10-6. 청구서 관리](#10-6-청구서-관리)
  - [10-7. 알림톡](#10-7-알림톡)
  - [10-8. 게시판](#10-8-게시판)
  - [10-9. 뱅크알람 입금대기](#10-9-뱅크알람-입금대기-무통장-입금-자동-확인)
  - [10-10. 입점사 지급 요청](#10-10-입점사-지급-요청)
- [11. 마켓플레이스(리셀러) API](#11-마켓플레이스리셀러-api)
- [Example 프로젝트](#example-프로젝트)
- [Documentation](#documentation)
- [기술문의](#기술문의)
- [License](#license)


## Nuget 이용하여 설치하기  
1. 솔루션 탐색기(Solution Explorer) 열기 
2. 만드신 솔루션 프로젝트 우클릭 
3. Manage Nuget Packages 클릭 
4. Bootpay 검색 
5. Bootpay 클릭 후 설치 
 

## 환경변수 설정

예제와 테스트는 각 SDK 루트의 `.env` 파일을 우선 읽습니다. 먼저 `.env.example`을 복사한 뒤 필요한 키만 변경하세요. `.env`는 gitignore 처리되어 커밋되지 않습니다.

```bash
cp .env.example .env
# BOOTPAY_ENV=production 또는 development
```

주요 변수:

```env
BOOTPAY_ENV=production
BOOTPAY_PG_CLIENT_KEY_PROD=...
BOOTPAY_PG_SECRET_KEY_PROD=...
BOOTPAY_PG_CLIENT_KEY_DEV=...
BOOTPAY_PG_SECRET_KEY_DEV=...
BOOTPAY_COMMERCE_CLIENT_KEY_PROD=...
BOOTPAY_COMMERCE_SECRET_KEY_PROD=...
BOOTPAY_COMMERCE_CLIENT_KEY_PROD=...
BOOTPAY_COMMERCE_SECRET_KEY_PROD=...
```

변수가 없으면 SDK 테스트용 기본값(NodeJS 기준 ck/sk)으로 fallback 합니다.

# 사용하기 
BootpayExample.java
```cs

using System.Threading.Tasks;
using Bootpay;
using Microsoft.AspNetCore.Mvc;

String getToken() {
  BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
  // Legacy: new BootpayApi(Constants.application_id, Constants.private_key)도 계속 지원됩니다.
  var res = await api.GetAccessToken();

  string json = JsonConvert.SerializeObject(res,
          Newtonsoft.Json.Formatting.None,
          new JsonSerializerSettings
          {
              NullValueHandling = NullValueHandling.Ignore
          });

  return Ok(json);
}
```
함수 단위의 샘플 코드는 [이곳](https://github.com/bootpay/backend-dotnet/tree/main/Sample/Controllers)을 참조하세요.

## 1. 토큰 발급 

부트페이와 서버간 통신을 하기 위해서는 부트페이 서버로부터 토큰을 발급받아야 합니다.  
발급된 토큰은 30분간 유효하며, 최초 발급일로부터 30분이 지날 경우 토큰 발급 함수를 재호출 해주셔야 합니다.
```java 
BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
var res = await api.GetAccessToken();

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
```

## 2. 결제 단건 조회
결제창 및 정기결제에서 승인/취소된 결제건에 대하여 올바른 결제건인지 서버간 통신으로 결제검증을 합니다.
```cs 
string receiptId = "62b12d7fd01c7e001ebc71de";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.GetReceipt(receiptId);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 3. 결제 취소 (전액 취소 / 부분 취소)
price를 지정하지 않으면 전액취소 됩니다. 
* 휴대폰 결제의 경우 이월될 경우 이통사 정책상 취소되지 않습니다
* 정산받으실 금액보다 취소금액이 클 경우 PG사 정책상 취소되지 않을 수 있습니다. 이때 PG사에 문의하시면 되겠습니다.
* 가상계좌의 경우 CMS 특약이 되어있지 않으면 취소되지 않습니다. 그러므로 결제 테스트시에는 가상계좌로 테스트 하지 않길 추천합니다. 

부분취는 카드로 결제된 건만 가능하며, 일부 PG사만 지원합니다. 요청시 price에 금액을 지정하시면 되겠습니다. 
* (지원가능 PG사: 이니시스, kcp, 다날, 페이레터, 나이스페이, 카카오페이, 페이코)

간혹 개발사에서 실수로 여러번 부분취소를 보내서 여러번 취소되는 경우가 있기때문에, 부트페이에서는 부분취소 중복 요청을 막기 위해 cancel_id 라는 필드를 추가했습니다. cancel_id를 지정하시면, 해당 건에 대해 중복 요청방지가 가능합니다.  
```cs 
BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.receiptCancel(cancel);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 4. 자동/빌링/정기 결제

## 4-1. 카드 빌링키 발급 
REST API 방식으로 고객으로부터 카드 정보를 전달하여, PG사에게 빌링키를 발급받을 수 있습니다. 
발급받은 빌링키를 저장하고 있다가, 원하는 시점, 원하는 금액에 결제 승인 요청하여 좀 더 자유로운 결제시나리오에 적용이 가능합니다.
* 비인증 정기결제(REST API) 방식을 지원하는 PG사만 사용 가능합니다. 
```cs 
Subscribe subscribe = new Subscribe();
subscribe.itemName = "정기결제 테스트 아이템";
subscribe.orderId = "" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
subscribe.pg = "nicepay"; 

subscribe.cardNo = "5570**********1074"; //실제 테스트시에는 *** 마스크처리가 아닌 숫자여야 함
subscribe.cardPw = "**"; //실제 테스트시에는 *** 마스크처리가 아닌 숫자여야 함
subscribe.expireYear = "**"; //실제 테스트시에는 *** 마스크처리가 아닌 숫자여야 함
subscribe.expireMonth = "**"; //실제 테스트시에는 *** 마스크처리가 아닌 숫자여야 함
subscribe.identifyNumber = ""; //주민등록번호 또는 사업자 등록번호 (- 없이 입력)

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.getBillingKey(subscribe);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
```

## 4-2. 계좌 빌링키 발급
REST API 방식으로 고객의 계좌 정보를 전달하여, PG사에게 빌링키 발급을 요청합니다. 요청 후 빌링키가 바로 발급되진 않고, 출금동의 확인 절차까지 진행해야 빌링키가 발급됩니다.
먼저 빌링키를 요청합니다.
```cs 
Subscribe subscribe = new Subscribe();
subscribe.orderName = "정기결제 테스트 아이템";
subscribe.subscriptionId = "" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
subscribe.pg = "nicepay";

subscribe.username = "홍길동";
subscribe.bankName = "국민";
subscribe.identityNo = "901014"; 
subscribe.phone = "01012341234"; 
subscribe.bankAccount = "67560123422472";


BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.GetBillingKeyTransfer(subscribe);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

이후 빌링키 발급 요청시 응답받은 receipt_id로, 출금 동의 확인을 요청합니다. 
```cs 
BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.PublishBillingKeyTransfer("6655e139d79bea0da31c05e5");

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```
출금 동의가 확인되면 응답값으로 빌링키가 발급됩니다. 


 
## 4-3. 결제 요청하기
발급된 빌링키로 원하는 시점에 원하는 금액으로 결제 승인 요청을 할 수 있습니다. 잔액이 부족하거나 도난 카드 등의 특별한 건이 아니면 PG사에서 결제를 바로 승인합니다.

```cs 
SubscribePayload payload = new SubscribePayload();
payload.billingKey = "615d00f0238684001f60241e";
payload.itemName = "아이템01";
payload.price = 1000;
payload.orderId = "" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();


BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.requestSubscribe(payload);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
```

## 4-4. 결제 예약하기 
원하는 시점에 4-1로 결제 승인 요청을 보내도 되지만, 빌링키 발급 이후에 바로 결제 예약 할 수 있습니다. (빌링키당 최대 10건)
```cs 
SubscribePayload payload = new SubscribePayload();
payload.billingKey = "615d00f0238684001f60241e";
payload.itemName = "아이템01";
payload.price = 1000;
payload.orderId = "" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
payload.executeAt = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000) + 10;

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.reserveSubscribe(payload);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
```

## 4-5. 예약 조회하기
예약시 응답받은 reserveId로 예약된 건을 조회합니다.
```cs 
string reserveId = "6490149ca575b40024f0b70d";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.ReserveSubscribeLookup(reserveId);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
```

## 4-6. 예약 취소하기
예약시 응답받은 reserveId로 예약된 건을 취소합니다.
```cs 
string reserveId = "615d08a67b5ba4002011cd41";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.reserveCancelSubscribe(reserveId);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
```


## 4-7. 빌링키 삭제하기 
발급된 빌링키를 삭제합니다. 삭제하더라도 예약된 결제건은 취소되지 않습니다. 예약된 결제건 취소를 원하시면 예약 취소하기를 요청하셔야 합니다.
```cs 
string billingKey = "62b12d7fd01c7e001ebc71de";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.DestroyBillingKey(billingKey);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```


## 4-8. 빌링키 조회하기 
클라이언트에서 빌링키 발급시, 보안상 클라이언트 이벤트에 빌링키를 전달해주지 않습니다. 그러므로 이 API를 통해 조회해야 합니다.
다음은 빌링키 발급 요청했던 receiptId 로 빌링키를 조회합니다.
```cs 
string receiptId = "62b12d7fd01c7e001ebc71de";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.LookupBillingKey(receiptId);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

아래는 billingKey로 조회합니다.
```cs 
string billingKey = "66542dfb4d18d5fc7b43e1b6";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.LookupBillingKeyByKey(billingKey);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 5. 회원 토큰 발급요청
ㅇㅇ페이 사용을 위해 가맹점 회원의 토큰을 발급합니다. 가맹점은 회원의 고유번호를 관리해야합니다.
이 토큰값을 기반으로 클라이언트에서 결제요청(payload.user_token) 하시면 되겠습니다.
```cs 
UserToken userToken = new UserToken();
userToken.userId = "1234";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.getUserToken(userToken);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
``` 

## 6. 서버 승인 요청 
결제승인 방식은 클라이언트 승인 방식과, 서버 승인 방식으로 총 2가지가 있습니다.

클라이언트 승인 방식은 javascript나 native 등에서 confirm 함수에서 진행하는 일반적인 방법입니다만, 경우에 따라 서버 승인 방식이 필요할 수 있습니다.

필요한 이유 
1. 100% 안정적인 결제 후 고객 안내를 위해 - 클라이언트에서 PG결제 진행 후 승인 완료될 때 onDone이 수행되지 않아 (인터넷 환경 등), 결제 이후 고객에게 안내하지 못할 수 있습니다  
2. 단일 트랜잭션의 개념이 필요할 경우 - 재고파악이 중요한 커머스를 운영할 경우 트랜잭션 개념이 필요할 수 있겠으며, 이를 위해서는 서버 승인을 사용해야 합니다. 

```cs 
string receiptId = "62b13138d01c7e001bbc71d9";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.Confirm(receiptId);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 7. 본인 인증 결과 조회 
다날 본인인증 후 결과값을 조회합니다. 
다날 본인인증에서 통신사, 외국인여부, 전화번호 이 3가지 정보는 다날에 추가로 요청하셔야 받으실 수 있습니다.
```cs 
string receiptId = "";

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();
var res = await api.Certificate(receiptId);

string json = JsonConvert.SerializeObject(res,
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```


8. (에스크로 이용시) PG사로 배송정보 보내기
현금 거래에 한해 구매자의 안전거래를 보장하는 방법으로, 판매자와 구매자의 온라인 전자상거래가 원활하게 이루어질 수 있도록 중계해주는 매매보호서비스입니다. 국내법에 따라 전자상거래에서 반드시 적용이 되어 있어야합니다. PG에서도 에스크로 결제를 지원하며, 에스크로 결제 사용을 원하시면 PG사 가맹시에 에스크로결제를 미리 얘기하고나서 진행을 하시는 것이 수월합니다.

PG사로 배송정보( 이니시스, KCP만 지원 )를 보내서 에스크로 상태를 변경하는 API 입니다.
```cs 
Shipping shipping = new Shipping();
shipping.receiptId = "628ae7ffd01c7e001e9b6066";
shipping.trackingNumber = "123456";
shipping.deliveryCorp = "CJ대한통운";
ShippingUser user = new ShippingUser();
user.username = "홍길동";
user.phone = "01000000000";
user.address = "서울특별시 종로구";
user.zipcode = "08490";
shipping.user = user;

BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();


var res = await api.PutShippingStart(shipping);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });

return Ok(json);
```

## 9-1. 현금영수증 발행하기 
bootpay api를 통해 결제된 건에 대하여 현금영수증을 발행합니다. 
```cs 
CashReceipt cashReceipt = new CashReceipt();
cashReceipt.receiptId = "62e0f11f1fc192036b1b3c92"; 

cashReceipt.username = "테스트";
cashReceipt.email = "test@bootpay.co.kr";
cashReceipt.phone = "01000000000";

cashReceipt.identityNo = "01000000000";
cashReceipt.cashReceiptType = "소득공제";


//BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
await api.GetAccessToken();


var res = await api.RequestCashReceiptByBootpay(cashReceipt);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 9-2. 현금영수증 발행 취소 
9-1을 통해 발행한 현금영수증을 취소합니다. 
```cs 
Cancel cancel = new Cancel();
cancel.receiptId = "62e0f11f1fc192036b1b3c92";
cancel.cancelUsername = "관리자";
cancel.cancelMessage = "테스트 결제";

//cancel.price = 1000.0; //부분취소 요청시
//cancel.cancelId = "12342134"; //부분취소 요청시, 중복 부분취소 요청하는 실수를 방지하고자 할때 지정
//RefundData refund = new RefundData(); // 가상계좌 환불 요청시, 단 CMS 특약이 되어있어야만 환불요청이 가능하다.
//refund.account = "675601012341234"; //환불계좌
//refund.accountholder = "홍길동"; //환불계좌주
//refund.bankcode = BankCode.getCode("국민은행");//은행코드
//cancel.refund = refund;

//BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
var token = await api.GetAccessToken();


var res = await api.RequestCashReceiptCancelByBootpay(cancel);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 9-3. (별건) 현금영수증 발행  
부트페이 결제와 상관없이 금액, 상품명, 현금영수증 발행정보 등을 보내 현금영수증을 발행하는 API 입니다

`pg` 는 선택값입니다. 비워두면 요청 바디에서 빠지고, 서버가 가맹점에 설정된 기본 PG 로 발행합니다.

```cs 
CashReceipt cashReceipt = new CashReceipt();
cashReceipt.pg = "토스";  // 생략 가능 — 미지정 시 기본 PG 로 발행
cashReceipt.price = 1000;
cashReceipt.orderName = "테스트";
cashReceipt.cashReceiptType = "소득공제";
cashReceipt.identityNo = "01000000000";

cashReceipt.orderId = "" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
cashReceipt.purchasedAt = DateTime.Now.AddSeconds(100).ToString("yyyy-MM-dd'T'HH:mm:ss zzz");


//BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);

await api.GetAccessToken();


var res = await api.RequestCashReceipt(cashReceipt);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 9-4. (별건) 현금영수증 발행 취소 
9-3을 통해 발행한 현금영수증을 취소합니다.
```cs 
Cancel cancel = new Cancel();
cancel.receiptId = "62f5bbb91fc192036f9f4c05";
cancel.cancelUsername = "관리자";
cancel.cancelMessage = "테스트 결제";

//cancel.price = 1000.0; //부분취소 요청시
//cancel.cancelId = "12342134"; //부분취소 요청시, 중복 부분취소 요청하는 실수를 방지하고자 할때 지정
//RefundData refund = new RefundData(); // 가상계좌 환불 요청시, 단 CMS 특약이 되어있어야만 환불요청이 가능하다.
//refund.account = "675601012341234"; //환불계좌
//refund.accountholder = "홍길동"; //환불계좌주
//refund.bankcode = BankCode.getCode("국민은행");//은행코드
//cancel.refund = refund;

//BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
BootpayApi api = BootpayApi.WithClientKey(Constants.client_key, Constants.secret_key);
var token = await api.GetAccessToken();


var res = await api.RequestCashReceiptCancel(cancel);

string json = JsonConvert.SerializeObject(await res.Content.ReadAsStringAsync(),
        Newtonsoft.Json.Formatting.None,
        new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        });


return Ok(json);
```

## 10. Commerce API

부트페이 Commerce API를 사용하여 사용자, 상품, 주문, 정기구독 등을 관리할 수 있습니다.

### 10-1. Commerce API 초기화

```csharp
using BootpayCommerce;

var commerce = new BootpayCommerceApi(
    Environment.GetEnvironmentVariable("BOOTPAY_COMMERCE_CLIENT_KEY_PROD"),
    Environment.GetEnvironmentVariable("BOOTPAY_COMMERCE_SECRET_KEY_PROD"),
    "production"  // mode: "production", "development", "stage"
);

// 토큰 발급
await commerce.GetAccessToken();
```

### 10-2. 사용자 관리

```csharp
// 사용자 목록 조회
var users = await commerce.UserList(new { page = 1, limit = 10 });

// 사용자 상세 조회
var user = await commerce.UserDetail("USER_ID");

// 회원가입
var newUser = await commerce.UserJoin(new {
    login_id = "test@example.com",
    login_pw = "password123",
    name = "홍길동",
    email = "test@example.com",
    phone = "010-1234-5678"
});

// 사용자 정보 수정
var updatedUser = await commerce.UserUpdate(new {
    user_id = "USER_ID",
    name = "수정된 이름"
});
```

### 10-3. 상품 관리

```csharp
// 상품 목록 조회
var products = await commerce.ProductList(new { page = 1, limit = 10 });

// 상품 생성
var product = await commerce.ProductCreate(new {
    name = "테스트 상품",
    price = 10000,
    description = "상품 설명"
});

// 상품 상세 조회
var productDetail = await commerce.ProductDetail("PRODUCT_ID");

// 상품 수정
var updatedProduct = await commerce.ProductUpdate(new {
    product_id = "PRODUCT_ID",
    name = "수정된 상품명",
    price = 15000
});
```

### 10-4. 주문 관리

```csharp
// 주문 목록 조회
var orders = await commerce.OrderList(new { page = 1, limit = 10 });

// 주문 상세 조회
var order = await commerce.OrderDetail("ORDER_ID");

// 월별 주문 조회
var monthOrders = await commerce.OrderMonth("USER_GROUP_ID", "2024-12");
```

### 10-5. 정기구독 관리

```csharp
// 정기구독 목록 조회
var subscriptions = await commerce.OrderSubscriptionList();

// 정기구독 상세 조회
var subscription = await commerce.OrderSubscriptionDetail("ORDER_SUBSCRIPTION_ID");

// 정기구독 일시정지
await commerce.OrderSubscriptionPause(new {
    order_subscription_id = "ORDER_SUBSCRIPTION_ID",
    pause_days = 30,
    reason = "일시정지 사유"
});

// 정기구독 재개
await commerce.OrderSubscriptionResume(new {
    order_subscription_id = "ORDER_SUBSCRIPTION_ID"
});

// 정기구독 해지
await commerce.OrderSubscriptionTermination(new {
    order_subscription_id = "ORDER_SUBSCRIPTION_ID",
    reason = "해지 사유"
});
```

### 10-6. 청구서 관리

```csharp
// 청구서 목록 조회
var invoices = await commerce.InvoiceList();

// 청구서 생성
var invoice = await commerce.InvoiceCreate(new {
    user_id = "USER_ID",
    amount = 50000,
    title = "청구서 제목"
});

// 청구서 알림 전송
await commerce.InvoiceNotify("INVOICE_ID", new int[] { 1, 2 }); // 1: SMS, 2: Email
```

### 10-7. 알림톡

Commerce API 인스턴스로 발신프로필 등록부터 템플릿 검수, 발송, 결과 조회까지 처리합니다.

> ⚠️ 알림톡은 **샌드박스가 없습니다.** 발송·OTP·발신프로필 등록·템플릿 등록은 모두 실제로 나가고 과금됩니다.
> 알림톡 API 는 `Idempotency-Key` 헤더를 읽지 않습니다 — 멱등은 발송의 `ref_id` 로만 성립하므로
> 다른 Commerce 메서드와 달리 `idempotencyKey` 인자가 없습니다.
> `BOOTPAY-ROLE` 은 인스턴스 role 과 무관하게 항상 `user` 로 나갑니다.

```csharp
var commerce = new BootpayCommerceApi(clientKey, secretKey);
await commerce.GetAccessToken();

// 발신프로필(카카오채널) 등록 — 카테고리 조회 → OTP → 등록
var categories = await commerce.AlimtalkSenderCategories();
await commerce.AlimtalkSenderOtp(new AlimtalkSenderOtpParams {
    YellowId = "@부트페이", Phone = "01012345678"
});
var sender = await commerce.AlimtalkSenderCreate(new AlimtalkSenderCreateParams {
    Otp = "123456", YellowId = "@부트페이", Phone = "01012345678", CategoryCode = "001001"
});

// 공식 템플릿 (부트페이가 미리 승인받아 둔 카탈로그 — 검수 없이 즉시 발송 가능)
var official = await commerce.AlimtalkOfficialList(new AlimtalkOfficialListParams { Keyword = "주문" });

// 자체 템플릿 — 초안 생성 후 확인하고 등록/검수하는 것을 권장
var draft = await commerce.AlimtalkTemplateCreate(new AlimtalkTemplateCreateParams {
    KspId = "KSP_ID",
    Name = "주문완료 안내",
    Content = "#{user_name}님, 주문이 완료되었습니다.",
    Register = false   // ⚠️ 생략하면 생성 즉시 카카오에 실제 등록됩니다
});
await commerce.AlimtalkTemplateRegister("TEMPLATE_ID");
await commerce.AlimtalkTemplateInspect("TEMPLATE_ID");   // ⚠️ 검수 요청은 취소할 수 없습니다

// 발송 — ref_id 가 멱등 키입니다
var receipt = await commerce.AlimtalkSend(new AlimtalkSendParams {
    TemplateCode = "TEMPLATE_CODE",
    To = "01012345678",
    Variables = new Dictionary<string, object> { { "user_name", "홍길동" } },
    RefId = "order-20260902-0001",
    Fallback = true    // 미지정(null)이면 프로젝트 기본값을 따릅니다
});

// 벌크 발송 (1요청 = N수신자)
await commerce.AlimtalkSendBulk(new AlimtalkSendBulkParams {
    TemplateCode = "TEMPLATE_CODE",
    Recipients = new List<AlimtalkSendBulkRecipient> {
        new AlimtalkSendBulkRecipient {
            To = "01011112222",
            RefId = "bulk-0001",
            Variables = new Dictionary<string, object> { { "user_name", "홍길동" } }
        }
    }
});

// 발송 결과 · 집계
var messages = await commerce.AlimtalkMessageList(new AlimtalkMessageListParams { Status = "success" });
var stats = await commerce.AlimtalkMessageStats(new AlimtalkMessageStatsParams { SAt = "2026-08-01", EAt = "2026-09-02" });
var detail = await commerce.AlimtalkMessageDetail("RECEIPT_ID");

// 수신거부 (발송 판정과 같은 기준 — 전역 차단은 조회만 되고 해제되지 않습니다)
await commerce.AlimtalkOptoutCheck(new AlimtalkOptoutCheckParams { Phones = new List<string> { "01012345678" } });
await commerce.AlimtalkOptoutCreate(new AlimtalkOptoutCreateParams { Phone = "01012345678" });

// 알림톡 전용 웹훅 (⚠️ 주문·구독 통합 웹훅(WebhookSendTest)과 별개입니다)
await commerce.AlimtalkWebhookUpdate(new AlimtalkWebhookUpdateParams {
    Url = "https://example.com/alimtalk-hook",   // https 만 허용
    Events = new List<int> {
        AlimtalkWebhookEvent.Delivered,
        AlimtalkWebhookEvent.Failed,
        AlimtalkWebhookEvent.InspectApproved,
        AlimtalkWebhookEvent.InspectRejected
    },
    RetryCount = 10   // 1~25, 생략(null)하면 기존 값을 유지
});
```

더 자세한 Commerce API 사용 예제는 [Sample/Commerce](./Sample/Commerce) 디렉토리를 참고해주세요.

### 10-8. 게시판

공지사항·FAQ·1:1문의·상품문의·상품평 API는 모두 Commerce `/v1` 호스트를 사용합니다. 조회는 기본적으로 `user` role이며, 운영자 조회는 `Supervisor = true`를 지정합니다. 등록·수정·삭제 권한은 게시판마다 다릅니다.

```csharp
var commerce = new BootpayCommerceApi(clientKey, secretKey);
await commerce.GetAccessToken();

var notices = await commerce.NoticeList(new NoticeListParams { Page = 1, Limit = 20 });
var faqs = await commerce.FaqList(new FaqListParams { Supervisor = true, View = "all" });
var unanswered = await commerce.InquiryList(new InquiryListParams {
    UserId = "USER_ID", Answered = false, UserJwt = "USER_JWT"
});
await commerce.ProductQnaDelete("QNA_ID", new ProductQnaDeleteParams {
    GuestPassword = "password"
}); // guest_password는 DELETE 본문으로 전송
var reviews = await commerce.ProductReviewList(new ProductReviewListParams {
    ProductId = "PRODUCT_ID", Supervisor = true
});
```

`Idempotency-Key`는 지정하지 않으면 호출마다 새로 생성됩니다. `UserJwt`는 `Bootpay-User-JWT` 헤더에만 실립니다.

### 10-9. 뱅크알람 입금대기 (무통장 입금 자동 확인)

가맹점 서버가 아직 입금되지 않은 주문을 등록하면, 판매자 폰의 입금 알림 중 **금액 · 입금자명**이 맞는 것을
뱅크알람이 그 주문에 연결해 입금을 확인하고 입금 웹훅으로 알립니다.
5개 API 모두 Commerce 호스트의 `/v1` 경로를 사용하며, 인스턴스 role 과 무관하게 `BOOTPAY-ROLE: supervisor` 로 나갑니다.

Commerce 메서드는 `HttpResponseMessage`를 반환합니다. 아래 응답은 모두 최상위가 곧 응답 모델인 flat JSON이므로,
본문을 읽은 뒤 `JsonConvert.DeserializeObject<T>()`로 변환합니다.

```csharp
var commerce = new BootpayCommerceApi(clientKey, secretKey);
await commerce.GetAccessToken();

// 판매자 입금 계좌 목록 — 첫 계좌가 대표 계좌(Primary = true)
var accountsHttp = await commerce.DepositAccounts();
var accounts = Newtonsoft.Json.JsonConvert.DeserializeObject<DepositAccountsResponse>(
    await accountsHttp.Content.ReadAsStringAsync()
);

// 웹훅 서명 비밀값 발급 — ⚠️ 원문은 이 응답에서만 받습니다. 다시 부르면 바뀝니다
var secretHttp = await commerce.DepositWebhookSecret("deposit-secret-request-20261023");
var webhookSecret = Newtonsoft.Json.JsonConvert.DeserializeObject<DepositWebhookSecretResponse>(
    await secretHttp.Content.ReadAsStringAsync()
);

// 입금대기 등록 — 같은 MerchantOrderId 로 같은 금액·입금자명·계좌를 다시 보내면 기존 주문을 돌려줍니다
// (하나라도 다르면 18110 BANK_DEPOSIT_MERCHANT_ID_CONFLICT)
var createHttp = await commerce.DepositCreate(new DepositCreateParams {
    MerchantOrderId = "ORDER_1234",
    Price = 15000,
    Depositor = "홍길동",                 // 은행 입금 알림과 맞춰 볼 이름
    BuyerName = "홍길동",                 // 미지정시 입금자명
    BuyerEmail = "buyer@example.com",     // 주면 입금 안내 · 확인 메일 (무료)
    AccountId = accounts.Accounts[0].Id,   // 미지정시 대표 계좌
    WebhookUrl = "https://example.com/hooks/deposit", // 비밀값을 먼저 발급받아야 합니다(18131)
    // 구매자 알림톡 (유료) — BuyerPhone 필수, Link 는 https
    // Notify = new DepositNotifyParams {
    //     DepositGuide = true,
    //     DepositPaid = true,
    //     Link = "https://example.com/orders/ORDER_1234"
    // },
    IdempotencyKey = "deposit-create-ORDER_1234"
});
var created = Newtonsoft.Json.JsonConvert.DeserializeObject<CommerceDeposit>(
    await createHttp.Content.ReadAsStringAsync()
);

// 조회 · 취소 — 가맹점 주문번호 또는 부트페이 주문번호
var detailHttp = await commerce.DepositDetail("ORDER_1234");
var detail = Newtonsoft.Json.JsonConvert.DeserializeObject<CommerceDeposit>(
    await detailHttp.Content.ReadAsStringAsync()
); // Status: awaiting · paid · expired · cancelled

var cancelHttp = await commerce.DepositCancel("ORDER_1234", "deposit-cancel-ORDER_1234");
var cancelled = Newtonsoft.Json.JsonConvert.DeserializeObject<CommerceDeposit>(
    await cancelHttp.Content.ReadAsStringAsync()
); // 이미 닫힌 주문은 그대로 돌려줍니다
```

`DepositWebhookSecret()` · `DepositCancel()`의 `idempotencyKey` 인자와 `DepositCreateParams.IdempotencyKey`는 선택입니다.
생략하면 호출마다 새 UUID를 사용합니다. 등록 본문에서는 null인 선택 키만 빠지며, `Notify.DepositGuide = false`처럼
명시한 `false`는 그대로 전송됩니다. 주문번호에 `/` 같은 경로 구분자가 들어 있어도 SDK가 경로 세그먼트를 URL 인코딩합니다.

> 입금 웹훅은 `X-Bootpay-Signature: sha256=HMAC_SHA256(secret, "{X-Bootpay-Timestamp}.{raw_body}")` 로 서명됩니다.
> 이벤트 코드는 `BankDepositWebhookEvent.Received`(400) · `Matched`(401) · `Ambiguous`(402) · `Unmatched`(403) ·
> `ConfirmedManually`(404) · `Expired`(405) · `Cancelled`(406) · `Reverted`(407)를 참고하세요.

### 10-10. 입점사 지급 요청

가맹점 지정 금액(`manual`) 정산 방식의 쇼핑몰이 입점사와 지급액을 정해 지급 원장에 등록합니다.
실제 송금은 부트페이 배치가 약 5분 간격으로 처리합니다. 3개 API 모두 인스턴스 role과 무관하게
`BOOTPAY-ROLE: supervisor`로 나가며, `Idempotency-Key`를 생략하면 호출마다 새 UUID를 사용합니다.

```csharp
var commerce = new BootpayCommerceApi(clientKey, secretKey);
await commerce.GetAccessToken();

// 지급 요청 — 같은 MerchantPayoutId로 재호출하면 처음 등록한 항목을 돌려줍니다
var createHttp = await commerce.PayoutCreate(new PayoutCreateParams {
    SubSellerId = "SUB_SELLER_ID",       // PG 판매자 등록을 마친 입점사
    Amount = 150000,                      // 1원 이상 정수
    MerchantPayoutId = "PAYOUT_20261112_001",
    OrderNumber = "ORDER_1234",          // 선택
    PayoutDate = "2026-11-20",           // 선택, YYYY-MM-DD (미지정시 오늘)
    IdempotencyKey = "payout-create-20261112-001"
});
var created = Newtonsoft.Json.JsonConvert.DeserializeObject<CommercePayout>(
    await createHttp.Content.ReadAsStringAsync()
);

// 조회 — MerchantPayoutId 또는 지급 항목 id
var detailHttp = await commerce.PayoutDetail("PAYOUT_20261112_001");
var detail = Newtonsoft.Json.JsonConvert.DeserializeObject<CommercePayout>(
    await detailHttp.Content.ReadAsStringAsync()
); // Status: ready · held · sending · requested · processing · succeeded · failed · cancelled · unknown · void

// 목록 — 응답은 현재 페이지의 항목 배열입니다(전체 개수 없음)
var listHttp = await commerce.PayoutList(new PayoutListParams {
    Status = PayoutStatus.Ready,
    SubSellerId = "SUB_SELLER_ID",
    From = "2026-11-01",
    To = "2026-11-30",
    Page = 1,
    Limit = 20
});
var payouts = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CommercePayout>>(
    await listHttp.Content.ReadAsStringAsync()
);
```

`PayoutCreateParams.OrderNumber` · `PayoutDate`와 `PayoutListParams`의 모든 필터는 선택입니다.
미지정 값은 본문·쿼리에 싣지 않고, 목록에 `Page` · `Limit` 기본값도 임의로 추가하지 않습니다.
지급 id에 `/` 같은 경로 구분자가 있어도 SDK가 해당 경로 세그먼트를 URL 인코딩합니다.

## 11. 마켓플레이스(리셀러) API

리셀러가 하위 가맹점 · 프로젝트 · 결제수단 · 키 · 온보딩을 서버에서 다루는 API 입니다. **리셀러 본인 키(client_key/secret_key)** 로 만든 클라이언트에서 부릅니다 — 하위 가맹점 프로젝트의 키가 아닙니다. 상세: https://developers.bootpay.ai/api/marketplace/overview

| 묶음 | 메서드 |
|---|---|
| 가맹점 | `CreateSeller` · `ListSellers` · `LookupSeller` · `UpdateSeller` · `LookupResellerMe` · `TestDestroyProvider`(개발 환경 전용) |
| 프로젝트 | `ListSellerApps` · `LookupSellerApp` · `CreateSellerApp` · `RetrySellerAppCommerce` · `LookupCommerceWebhook` · `UpdateCommerceWebhook` |
| 결제수단 | `ListSellerAppPaymentMethods` · `ListPgs` · `UpdateSellerAppPaymentLock` · `UpdateSellerPaymentResources` · `LookupResellerBilling` |
| 키 | `ListSellerAppKeyChains` · `CreateSellerAppKeyChain` · `RevokeSellerAppKeyChain` · `ListKeyChainScopes` · `ReissueSellerAppKeys` |
| 초대 | `MemberInvite` |
| 온보딩 | `CreateOnboardingSession` · `ListSellerOnboardings` · `SubmitSellerOnboarding` · `UpdateSellerOnboarding` · `CreateSellerFileGrant` · `ListAgreements` · `ListOnboardingDocuments` · `DownloadOnboardingDocument` |
| 웹훅 · 알림톡 | `LookupResellerWebhook` · `UpdateResellerWebhook` · `LinkAlimtalkChannel` |

- 응답은 다른 PG 메서드처럼 `HttpResponseMessage` 입니다.
- 딕셔너리로 넘기는 본문은 **넣은 키만** 보냅니다. 값이 null 인 키도 보내므로, 바꾸지 않을 키는 넣지 마세요.
- 가맹점 생성 · 프로젝트 생성은 10초 가까이 걸릴 수 있습니다.

```csharp
var api = BootpayApi.WithClientKey("리셀러 client_key", "리셀러 secret_key");

var res = await api.CreateSeller(new Dictionary<string, object>
{
    ["primary_key"] = "my-seller-1",
    ["company_name"] = "가맹점 상호",
    ["email"] = "seller@example.com",
    ["resources"] = new[] { new Dictionary<string, object> { ["pg"] = "nicepay", ["method"] = "card", ["sandbox"] = true } }
});
var json = await res.Content.ReadAsStringAsync();

// 연락처만 바꾼다 — 넣은 키만 바뀐다
await api.UpdateSeller(providerId, new Dictionary<string, object> { ["biz_tel"] = "0212345678" });
```

PG 신청서를 다시 보내도 한 번만 접수되게 하려면 `idempotencyKey` 를 넘깁니다. 서류 원문은 바이트로 받습니다.

```csharp
await api.SubmitSellerOnboarding(providerId, application, idempotencyKey: "order-2026-001");

var file = await api.DownloadOnboardingDocument(providerId, onboardingId, "business_license");
var contentType = file.Content.Headers.ContentType?.MediaType;                // application/pdf
// 2xx 라도 JSON 이 오면 파일이 아니라 오류 본문이다
if (file.IsSuccessStatusCode && contentType?.Contains("json") != true)
{
    byte[] bytes = await file.Content.ReadAsByteArrayAsync();
    var filename = file.Content.Headers.ContentDisposition?.FileName?.Trim('"'); // license.pdf
}
```

## Example 프로젝트

[적용한 샘플 프로젝트](https://github.com/bootpay/backend-dotnet/tree/main/Sample)을 참조해주세요

## Documentation

- [부트페이 결제 개발문서](https://developers.bootpay.ai)
- [부트페이 커머스 개발문서](https://commerce.bootpay.ai)

## 기술문의

[부트페이 홈페이지](https://www.bootpay.ai)에서 문의해주세요!

## License

[MIT License](https://opensource.org/licenses/MIT).
