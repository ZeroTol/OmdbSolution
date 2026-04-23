# 📘 OMDb API Backend — ASP.NET Core (.NET 9) + SQLite

This project is the backend service for a movie search application powered by the **OMDb API**.  
It is built with **ASP.NET Core Web API (.NET 9)** and uses **SQLite** to store the last five unique search queries.

The backend provides REST endpoints for:

- 🔍 Searching movies by title
- 🎬 Retrieving detailed movie information
- 🕒 Storing and returning the last five search queries

---

## 🚀 Technologies Used

- **.NET 9 Web API**
- **Entity Framework Core 9**
- **SQLite**
- **HttpClientFactory**
- **Dependency Injection**
- **OpenAPI (Swagger)**
- **Clean Architecture (Services / Controllers / Data)**

---

## 📂 Project Structure

- **Controllers**: Contains API controllers for handling HTTP requests.
- **Services**: Contains business logic for interacting with the OMDb API and managing search history.
- **Data**: Contains the DbContext and entity models for SQLite.
- **Models**: Contains data transfer objects (DTOs) for API responses.


---

## ⚙️ Configuration

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=searchHistory.db"
  },
  "Omdb": {
    "ApiUrl": "https://www.omdbapi.com/",
    "ApiKey": "YOUR_API_KEY"
  }
}
```

## 🔧 Setup&Run Instructions

1. **Restore dependencies**
```bash
    dotnet restore
```
2. **Apply EF Core migrations (optional)**
 ```bash  
    dotnet ef migrations add InitialCreate
    dotnet ef database update
```
3. **Run the API**
  ```bash 
    dotnet run
```
**The API will be available at:**

    https://localhost:7074

    http://localhost:5099

## 📡 Available Endpoints

### 🔍 Search movies
```
GET /api/movies/search?title=Batman
```
### 🎬 Get movie details
```
GET /api/movies/details?id=tt0372784
```
### 🕒 Get last 5 search queries
```
GET /api/movies/history
```
## 🧠 Architecture Overview

The project is divided into three main layers:

1. **Data Layer**

   AppDbContext (EF Core)

   SQLite database

   SearchHistory table


2. **Services Layer**

   OmdbService — communicates with OMDb API

   SearchHistoryService — manages search history


3. **Controllers Layer**

   MoviesController — exposes REST endpoints for the client (Blazor WebAssembly)

