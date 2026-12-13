---

## API Regression Test Suite (Newman)

### Export OpenAPI Spec
With the API running (`dotnet run --project AddisEats.Api --launch-profile https`):
```bash
curl -k https://localhost:7001/swagger/v1/swagger.json -o docs/openapi.json
```

### Run the Suite Twice in a Row & Generate HTML Report
```bash
# Set the seeded restaurant password for the upload check (never commit secrets)
export TEST_PASSWORD="AddisEats!2026"   # PowerShell: $env:TEST_PASSWORD="AddisEats!2026"

newman run tests/AddisEats.postman_collection.json \
  --environment tests/local.postman_environment.json \
  --env-var "customerPassword=$TEST_PASSWORD" \
  --env-var "restaurantPassword=$TEST_PASSWORD" \
  --insecure \
  --reporters cli,htmlextra \
  --reporter-htmlextra-export docs/api-tests.html
```