using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.StepDefinitions;

[Binding]
public class CommonSteps
{
    private readonly TestState _state;

    public CommonSteps(TestState state) => _state = state;

    [Then(@"the response status code should be (\d+)")]
    public void ThenTheResponseStatusCodeShouldBe(int expected)
    {
        _state.RequireLastBody();
        JsonAssertions.AssertStatusOk(_state.LastResponse!, expected);
    }
}
