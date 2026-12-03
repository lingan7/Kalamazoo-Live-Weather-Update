# Kalamazoo Live Weather Update

A simple ASP.NET Core Web API that displays live weather for Kalamazoo, MI using data from the free [Open-Meteo](https://open-meteo.com/) API (no API key required).

## Tech Stack

- **.NET 8** with ASP.NET Core
- **Minimal APIs** — all endpoints are defined in `Program.cs`
- **Open-Meteo API** — live weather data
- **Plain HTML/CSS/JavaScript** — frontend served from `wwwroot/`

## Project Structure

```
HelloApi/
├── Program.cs                  # ASP.NET Core app: endpoints + static files
├── HelloApi.csproj             # Project file
├── appsettings.json            # App configuration
├── Properties/
│   └── launchSettings.json     # Run/debug profiles
└── wwwroot/
    └── index.html              # Weather page (UI)
```

## Endpoints

| Endpoint | Description |
|---|---|
| `GET /` | Serves the weather page (`wwwroot/index.html`) |
| `GET /api/weather` | Returns live weather JSON for Kalamazoo, MI |
| `GET /api/hello` | Simple greeting (example endpoint) |
| `GET /api/hello/{name}` | Personalized greeting |

## How It Works

1. The browser loads `index.html`, which fetches `/api/weather`.
2. `Program.cs` receives the request and calls Open-Meteo server-side using `HttpClient` (registered via `IHttpClientFactory`).
3. The JSON response is passed through to the browser, which renders temperature, condition, humidity, wind, and precipitation.

Server-side proxying avoids CORS issues and keeps the Open-Meteo call out of the browser.

## Running Locally

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
cd HelloApi
dotnet run
```

Then open http://localhost:5000 (or the URL shown in the console).

## Sample Response

`GET /api/weather` returns (excerpt):

```json
{
  "timezone": "America/Detroit",
  "current": {
    "temperature_2m": 4.5,
    "relative_humidity_2m": 83,
    "apparent_temperature": 2.0,
    "weather_code": 1,
    "wind_speed_10m": 10.5,
    "precipitation": 0.0
  }
}
```

`weather_code` follows the [WMO weather interpretation codes](https://open-meteo.com/en/docs), mapped to readable text in `index.html`.

## Possible Extensions

- Add a 7-day forecast (`&daily=temperature_2m_max,temperature_2m_min` in the Open-Meteo URL)
- Switch between °C and °F
- Add a city selector (Open-Meteo supports geocoding)
- Deploy to Azure App Service or any .NET host
