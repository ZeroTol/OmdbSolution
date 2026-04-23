# 🎬 OmdbBlazor — Blazor WebAssembly Movie Search UI

OmdbBlazor is a **Blazor WebAssembly** frontend for browsing movies using the OMDb API through the OmdbAPI backend.  
It provides a modern UI for searching movies, viewing detailed information, and navigating recent search history.

---

## 🚀 Features

### 🔍 Movie Search
- Search movies by title
- Displays posters, titles, and release years
- Click any movie to open full details

### 🎞 Movie Details Page
Shows complete metadata:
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
- Items are clickable — restores previous search instantly

### 🎨 UI & UX
- Built with **Bootstrap 5**
- Loading indicators
- Error messages
- Responsive layout

---

## 📁 Project Structure

- `wwwroot/` — Static assets (CSS, JS)
- `Pages/` — Blazor components for pages (Search, Details)
- `Services/` — API service for OMDb calls
- `Models/` — C# classes for movie data
- `Shared/` — Shared components (e.g. SearchHistory)
- `Program.cs` — App entry point, service registration
- `App.razor` — Root component with routing


---

## 🧩 Dependencies

OmdbBlazor uses:

- **Blazor WebAssembly**
- **Bootstrap 5**
- **HttpClient**
- **Dependency Injection**
- **Shared DTOs** from `OmdbShared` project

---

## ⚙️ Configuration

The Blazor client communicates with the backend API at:

```csharp
https://localhost:7074/api/movies
```


If your API runs on a different port, update:

`Program.cs` → ApiClient base address

```csharp
builder.Services.AddScoped(sp =>
    new ApiClient(new HttpClient { BaseAddress = new Uri("https://localhost:7074") }));
```

## 🔧 Run App

```bash
    dotnet run
```

The Blazor app will be available at:

```
    https://localhost:5001
    http://localhost:5000
```
