# 📦 OmdbShared — Shared Models & DTO Library

OmdbShared is a class library containing **shared models and DTOs** used by both:

- **OmdbAPI** (ASP.NET Core backend)
- **OmdbBlazor** (Blazor WebAssembly frontend)

It ensures consistent data structures across the entire solution and eliminates duplication.

---

## 🎯 Purpose

The OmdbShared project provides:

- Strongly‑typed models for OMDb API responses
- DTOs used by the Blazor client
- Shared entities such as `SearchHistoryEntry`
- A single source of truth for movie‑related data structures

This allows the API and Blazor client to communicate using the same types.

---

## 📁 Project Structure

- `Models/` — Contains C# classes representing OMDb API responses (e.g. `MovieSearchResult`, `MovieDetails`).
- `DTOs/` — Contains data transfer objects used by the Blazor client (e.g. `MovieDto`, `SearchHistoryDto`).
- `Entities/` — Contains shared entity models (e.g. `SearchHistoryEntry`) that may be used by both projects.


---

## 🧩 Included Models

### 🎞 MovieSearchResult
Represents a single movie item returned from a search query.

### 🎬 MovieDetails
Represents full movie metadata including plot, ratings, cast, and poster.

### 🌐 OmdbApiResponse
Raw OMDb API response model used for deserialization.

### 🎟 OmdbItem
Represents a single item inside the OMDb `"Search"` array.

### ⭐ Rating
Represents a rating from IMDb, Rotten Tomatoes, or Metacritic.

### 🕒 SearchHistoryEntry
Represents a stored search entry with:
- Query
- Timestamp
- ResultsCount

Used by the API and Blazor UI.

---

## 🔗 Usage

### In OmdbAPI
Used for:
- Deserializing OMDb responses
- Returning typed results to the Blazor client
- Storing search history entries

### In OmdbBlazor
Used for:
- Displaying search results
- Rendering movie details
- Showing search history

---

## 🛠 Requirements

- .NET 9.0+
- Referenced by both:
    - `OmdbAPI`
    - `OmdbBlazor`

Add reference:

```bash
dotnet add reference ../OmdbShared/OmdbShared.csproj
```
---

