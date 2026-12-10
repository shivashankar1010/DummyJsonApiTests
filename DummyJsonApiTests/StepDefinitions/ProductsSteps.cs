using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.StepDefinitions;

[Binding]
public class ProductsSteps
{
    private readonly TestState _state;

    public ProductsSteps(TestState state) => _state = state;

    // 3a ---------------------------------------------------------------------

    [When(@"I search for the product ""(.*)""")]
    public async Task WhenISearchForTheProduct(string query)
    {
        var (response, body) = await _state.Api.SearchProductsAsync(query);
        _state.Save(response, body);
    }

    [Then(@"exactly (\d+) product should be returned")]
    public void ThenExactlyNProductsShouldBeReturned(int expected)
    {
        _state.RequireLastBody();
        var products = _state.LastBody!["products"]?.AsArray();
        Assert.That(products, Is.Not.Null);
        Assert.That(products!.Count, Is.EqualTo(expected));
    }

    [Then(@"the product should have id (\d+), title ""(.*)"" and price ([\d.]+)")]
    public void ThenTheProductShouldHaveIdTitleAndPrice(int id, string title, double price)
    {
        _state.RequireLastBody();
        var products = _state.LastBody!["products"]?.AsArray();
        Assert.That(products, Is.Not.Null.And.Count.EqualTo(1),
            "This step expects a response containing exactly one product.");

        var product = products![0]!.AsObject();
        Assert.Multiple(() =>
        {
            Assert.That(JsonAssertions.RequiredInt(product, "id"), Is.EqualTo(id));
            Assert.That(JsonAssertions.RequiredString(product, "title"), Is.EqualTo(title));
            Assert.That(JsonAssertions.RequiredNumber(product, "price"),
                Is.EqualTo(price).Within(0.001));
        });
    }

    // 3b ---------------------------------------------------------------------

    [When(@"I request (\d+) product skipping the first (\d+) products")]
    public async Task WhenIRequestProductsWithPagination(int limit, int skip)
    {
        var (response, body) = await _state.Api.GetProductsPagedAsync(limit, skip);
        _state.Save(response, body);
    }

    [Then(@"the response should contain only (\d+) product")]
    public void ThenTheResponseShouldContainOnlyNProducts(int expected)
    {
        _state.RequireLastBody();
        var products = _state.LastBody!["products"]?.AsArray();
        Assert.That(products, Is.Not.Null);
        Assert.That(products!.Count, Is.EqualTo(expected),
            "The paged response should contain ONLY this product, not a full page.");
        Assert.That(JsonAssertions.RequiredInt(_state.LastBody!, "limit"), Is.EqualTo(expected));
    }

    // 3c ---------------------------------------------------------------------

    [When(@"I update the title of product (\d+) to ""(.*)""")]
    public async Task WhenIUpdateTheTitleOfTheProduct(int id, string title)
    {
        var (response, body) = await _state.Api.UpdateProductTitleAsync(id, title);
        _state.Save(response, body);
    }

    [Then(@"the product title in the response should be ""(.*)""")]
    public void ThenTheProductTitleShouldBe(string title)
    {
        _state.RequireLastBody();
        Assert.That(JsonAssertions.RequiredString(_state.LastBody!, "title"), Is.EqualTo(title));
    }

    [Then(@"the product id in the response should still be (\d+)")]
    public void ThenTheProductIdShouldStillBe(int id)
    {
        _state.RequireLastBody();
        Assert.That(JsonAssertions.RequiredInt(_state.LastBody!, "id"), Is.EqualTo(id));
    }
}
