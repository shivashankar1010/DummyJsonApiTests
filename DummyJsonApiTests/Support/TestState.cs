using System.Text.Json.Nodes;
using DummyJsonApiTests.Clients;

namespace DummyJsonApiTests.Support;

/// <summary>
/// Shared state for one scenario. Reqnroll creates a fresh instance of
/// every step-definition class per scenario, so state that has to cross
/// step classes (last response, last body, the API client with its token)
/// lives here and is passed in by constructor injection.
/// One client per scenario keeps the login token available to the
/// Auth steps without using statics or globals.
/// </summary>
public class TestState
{
    public DummyJsonApiClient Api { get; } = new();

    public HttpResponseMessage? LastResponse { get; set; }

    public JsonObject? LastBody { get; set; }

    /// <summary>Save a response + parsed body, and return the body for convenience.</summary>
    public JsonObject Save(HttpResponseMessage response, JsonObject body)
    {
        LastResponse = response;
        LastBody = body;
        return body;
    }

    public void RequireLastBody()
    {
        if (LastBody is null || LastResponse is null)
        {
            throw new InvalidOperationException("No API response has been saved yet in this scenario.");
        }
    }
}
