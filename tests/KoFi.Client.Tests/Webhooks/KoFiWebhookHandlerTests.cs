using System.Text;
using Agash.Webhook.Abstractions;
using KoFi.Client.Events;
using KoFi.Client.Options;
using KoFi.Client.Webhooks;

namespace KoFi.Client.Tests.Webhooks;

[TestClass]
public sealed class KoFiWebhookHandlerTests(TestContext testContext)
{
    private const string Token = "kofi-verification-token";

    [TestMethod]
    public async Task HandleAsync_WhenContentTypeIsNotFormUrlEncoded_Returns415()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(
            Request(contentType: "application/json")
        );

        Assert.AreEqual(415, result.Response.StatusCode);
        Assert.IsFalse(result.IsAuthenticated);
    }

    [TestMethod]
    public async Task HandleAsync_WhenDataFieldIsMissing_Returns400()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(
            Request(rawBody: "other=value")
        );

        Assert.AreEqual(400, result.Response.StatusCode);
        Assert.IsNotNull(result.FailureReason);
        Assert.Contains("data", result.FailureReason);
    }

    [TestMethod]
    public async Task HandleAsync_WhenDataIsNotValidJson_Returns400()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(
            Request(rawBody: "data=not-json")
        );

        Assert.AreEqual(400, result.Response.StatusCode);
        Assert.IsFalse(result.IsAuthenticated);
    }

    [TestMethod]
    public async Task HandleAsync_WhenVerificationTokenDoesNotMatch_Returns401()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(
            Request(PayloadJson(token: "wrong-token"))
        );

        Assert.AreEqual(401, result.Response.StatusCode);
        Assert.IsFalse(result.IsAuthenticated);
        Assert.IsNull(result.Event);
    }

    [TestMethod]
    public async Task HandleAsync_WhenAmountIsNotParseable_Returns400ButIsAuthenticated()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(
            Request(PayloadJson(amount: "not-a-number"))
        );

        Assert.AreEqual(400, result.Response.StatusCode);
        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsFalse(result.IsKnownEvent);
    }

    [TestMethod]
    public async Task HandleAsync_WhenPayloadIsAValidDonation_ReturnsDonationEvent()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(Request());

        Assert.AreEqual(200, result.Response.StatusCode);
        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsTrue(result.IsKnownEvent);

        KoFiDonationEvent donation = Assert.IsInstanceOfType<KoFiDonationEvent>(result.Event);
        Assert.AreEqual(5.00m, donation.Amount);
        Assert.AreEqual("USD", donation.Currency);
        Assert.AreEqual("Jane", donation.FromName);
        Assert.AreEqual("txn-1", donation.KofiTransactionId);
        Assert.AreEqual("jane#1", donation.DiscordUsername);
        Assert.AreEqual("80351110224678912", donation.DiscordUserId);
        Assert.AreEqual(new Uri("https://ko-fi.com/Home/CoffeeShop?txid=txn-1"), donation.Url);
    }

    [TestMethod]
    public async Task HandleAsync_WhenFirstSubscriptionPayment_ReturnsSubscriptionStarted()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(
            Request(
                PayloadJson(
                    "Subscription",
                    isSubscriptionPayment: true,
                    isFirstSubscriptionPayment: true
                )
            )
        );

        _ = Assert.IsInstanceOfType<KoFiSubscriptionStartedEvent>(result.Event);
    }

    [TestMethod]
    public async Task HandleAsync_WhenRecurringSubscriptionPayment_ReturnsSubscriptionRenewed()
    {
        WebhookHandleResult<KoFiWebhookEvent> result = await HandleAsync(
            Request(PayloadJson("Subscription", isSubscriptionPayment: true))
        );

        _ = Assert.IsInstanceOfType<KoFiSubscriptionRenewedEvent>(result.Event);
    }

    private static string PayloadJson(
        string type = "Donation",
        string amount = "5.00",
        string token = Token,
        bool isSubscriptionPayment = false,
        bool isFirstSubscriptionPayment = false
    ) => $$"""
        {
          "verification_token": "{{token}}",
          "message_id": "msg-1",
          "timestamp": "2026-01-01T12:00:00Z",
          "type": "{{type}}",
          "is_public": true,
          "from_name": "Jane",
          "message": "Thanks!",
          "amount": "{{amount}}",
          "currency": "USD",
          "kofi_transaction_id": "txn-1",
          "url": "https://ko-fi.com/Home/CoffeeShop?txid=txn-1",
          "discord_username": "jane#1",
          "discord_userid": "80351110224678912",
          "is_subscription_payment": {{(isSubscriptionPayment ? "true" : "false")}},
          "is_first_subscription_payment": {{(isFirstSubscriptionPayment ? "true" : "false")}}
        }
        """;

    private static WebhookRequest Request(
        string? json = null,
        string contentType = "application/x-www-form-urlencoded",
        string? rawBody = null
    )
    {
        string body = rawBody ?? $"data={Uri.EscapeDataString(json ?? PayloadJson())}";

        return new WebhookRequest
        {
            Method = "POST",
            Path = "/webhooks/kofi",
            ContentType = contentType,
            Body = Encoding.UTF8.GetBytes(body),
        };
    }

    private Task<WebhookHandleResult<KoFiWebhookEvent>> HandleAsync(WebhookRequest request) =>
        new KoFiWebhookHandler().HandleAsync(
            request,
            new KoFiWebhookOptions { VerificationToken = Token },
            testContext.CancellationToken
        );
}
