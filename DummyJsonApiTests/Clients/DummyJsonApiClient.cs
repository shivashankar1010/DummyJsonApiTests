using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace DummyJsonApiTests.Clients;

/// <summary>
/// One small HttpClient wrapper for DummyJSON (https://dummyjson.com/docs).
/// Keeps every HTTP call in one place so the step definitions stay
/// readable Gherkin glue, not HTTP plumbing.
/// DummyJSON is a stateless mock API: POST / PUT / PATCH / DELETE are
/// simulated. They return a success response that echoes the change,
/// but nothing is saved. Tests therefore assert on the *response*
/// (status code + payload), never on a later GET expecting persistence.
/// </summary>
public class DummyJsonApiClient
{
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("https://dummyjson.com/"),
        Timeout = TimeSpan.FromSeconds(30)
    };

    /// <summary>JWT from POST /auth/login. Set by LoginAsync, read by GetCurrentUserAsync.</summary>
    public string? AccessToken { get; private set; }

    private static async Task<JsonObject> ReadJsonAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            return new JsonObject();
        }

        var node = JsonNode.Parse(body);
        return node as JsonObject
            ?? throw new InvalidOperationException($"Expected a JSON object but got: {body}");
    }

    private async Task<(HttpResponseMessage Response, JsonObject Body)> SendAsync(
        HttpMethod method, string path, object? payload = null, bool useAuth = false)
    {
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (useAuth)
        {
            if (string.IsNullOrWhiteSpace(AccessToken))
            {
                throw new InvalidOperationException(
                    "No access token. Call LoginAsync first (POST /auth/login).");
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
        }

        if (payload is not null)
        {
            request.Content = JsonContent.Create(payload);
        }

        var response = await Http.SendAsync(request);
        var body = await ReadJsonAsync(response);
        return (response, body);
    }

    // Auth -----------------------------------------------------------------

    public async Task<(HttpResponseMessage Response, JsonObject Body)> LoginAsync(
        string username, string password, int expiresInMins = 30)
    {
        var (response, body) = await SendAsync(HttpMethod.Post, "auth/login",
            new { username, password, expiresInMins });

        // Only keep the token from a successful login.
        AccessToken = response.IsSuccessStatusCode
            ? body["accessToken"]?.GetValue<string>()
            : null;

        return (response, body);
    }

    public Task<(HttpResponseMessage Response, JsonObject Body)> GetCurrentUserAsync()
        => SendAsync(HttpMethod.Get, "auth/me", useAuth: true);

    // Users ----------------------------------------------------------------

    public Task<(HttpResponseMessage Response, JsonObject Body)> GetUsersByHairColorAsync(
        string color, int limit = 100)
        // The filter endpoint is: /users/filter?key=hair.color&value=Red
        => SendAsync(HttpMethod.Get,
            $"users/filter?key=hair.color&value={Uri.EscapeDataString(color)}&limit={limit}");

    public Task<(HttpResponseMessage Response, JsonObject Body)> AddUserAsync(JsonObject user)
        => SendAsync(HttpMethod.Post, "users/add", user);

    // Products -------------------------------------------------------------

    public Task<(HttpResponseMessage Response, JsonObject Body)> SearchProductsAsync(string query)
        => SendAsync(HttpMethod.Get, $"products/search?q={Uri.EscapeDataString(query)}");

    public Task<(HttpResponseMessage Response, JsonObject Body)> GetProductsPagedAsync(
        int limit, int skip)
        // skip is zero-based: the 15th product is limit=1, skip=14.
        => SendAsync(HttpMethod.Get, $"products?limit={limit}&skip={skip}");

    public Task<(HttpResponseMessage Response, JsonObject Body)> GetProductAsync(int id)
        => SendAsync(HttpMethod.Get, $"products/{id}");

    public Task<(HttpResponseMessage Response, JsonObject Body)> UpdateProductTitleAsync(
        int id, string title)
        // PUT replaces the fields sent; DummyJSON echoes the updated product.
        => SendAsync(HttpMethod.Put, $"products/{id}", new { title });

    // Carts ----------------------------------------------------------------

    public Task<(HttpResponseMessage Response, JsonObject Body)> AddCartAsync(
        int userId, IEnumerable<(int Id, int Quantity)> products)
        => SendAsync(HttpMethod.Post, "carts/add", new
        {
            userId,
            products = products
                .Select(p => new { id = p.Id, quantity = p.Quantity })
                .ToArray()
        });

    public Task<(HttpResponseMessage Response, JsonObject Body)> DeleteCartAsync(int id)
        => SendAsync(HttpMethod.Delete, $"carts/{id}");
}
