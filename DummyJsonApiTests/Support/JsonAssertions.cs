using System.Text.Json.Nodes;
using NUnit.Framework;

namespace DummyJsonApiTests.Support;

/// <summary>Small helpers so step definitions assert on JSON without repeating casts.</summary>
public static class JsonAssertions
{
    public static void AssertStatusOk(HttpResponseMessage response, int expected = 200)
    {
        Assert.That((int)response.StatusCode, Is.EqualTo(expected),
            $"Expected HTTP {expected} but got {(int)response.StatusCode} {response.StatusCode}.");
    }

    public static string RequiredString(JsonObject body, string field)
    {
        var value = body[field]?.GetValue<string>();
        Assert.That(value, Is.Not.Null.And.Not.Empty, $"Expected a non-empty string in field '{field}'.");
        return value!;
    }

    public static double RequiredNumber(JsonObject body, string field)
    {
        var node = body[field];
        Assert.That(node, Is.Not.Null, $"Expected a number in field '{field}'.");
        return node!.GetValue<double>();
    }

    public static int RequiredInt(JsonObject body, string field)
    {
        var node = body[field];
        Assert.That(node, Is.Not.Null, $"Expected an integer in field '{field}'.");
        return node!.GetValue<int>();
    }
}
