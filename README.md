# DummyJsonApiTests — STA API Coding Challenge

API test automation framework in **C# (.NET 8)** with **Gherkin (Reqnroll + NUnit)**
and plain **HttpClient**, testing the public [DummyJSON](https://dummyjson.com/docs) REST API.

## The 9 scenarios

| # | Area | Scenario |
|---|------|----------|
| 1a | Auth | Log in (`POST /auth/login`) and store the access token |
| 1b | Auth | `GET /auth/me` — validate id 1, first name Emily, last name Johnson |
| 2a | Users | `GET /users/filter?key=hair.color&value=Red` — how many users have red hair (25 at the time of writing) |
| 2b | Users | `POST /users/add` — new user with first/last name, age, gender, hair colour & type, full address |
| 3a | Products | `GET /products/search?q=iPhone 13 Pro` — price 1099.99 (id 123) |
| 3b | Products | `GET /products?limit=1&skip=14` — the 15th product only: id 15, "Wooden Bathroom Sink With Mirror", 799.99 |
| 3c | Products | `PUT /products/121` — update the title, validate the echoed title, id still 121 |
| 4a | Carts | `POST /carts/add` — 5 products, validate the total **discounted percentage** |
| 4b | Carts | `DELETE /carts/1` — validate id 1 and `isDeleted: true` |

## Run it

Prerequisites: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
and internet access to `https://dummyjson.com`.

```powershell
dotnet restore
dotnet test
```

Run one feature only:

```powershell
dotnet test --filter "FullyQualifiedName~Products"
```

## Project layout

```text
DummyJsonApiTests/
  Clients/DummyJsonApiClient.cs   # every HTTP call, in one place
  Features/*.feature              # the 9 Gherkin scenarios
  StepDefinitions/                # Reqnroll [Binding] step classes
    AuthSteps.cs  UsersSteps.cs  ProductsSteps.cs  CartSteps.cs  CommonSteps.cs
  Support/
    TestState.cs                  # per-scenario state: client + last response
    JsonAssertions.cs             # small JSON / status-code helpers
```

## Decisions I made

1. **HttpClient, not RestSharp or Playwright.NET.** The challenge allows any
   .NET client. HttpClient is built in, has no extra dependency to learn or
   maintain, and `System.Text.Json` (`JsonObject` / `JsonNode`) is enough for
   these payloads. No browser is involved, so Playwright.NET would add
   nothing here.
2. **Reqnroll, not SpecFlow.** Reqnroll is the maintained successor to
   SpecFlow for Gherkin in .NET, with the same `[Binding]` / `[Given]`
   / `[When]` / `[Then]` style. NUnit is the test runner.
3. **One client, thin steps.** All HTTP lives in `DummyJsonApiClient`;
   step definitions only translate Gherkin into client calls and assertions.
   That keeps the feature files readable by a non-developer.
4. **Per-scenario state, no statics.** `TestState` (client + last response)
   is created fresh per scenario and injected into the step classes, so
   scenarios do not leak a token or a response into each other.
5. **DummyJSON is stateless — assert the response, not persistence.**
   Writes are simulated: `POST /users/add` returns 201 and echoes the user,
   `PUT /products/121` echoes the new title, `DELETE /carts/1` echoes
   `isDeleted: true`, but nothing is saved. So no test does a follow-up GET
   expecting the change to still be there. Scenario 1b logs in itself
   rather than depending on 1a having run first.
6. **Don't hard-code values the API can change.** The red-hair count is
   asserted as `total > 0` with every returned user checked, not as a fixed
   number. For the cart (4a), each product's `discountPercentage` is first
   read from `GET /products/{id}` and summed, then compared with the sum of
   `discountPercentage` in the cart response. (For products 1–5 that sum was
   62.11 at the time of writing: 10.48 + 18.19 + 9.84 + 12.16 + 11.44.)
   Fixed values are only asserted where the challenge names them
   (iPhone 13 Pro price, the 15th product, Emily Johnson).
7. **"Discounted percentage total" ≠ `discountedTotal`.** The cart response
   has `discountedTotal` (a price) and, per product, `discountPercentage`.
   Scenario 4a sums the five `discountPercentage` values — that is the
   percentage total the challenge asks for.
8. **Pagination, zero-based.** The 15th product is `limit=1&skip=14`, and
   scenario 3b also asserts `limit == 1` and only one product in the
   response, so the response object contains only that product.
9. **Demo credentials are public.** `emilys` / `emilyspass` is DummyJSON's
   published demo account. No real password is in this repo.

## AI use — disclaimer

As requested in the challenge: AI (Muse) was used to help draft this
framework — the structure, the Gherkin scenarios and the C# code. I reviewed
the code, checked the endpoints and the expected values against the live
DummyJSON API (see the values noted above), and I am responsible for the
final submission.

## Uploading to GitHub

This repo is ready to push as-is. Either:

```powershell
git init
git add .
git commit -m "STA API coding challenge: DummyJSON tests in C# with Reqnroll"
git branch -M main
git remote add origin https://github.com/shivashankar1010/DummyJsonApiTests.git
git push -u origin main
```

…or, on the GitHub **Upload files** page for that repo, drag in the whole
folder (not just one file — the `.csproj`, `.sln` and feature files all
need to be there together). GitHub's web upload does not run the tests;
run `dotnet test` locally first and make sure all 9 scenarios pass.
