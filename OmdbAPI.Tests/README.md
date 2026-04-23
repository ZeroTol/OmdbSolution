# 🧪 OmdbAPI.Tests — Unit Test Suite for OMDb Backend

This project contains the automated unit tests for the **OmdbAPI** backend service.  
The tests are written using **xUnit**, **Moq**, **FluentAssertions**, and **EF Core InMemory** to ensure full isolation and deterministic behavior.

The test suite covers:

- ✔ OmdbService (mocked HttpClient)
- ✔ SearchHistoryService (EF Core InMemory)
- ✔ MoviesController (mocked services)

---

## 🚀 Technologies Used

- **xUnit** — test framework
- **Moq** — mocking library
- **FluentAssertions** — expressive assertions
- **EF Core InMemory** — lightweight in‑memory database for testing
- **.NET 9**

---

## 📂 Project Structure

- **Services**: Contains unit tests for the service layer (OmdbService, SearchHistoryService).
- **Controllers**: Contains unit tests for the API controllers (MoviesController).
- **TestHelpers**: Contains helper classes for setting up mocks and test data.

---

## 🧪 What Is Tested

### ✔ OmdbServiceTests
- Mocks `HttpClient` using a custom `HttpMessageHandler`
- Verifies:
    - Movie search returns parsed results
    - Movie details are correctly mapped
    - Null/invalid responses are handled safely

### ✔ SearchHistoryServiceTests
- Uses `EF Core InMemory` to simulate SQLite
- Verifies:
    - New queries are added
    - Duplicate queries update timestamp
    - Only the last 5 queries are kept

### ✔ MoviesControllerTests
- Mocks both services (`IOmdbService`, `ISearchHistoryService`)
- Verifies:
    - `/search` returns `200 OK`
    - `/details` returns `404 NotFound` when movie is missing
    - `/history` returns `200 OK`

---

## 🛠 Running the Tests

From the solution root:

```bash
dotnet test OmdbAPI.Tests
```

This will execute all unit tests and provide a summary of the results in the console output.


---

## 📦 Required NuGet Packages

Make sure the test project includes:

- `xunit`
- `xunit.runner.visualstudio`
- `Moq`
- `FluentAssertions`
- `Microsoft.EntityFrameworkCore.InMemory`

Install via CLI:

```bash
dotnet add OmdbAPI.Tests package xunit
dotnet add OmdbAPI.Tests package xunit.runner.visualstudio
dotnet add OmdbAPI.Tests package Moq
dotnet add OmdbAPI.Tests package FluentAssertions
dotnet add OmdbAPI.Tests package Microsoft.EntityFrameworkCore.InMemory
```

---


## 🎯 Purpose of This Test Suite

These tests ensure that:

- The backend behaves correctly without relying on external services
- OMDb API calls are validated through mocked responses
- Database logic is deterministic and isolated
- Controllers return the correct HTTP responses
