var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Returns a greeting for everyone
app.MapGet("/api/hello", () => new
{
    message = "Hello!",
    status = "OK"
});

// Returns a personalized greeting
app.MapGet("/api/hello/{name}", (string name) => new
{
    message = $"Hello, {name}!",
    status = "OK"
});

// Returns live weather for Kalamazoo, MI from Open-Meteo
app.MapGet("/api/weather", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient();
    var url = "https://api.open-meteo.com/v1/forecast" +
              "?latitude=42.2917&longitude=-85.5872" +
              "&current=temperature_2m,relative_humidity_2m,apparent_temperature," +
              "is_day,precipitation,weather_code,wind_speed_10m" +
              "&timezone=auto";

    var json = await client.GetStringAsync(url);
    return Results.Content(json, "application/json");
});

app.Run();
