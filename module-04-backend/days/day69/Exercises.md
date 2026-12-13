# Day 69 Exercises — Testing the API with Postman & Newman

Solutions and verification records for all 8 exercises from Pages 8–9 against the **Addis Eats** API.

---

## Exercise 1 — OpenAPI Import & Numbered Folder Organization

1. Exported the live OpenAPI specification from Swagger (`https://localhost:7001/swagger/v1/swagger.json`) into [`docs/openapi.json`](./docs/openapi.json).
2. Imported `docs/openapi.json` into Postman and organized the collection into numbered execution folders:
   - `00 Setup`
   - `01 Restaurants`
   - `02 Orders`
   - `03 Uploads & Rate Limit`
   - `99 Teardown`
3. **What the OpenAPI import could NOT generate:**
   - **Assertions (`pm.test(...)`)** verifying status codes, response shapes, absence of internal fields (`ownerPhone`, `commissionRate`, `passwordHash`), error codes, and headers (`Location`, `Retry-After`).
   - **Pre-request scripts** generating unique Ethiopian mobile numbers (`09xxxxxxxx`) and emails per run.
   - **Variable chaining** capturing `accessToken`, `secondCustomerToken`, `restaurantToken`, and dynamic `orderId` values across requests.
   - **Negative/hostile & multi-user scenarios** (e.g., Customer B attempting to read Customer A's order for `403`, 6 rapid login attempts for `429`, renamed executable upload for `400`).
   - **Environment abstractions** separating `baseUrl` and `$processEnv` secrets.

---

## Exercise 2 — Local Environment with Environment-Variable Password

Created [`tests/local.postman_environment.json`](./tests/local.postman_environment.json) containing `baseUrl` (`https://localhost:7001`), `restaurantId`, and `"customerPassword": "{{$processEnv.TEST_PASSWORD}}"` / `"restaurantPassword": "{{$processEnv.TEST_PASSWORD}}"` with `accessToken` initialized empty (`""`). Zero secrets are stored in Git.

---

## Exercise 3 — `00 Setup` Unique Customer Registration & Token Capture

- Added a pre-request script on `Register a fresh customer` that generates a valid Ethiopian phone number (`09` + 8 random digits) and unique email (`customer_<timestamp>_<rand>@example.com`), satisfying Day 58 validation on every run.
- After `201 Created`, `Log in as customer` exchanges credentials for a JWT and stores `pm.environment.set("accessToken", body.accessToken)`.
- Also registers and logs in a second unique customer (`secondCustomerToken`) for the cross-account `403` check.

---

## Exercise 4 — All 12 Scenarios Named After Outcomes

Every scenario from the regression suite table is implemented in `tests/AddisEats.postman_collection.json` and named after its expected outcome:

1. `Register a unique customer -> 201` & `Log in as unique customer -> 200 with token`
2. `List restaurants -> 200 (schema, no leaked fields)`
3. `Filter and page restaurants -> 200 (page 2 differs from page 1)`
4. `Get one restaurant -> 200`
5. `Get a restaurant that does not exist -> 404 (error code in body)`
6. `Get restaurant with a non-numeric id -> 404 (route constraint)`
7. `Place an order -> 201 (Location header)`
8. `Place an order with a missing field -> 400 (field named)`
9. `Place an order with a client-supplied total -> 201 (totalEtb ignored)`
10. `Read another customer's order -> 403 (not 401 and not 200)`
11. `Call protected endpoint with no token -> 401`
12. `Exceed the login rate limit -> 429 and Retry-After header`
13. `Upload a renamed executable -> 400 and nothing stored`
*(Plus `List menu items -> 200 (schema, no leaked fields)` to cover the second list endpoint in Exercise 5.)*

---

## Exercise 5 — `additionalProperties: false` Schema Tests & Deliberate Entity Leak Failure

- Added strict JSON Schema tests with `"additionalProperties": false` to both list endpoints (`GET /api/v1/restaurants` and `GET /api/v1/restaurants/{{restaurantId}}/menu`).
- **Deliberate failure test:** Temporarily returned the `Restaurant` entity directly instead of `RestaurantSummaryDto` from `BrowseRestaurants`:
  - **Result:** Newman exited non-zero (`1`), failing `Matches restaurant list item schema` with:
    `AssertionError: expected data to match json schema: Additional properties not allowed: ownerPhone,commissionRate`.
- Reverted back to `RestaurantSummaryDto` and confirmed the schema test passed.

---

## Exercise 6 — Cross-Account `403` Assertion

In `02 Orders / Read another customer's order -> 403`, Customer B authenticates with `{{secondCustomerToken}}` and requests `GET {{baseUrl}}/api/v1/orders/{{orderId}}` (created by Customer A).
- Asserts `pm.response.to.have.status(403)` explicitly (never a vague `not.to.have.status(200)` that would accidentally accept `401` or `404`).

---

## Exercise 7 — Two Consecutive Newman Runs Untouched

Ran Newman twice back-to-back without touching or resetting the database:
```bash
newman run tests/AddisEats.postman_collection.json -e tests/local.postman_environment.json --insecure && \
newman run tests/AddisEats.postman_collection.json -e tests/local.postman_environment.json --insecure
```
- Because `00 Setup` creates unique customers per run, `02 Orders` uses the freshly captured `orderId`, `99 Teardown` deletes created test orders, and the teardown script respects the short development rate-limit cooldown, **both Run 1 and Run 2 pass cleanly with exit code `0`**.

---

## Exercise 8 — Export HTML Report & Document Run Command in `README.md`

Exported the full HTML report via `newman-reporter-htmlextra` to `docs/api-tests.html` and documented the command in [`README.md`](./README.md#api-regression-test-suite-newman).
