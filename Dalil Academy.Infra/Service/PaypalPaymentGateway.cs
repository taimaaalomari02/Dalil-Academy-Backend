using DalilAcademy.Core.Service;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace DalilAcademy.Infra.Service;

public class PayPalPaymentGateway(HttpClient http, IOptions<PaypalSettings> options) : IPaymentGateway
{
    private readonly PaypalSettings _settings = options.Value;

    private async Task<string> GetAccessTokenAsync()
    {
        var authBytes = Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.Secret}");
        var authHeader = Convert.ToBase64String(authBytes);

        using var request = new HttpRequestMessage(HttpMethod.Post, "v1/oauth2/token");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authHeader);
        request.Content = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("grant_type", "client_credentials")
        ]);

        var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var tokenData = await response.Content.ReadFromJsonAsync<PayPalTokenResponse>();
        return tokenData?.AccessToken ?? throw new HttpRequestException("Failed to get PayPal access token.");
    }

    public async Task<PayPalOrderResult> CreateOrderAsync(decimal amountUsd)
    {
        var token = await GetAccessTokenAsync();

        var payload = new
        {
            intent = "CAPTURE",
            purchase_units = new[]
            {
                new
                {
                    amount = new
                    {
                        currency_code = "USD",
                        value = amountUsd.ToString("F2", CultureInfo.InvariantCulture)
                    }
                }
            },
            application_context = new
            {
                return_url = _settings.ReturnUrl,
                cancel_url = _settings.ReturnUrl
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "v2/checkout/orders");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = JsonContent.Create(payload);

        var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var orderData = await response.Content.ReadFromJsonAsync<PayPalCreateOrderResponse>()
            ?? throw new HttpRequestException("Invalid response from PayPal Create Order.");

        var approvalLink = orderData.Links.FirstOrDefault(l => l.Rel is "approve" or "payer-action")?.Href
            ?? throw new HttpRequestException("Approval link not found in PayPal response.");

        return new PayPalOrderResult(orderData.Id, approvalLink);
    }

    public async Task<bool> CaptureOrderAsync(string orderId)
    {
        var token = await GetAccessTokenAsync();

        using var request = new HttpRequestMessage(HttpMethod.Post, $"v2/checkout/orders/{orderId}/capture");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

        var response = await http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            if ((int)response.StatusCode >= 500)
                throw new HttpRequestException($"PayPal server error: {response.StatusCode}");

            return false; 
        }

        var captureData = await response.Content.ReadFromJsonAsync<PayPalCaptureResponse>();
        return captureData?.Status == "COMPLETED";
    }

    private record PayPalTokenResponse([property: JsonPropertyName("access_token")] string AccessToken);
    private record PayPalLink([property: JsonPropertyName("href")] string Href, [property: JsonPropertyName("rel")] string Rel);
    private record PayPalCreateOrderResponse([property: JsonPropertyName("id")] string Id, [property: JsonPropertyName("links")] List<PayPalLink> Links);
    private record PayPalCaptureResponse([property: JsonPropertyName("status")] string Status);
}
