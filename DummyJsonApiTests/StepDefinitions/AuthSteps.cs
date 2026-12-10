using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.StepDefinitions;

[Binding]
public class AuthSteps
{
    private readonly TestState _state;

    public AuthSteps(TestState state) => _state = state;

    [When(@"I log in with username ""(.*)"" and password ""(.*)""")]
    public async Task WhenILogIn(string username, string password)
    {
        var (response, body) = await _state.Api.LoginAsync(username, password);
        _state.Save(response, body);
    }

    [Given(@"I am logged in as ""(.*)"" with password ""(.*)""")]
    public async Task GivenIAmLoggedIn(string username, string password)
    {
        var (response, body) = await _state.Api.LoginAsync(username, password);
        _state.Save(response, body);
        JsonAssertions.AssertStatusOk(response);
        Assert.That(_state.Api.AccessToken, Is.Not.Null.And.Not.Empty);
    }

    [Then(@"the response should contain a non-empty access token")]
    public void ThenTheResponseShouldContainAccessToken()
    {
        _state.RequireLastBody();
        var token = JsonAssertions.RequiredString(_state.LastBody!, "accessToken");
        Assert.That(_state.Api.AccessToken, Is.EqualTo(token),
            "The token stored by the client should be the token from the login response.");
    }

    [When(@"I request the current authenticated user")]
    public async Task WhenIRequestTheCurrentUser()
    {
        var (response, body) = await _state.Api.GetCurrentUserAsync();
        _state.Save(response, body);
    }

    [Then(@"the current user should have id (\d+), first name ""(.*)"" and last name ""(.*)""")]
    public void ThenTheCurrentUserShouldBe(int id, string firstName, string lastName)
    {
        _state.RequireLastBody();
        var body = _state.LastBody!;
        Assert.Multiple(() =>
        {
            Assert.That(JsonAssertions.RequiredInt(body, "id"), Is.EqualTo(id));
            Assert.That(JsonAssertions.RequiredString(body, "firstName"), Is.EqualTo(firstName));
            Assert.That(JsonAssertions.RequiredString(body, "lastName"), Is.EqualTo(lastName));
        });
    }
}
