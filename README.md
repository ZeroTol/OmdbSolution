# 🎬 OmdbSolution — Full‑Stack Movie Search App
Blazor WebAssembly + ASP.NET Core API + SQLite + OMDb API

OmdbSolution is a complete full‑stack application for searching movies, viewing detailed information, and tracking recent search history.  
It consists of three projects:

- **OmdbAPI** — ASP.NET Core Web API (backend)
- **OmdbBlazor** — Blazor WebAssembly UI (frontend)
- **OmdbShared** — shared DTOs and models used by both client and server

The system integrates with the **OMDb API** to fetch movie data and uses **SQLite** to store search history.

---

## 🧱 Solution Structure

- `OmdbAPI/` — ASP.NET Core Web API project
- `OmdbBlazor/` — Blazor WebAssembly frontend project
- `OmdbShared/` — Class library with shared models and DTOs
- `OmdbAPI.Tests/` — Unit test project for the API backend


---

## 🚀 Features

### 🔍 Movie Search
- Search movies by title
- Results include poster, title, and year
- Clicking a movie opens the details page

### 🎞 Movie Details
Displays full metadata:
- Poster
- Plot
- Genre
- Runtime
- Director / Writer / Actors
- Ratings (IMDb, Rotten Tomatoes, Metacritic)
- Awards

### 🕒 Search History
- Stores last **5 searches**
- Shows timestamp
- Shows results count
- Clickable — restores previous search instantly

### 🧪 Unit Tests
- Controller tests (MoviesController)
- Service tests (SearchHistoryService)
- Uses **xUnit**, **FluentAssertions**, **Moq**, **InMemory EF Core**

---

## 🛠 Technologies Used

- **.NET 8**
- **Blazor WebAssembly**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQLite**
- **Bootstrap 5**
- **OMDb API**
- **xUnit + FluentAssertions + Moq**

---

## ⚙️ Backend API Endpoints (OmdbAPI)

- `GET /api/movies/search?query={title}` — Search movies by title
- `GET /api/movies/details?imdbId={id}` — Get detailed movie information
- `GET /api/movies/history` — Get last 5 search queries


The API stores search history in SQLite and returns typed DTOs from OmdbShared.

---

## 🔧 Configuration

### OMDb API Key
Add your OMDb key to:

`OmdbAPI/appsettings.json`

```json
"Omdb": {
  "ApiKey": "YOUR_KEY_HERE"
}
```

### Database (SQLite)
The API uses SQLite to store search history. The connection string is in `appsettings.json`:
```json
"ConnectionStrings": {
    "DefaultConnection": "Data Source=searchHistory.db"
}
```

#### Apply migrations:

```bash
cd OmdbAPI
dotnet ef migrations add InitialCreate
dotnet ef database update
```

#### Apply add ResultsCount::

```bash
dotnet ef migrations add AddResultsCount
dotnet ef database update
```

## ▶️ Running the Application

#### 1. Start the API

```bash
cd OmdbAPI
dotnet run
```

#### 2. Start the Blazor client

```bash
cd OmdbBlazor
dotnet run
```

## 🧪 Running Tests

```bash
dotnet test
```

#### Covers:

    MoviesController

    SearchHistoryService

    Error handling

    Input validation

## 📄 Projects Overview

### OmdbAPI

    ASP.NET Core backend

    Handles search, details, and history

    Stores last 5 searches

    Uses EF Core + SQLite

###  OmdbBlazor

    Blazor WebAssembly UI

    Search page, details page, history page

    Uses ApiClient + SearchStateService

###  OmdbShared

    Shared DTOs and models

    Ensures consistent data across client and server
