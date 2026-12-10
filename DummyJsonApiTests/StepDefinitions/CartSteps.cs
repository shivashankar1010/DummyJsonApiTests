using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.StepDefinitions;

[Binding]
public class CartSteps
{
    private readonly TestState _state;

    // Sum of discountPercentage for the 5 products, read from the live
    // catalogue before the cart is created (see the note in Carts.feature).
    private double _expectedDiscountPercentageTotal;

    public CartSteps(TestState state) => _state = state;

    // 4a ---------------------------------------------------------------------

    [Given(@"I know the discount percentage of products (\d+), (\d+), (\d+), (\d+) and (\d+)")]
    public async Task GivenIKnowTheDiscountPercentages(
        int id1, int id2, int id3, int id4, int id5)
    {
        _expectedDiscountPercentageTotal = 0;
        foreach (var id in new[] { id1, id2, id3, id4, id5 })
        {
            var (response, body) = await _state.Api.GetProductAsync(id);
            JsonAssertions.AssertStatusOk(response);
            _expectedDiscountPercentageTotal += JsonAssertions.RequiredNumber(body, "discountPercentage");
        }

        TestContext.Out.WriteLine(
            $"Expected total discounted percentage (sum of 5 products): {_expectedDiscountPercentageTotal}");
    }

    [When(@"I add products (\d+), (\d+), (\d+), (\d+) and (\d+) to a cart for user (\d+)")]
    public async Task WhenIAddProductsToACart(
        int id1, int id2, int id3, int id4, int id5, int userId)
    {
        var products = new[] { id1, id2, id3, id4, id5 }
            .Select(id => (Id: id, Quantity: 1));
        var (response, body) = await _state.Api.AddCartAsync(userId, products);
        _state.Save(response, body);
    }

    [Then(@"the cart should contain (\d+) products")]
    public void ThenTheCartShouldContainNProducts(int expected)
    {
        _state.RequireLastBody();
        var products = _state.LastBody!["products"]?.AsArray();
        Assert.That(products, Is.Not.Null);
        Assert.That(products!.Count, Is.EqualTo(expected));
        Assert.That(JsonAssertions.RequiredInt(_state.LastBody!, "totalProducts"),
            Is.EqualTo(expected));
    }

    [Then(@"the total discounted percentage should equal the sum of the 5 products' discount percentages")]
    public void ThenTheTotalDiscountedPercentageShouldEqualTheSum()
    {
        _state.RequireLastBody();
        var products = _state.LastBody!["products"]?.AsArray();
        Assert.That(products, Is.Not.Null.And.Not.Empty);

        // Sum discountPercentage as returned *in the cart response itself*.
        var actualTotal = products!
            .Sum(p => p?["discountPercentage"]?.GetValue<double>() ?? 0);

        Assert.That(actualTotal, Is.EqualTo(_expectedDiscountPercentageTotal).Within(0.01),
            "Total discounted percentage (sum of discountPercentage) did not match " +
            "the sum read from the product catalogue before adding the cart. " +
            "Note: this is not 'discountedTotal', which is a price, not a percentage.");
    }

    // 4b ---------------------------------------------------------------------

    [When(@"I delete cart (\d+)")]
    public async Task WhenIDeleteCart(int id)
    {
        var (response, body) = await _state.Api.DeleteCartAsync(id);
        _state.Save(response, body);
    }

    [Then(@"the deleted cart response should have id (\d+) and isDeleted true")]
    public void ThenTheDeletedCartResponseShouldHaveIdAndIsDeleted(int id)
    {
        _state.RequireLastBody();
        var body = _state.LastBody!;
        Assert.Multiple(() =>
        {
            Assert.That(JsonAssertions.RequiredInt(body, "id"), Is.EqualTo(id));
            Assert.That(body["isDeleted"]?.GetValue<bool>(), Is.True);
        });
    }
}
