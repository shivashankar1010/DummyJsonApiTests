# DummyJSON API Test Automation Framework
C# (.NET 8) + Reqnroll (Gherkin) + NUnit + FluentAssertions + HttpClient. 9 scenarios: Auth 2, Users 2, Products 3, Cart 2.
## Run
dotnet test
Env overrides: DUMMYJSON_BASE_URL, DUMMYJSON_USER (default emilys), DUMMYJSON_PASS (default emilyspass)
## Design decisions
- HttpClient over Playwright/RestSharp: no extra dependency, full control over status/body. Playwright is browser-first.
- Reqnroll (SpecFlow successor): .feature files are the spec, Steps.cs is thin.
- ScenarioContext store for token / last response, no statics.
- Stateless mock: DummyJSON does NOT persist POST/PUT/PATCH/DELETE. Tests assert status + echoed payload, never re-GET to prove persistence. Delete asserts isDeleted:true in DELETE response.
- Cart: discountedTotal is a PRICE, total discounted percentage is a %. Cart API does not reliably return per-product discountPercentage, so test validates derived invariant (total-discountedTotal)/total*100 in [0,100] and discountedTotal <= total.
- Pagination: GET /products?limit=1&skip=14 returns ONLY product 15 (id 15).
- Live-data: red-hair count, iPhone price, product 15 asserted as >0/shape not hard-coded exact values.
## AI disclaimer
AI assistance was used to scaffold boilerplate, step definitions and this README. Reviewed against DummyJSON behaviour.
## Push to GitHub
git init; git add .; git commit -m "DummyJSON API automation framework - 9 Gherkin scenarios"; git branch -M main; git remote add origin https://github.com/shivashankar1010/DummyJsonApiTests.git; git push -u origin main

## Negative cases + CI
- `Features/Negative.feature` (5 scenarios): invalid login -> 400 + message, GET/PUT non-existent product 999999 -> 404, DELETE non-existent cart 999999 -> 404, empty search -> 200 (no crash). Note: DummyJSON returns 400 (not 401) for bad login - asserted as 400.
- `.github/workflows/dotnet-test.yml`: runs on push/PR to main + manual dispatch, setup .NET 8, restore/build/test, uploads .trx results. Uses public demo creds via env vars (no secrets needed - DummyJSON is a public mock API).
