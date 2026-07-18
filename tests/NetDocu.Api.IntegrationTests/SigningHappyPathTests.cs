using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace NetDocu.Api.IntegrationTests;

public sealed class SigningHappyPathTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [SkippableFact]
    public async Task User_can_prepare_send_and_sign_an_envelope()
    {
        Skip.IfNot(factory.TestcontainersEnabled, "Set RUN_TESTCONTAINERS=true to run PostgreSQL Testcontainers integration tests.");

        using var client = factory.CreateClient();

        var auth = await PostJsonAsync<JsonElement>(client, "/api/v1/auth/register", new
        {
            name = "Avery Stone",
            email = $"avery-{Guid.NewGuid():N}@netdocu.test",
            password = "NetDocu123!"
        });

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.GetProperty("token").GetString());

        var document = await PostJsonAsync<JsonElement>(client, "/api/v1/documents", new
        {
            name = "Mutual NDA.pdf"
        });

        var envelope = await PostJsonAsync<JsonElement>(client, "/api/v1/envelopes", new
        {
            subject = "Mutual NDA for signature",
            message = "Please review and sign.",
            documentId = document.GetProperty("id").GetString(),
            recipients = new[]
            {
                new
                {
                    name = "Jordan Lee",
                    email = "jordan@northwind.test",
                    routingOrder = 1
                }
            }
        });

        var envelopeId = envelope.GetProperty("id").GetString();
        var sent = await PostJsonAsync<JsonElement>(client, $"/api/v1/envelopes/{envelopeId}/send", body: null);
        Assert.Equal("sent", sent.GetProperty("status").GetString());

        var fields = sent.GetProperty("fields").EnumerateArray()
            .Select(field => new
            {
                id = field.GetProperty("id").GetString(),
                label = field.GetProperty("label").GetString(),
                signedValue = field.GetProperty("label").GetString() == "Date" ? "2026-06-10" : "Jordan Lee"
            })
            .ToArray();

        var signed = await PostJsonAsync<JsonElement>(client, $"/api/v1/envelopes/{envelopeId}/sign", new { fields });

        Assert.Equal("completed", signed.GetProperty("status").GetString());
        Assert.All(signed.GetProperty("recipients").EnumerateArray(), recipient =>
            Assert.Equal("signed", recipient.GetProperty("status").GetString()));
    }

    private static async Task<T> PostJsonAsync<T>(HttpClient client, string path, object? body)
    {
        var response = await client.PostAsJsonAsync(path, body ?? new { });
        var content = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode is >= HttpStatusCode.OK and < HttpStatusCode.MultipleChoices, content);
        return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }
}
