using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Tipograf.Tests.Api
{
    public class OrdersApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public OrdersApiTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateOrder_WithValidToken_Returns201()
        {
            // ---------- login ----------
            var loginJson = """
            {
              "login": "1",
              "password": "1"
            }
            """;

            var loginResp = await _client.PostAsync(
                "/api/auth/login",
                new StringContent(loginJson, Encoding.UTF8, "application/json")
            );

            loginResp.EnsureSuccessStatusCode();

            var loginBody = await loginResp.Content.ReadAsStringAsync();
            var token = JsonDocument.Parse(loginBody)
                                    .RootElement
                                    .GetProperty("token")
                                    .GetString();

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // ---------- create order ----------
            var orderJson = """
            {
              "номерЗаказа": "TEST-API-001",
              "кодКлиента": 1,
              "кодМенеджера": 2,
              "срокИсполнения": "2026-01-01T00:00:00",
              "текущийСтатус": "Новый",
              "суммаЗаказа": 1000
            }
            """;

            var resp = await _client.PostAsync(
                "/api/orders",
                new StringContent(orderJson, Encoding.UTF8, "application/json")
            );

            // ---------- assert ----------
            Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        }
    }
}
