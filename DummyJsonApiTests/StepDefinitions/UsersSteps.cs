using System.Text.Json.Nodes;
using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.StepDefinitions;

[Binding]
public class UsersSteps
{
    private readonly TestState _state;

    // Built up across the three "add a new user" steps, sent in the final step.
    private readonly JsonObject _newUser = new();
    private JsonObject _expectedAddress = new();

    public UsersSteps(TestState state) => _state = state;

    // 2a ---------------------------------------------------------------------

    [When(@"I request users with hair colour ""(.*)""")]
    public async Task WhenIRequestUsersWithHairColour(string colour)
    {
        // Fetch the matching users (limit 100 covers the current
        // red-hair total of 25) so both the total and every returned
        // user can be checked from one response.
        var (response, body) = await _state.Api.GetUsersByHairColorAsync(colour, limit: 100);
        _state.Save(response, body);
    }

    [Then(@"the total number of users with red hair should be greater than 0")]
    public void ThenTheTotalNumberOfRedHairedUsersShouldBeGreaterThanZero()
    {
        _state.RequireLastBody();
        var total = JsonAssertions.RequiredInt(_state.LastBody!, "total");
        Assert.That(total, Is.GreaterThan(0),
            $"Expected at least one user with red hair, but the API reported total={total}.");
        TestContext.Out.WriteLine($"Users with red hair (total from API): {total}");
    }

    [Then(@"every returned user should have hair colour ""(.*)""")]
    public void ThenEveryReturnedUserShouldHaveHairColour(string expectedColour)
    {
        _state.RequireLastBody();
        var users = _state.LastBody!["users"]?.AsArray();
        Assert.That(users, Is.Not.Null.And.Not.Empty, "Expected a non-empty 'users' array.");

        foreach (var user in users!)
        {
            var colour = user?["hair"]?["color"]?.GetValue<string>();
            Assert.That(colour, Is.EqualTo(expectedColour),
                $"User {user?["id"]} has hair colour '{colour}', expected '{expectedColour}'.");
        }
    }

    // 2b ---------------------------------------------------------------------

    [When(@"I add a new user with the following details:")]
    public void WhenIAddANewUserWithTheFollowingDetails(Table table)
    {
        foreach (var row in table.Rows)
        {
            var field = row["Field"];
            var value = row["Value"];
            _newUser[field] = field == "age" ? int.Parse(value) : value;
        }
    }

    [When(@"the new user has hair colour ""(.*)"" and hair type ""(.*)""")]
    public void WhenTheNewUserHasHair(string colour, string type)
    {
        _newUser["hair"] = new JsonObject { ["color"] = colour, ["type"] = type };
    }

    [When(@"the new user lives at ""(.*)"", ""(.*)"", ""(.*)"", ""(.*)"", ""(.*)""")]
    public async Task WhenTheNewUserLivesAt(
        string address, string city, string state, string postalCode, string country)
    {
        _expectedAddress = new JsonObject
        {
            ["address"] = address,
            ["city"] = city,
            ["state"] = state,
            ["postalCode"] = postalCode,
            ["country"] = country
        };
        _newUser["address"] = _expectedAddress.DeepClone();

        // POST /users/add. DummyJSON returns 201 and echoes the new user
        // (with an id). It does NOT save it — see the challenge notes.
        var (response, body) = await _state.Api.AddUserAsync(_newUser);
        _state.Save(response, body);
    }

    [Then(@"the created user should echo back first name ""(.*)"", last name ""(.*)"" and age (\d+)")]
    public void ThenTheCreatedUserShouldEchoBackNameAndAge(string firstName, string lastName, int age)
    {
        _state.RequireLastBody();
        var body = _state.LastBody!;
        Assert.Multiple(() =>
        {
            Assert.That(JsonAssertions.RequiredString(body, "firstName"), Is.EqualTo(firstName));
            Assert.That(JsonAssertions.RequiredString(body, "lastName"), Is.EqualTo(lastName));
            Assert.That(JsonAssertions.RequiredInt(body, "age"), Is.EqualTo(age));
            Assert.That(JsonAssertions.RequiredInt(body, "id"), Is.GreaterThan(0));
        });
    }

    [Then(@"the created user should echo back hair colour ""(.*)"" and hair type ""(.*)""")]
    public void ThenTheCreatedUserShouldEchoBackHair(string colour, string type)
    {
        _state.RequireLastBody();
        var hair = _state.LastBody!["hair"]?.AsObject();
        Assert.That(hair, Is.Not.Null, "Expected a 'hair' object in the created user.");
        Assert.Multiple(() =>
        {
            Assert.That(hair!["color"]?.GetValue<string>(), Is.EqualTo(colour));
            Assert.That(hair!["type"]?.GetValue<string>(), Is.EqualTo(type));
        });
    }

    [Then(@"the created user should echo back the full address")]
    public void ThenTheCreatedUserShouldEchoBackTheFullAddress()
    {
        _state.RequireLastBody();
        var address = _state.LastBody!["address"]?.AsObject();
        Assert.That(address, Is.Not.Null, "Expected an 'address' object in the created user.");

        foreach (var (field, expected) in _expectedAddress)
        {
            Assert.That(address![field]?.GetValue<string>(), Is.EqualTo(expected?.GetValue<string>()),
                $"Address field '{field}' did not echo back as expected.");
        }
    }
}
