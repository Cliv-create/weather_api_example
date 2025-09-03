using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.DataProtection.KeyManagement;

namespace weather_api
{
    public class WeatherResponse
    {
        public Location Location { get; set; }
        public Current Current { get; set; }
    }

    public class Location
    {
        public string Name { get; set; }
        public string Region { get; set; }
        public string Country { get; set; }
        public decimal Lat { get; set; }
        public decimal Lon { get; set; }

        [JsonPropertyName("tz_id")]
        public string TimeZone { get; set; }

        public string Localtime { get; set; }
    }

    public class Current
    {
        [JsonPropertyName("last_updated")]
        public string LastUpdated { get; set; }

        [JsonPropertyName("temp_c")]
        public decimal TempC { get; set; }

        [JsonPropertyName("feelslike_c")]
        public decimal FeelsLikeC { get; set; }

        public int Humidity { get; set; }
        public int Cloud { get; set; }

        [JsonPropertyName("wind_kph")]
        public decimal WindKph { get; set; }

        [JsonPropertyName("wind_dir")]
        public string WindDir { get; set; }

        [JsonPropertyName("pressure_mb")]
        public decimal PressureMb { get; set; }

        [JsonPropertyName("vis_km")]
        public decimal VisibilityKm { get; set; }

        public decimal Uv { get; set; }

        [JsonPropertyName("gust_kph")]
        public decimal GustKph { get; set; }

        public Condition Condition { get; set; }
    }

    public class Condition
    {
        public string Text { get; set; }
        public string Icon { get; set; }
    }


    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            const string weather_api_key = "KEY_HERE";

            string[] popular_cities = { "London", "Paris", "Tokyo", "New York", "Kyiv" };

            app.MapGet("/", async context =>
            {
                context.Response.ContentType = "text/html; charset=utf-8";

                await context.Response.WriteAsync($@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8'>
                        <title>Weather API</title>
                        <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet'>
                    </head>
                    <body class='container py-4'>
                        <h1 class='mb-4'>Погода</h1>

                        <form class='mb-4' method='get' action='/weather'>
                            <div class='input-group'>
                                <input type='text' class='form-control' name='city' placeholder='Введите город...'>
                                <button class='btn btn-primary' type='submit'>Поиск</button>
                            </div>
                        </form>

                        <h3>Популярные города</h3>
                        <ul>"
                );

                foreach (var city in popular_cities)
                {
                    await context.Response.WriteAsync($"<li><a href='/weather?city={city}'>{city}</a></li>");
                }

                await context.Response.WriteAsync($@"
                    </ul>
                    </body>
                    </html>"
                );
            });

            app.MapGet("/weather", async context =>
            {
                var city = context.Request.Query["city"].ToString();
                context.Response.ContentType = "text/html; charset=utf-8";

                if (string.IsNullOrWhiteSpace(city))
                {
                    await context.Response.WriteAsync("<p>Город не был введён.</p><a href='/'>Назад</a>");
                    return;
                }

                using var http = new HttpClient();
                try
                {
                    string apiKey = weather_api_key;
                    var url = $"https://api.weatherapi.com/v1/current.json?key={apiKey}&q={city}&aqi=no";

                    var data = await http.GetFromJsonAsync<WeatherResponse>(url);

                    if (data == null)
                    {
                        await context.Response.WriteAsync($"<p>Город '{city}' не найден.</p><a href='/'>Назад</a>");
                        return;
                    }

                    await context.Response.WriteAsync($@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='utf-8'>
                            <title>Погода - {city}</title>
                            <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet'>
                        </head>
                        <body class='container py-4'>
                            <h1>Погода в {data.Location.Name}, {data.Location.Country}</h1>
                            <p><strong>Регион:</strong> {data.Location.Region}</p>
                            <p><strong>Местное время:</strong> {data.Location.Localtime}</p>

                            <h3>Текущие условия</h3>
                            <p><img src='{data.Current.Condition.Icon}' alt='icon'> {data.Current.Condition.Text}</p>
                            <p><strong>Температура:</strong> {data.Current.TempC} °C (Ощущается как {data.Current.FeelsLikeC} °C)</p>
                            <p><strong>Влажность:</strong> {data.Current.Humidity}%</p>
                            <p><strong>Облачное покрытие:</strong> {data.Current.Cloud}%</p>
                            <p><strong>Ветер:</strong> {data.Current.WindKph} kph ({data.Current.WindDir})</p>
                            <p><strong>Давление:</strong> {data.Current.PressureMb} mb</p>
                            <p><strong>Видимость:</strong> {data.Current.VisibilityKm} km</p>
                            <p><strong>UV индекс:</strong> {data.Current.Uv}</p>
                            <p><strong>Порывы ветра:</strong> {data.Current.GustKph} kph</p>
                            <p><small>Последнее обновление: {data.Current.LastUpdated}</small></p>

                            <a href='/' class='btn btn-secondary mt-3'>Назад</a>
                        </body>
                        </html>"
                    );
                }
                catch
                {
                    await context.Response.WriteAsync($"<p>Ошибка при получении погоды для '{city}'.</p><a href='/'>Назад</a>");
                }
            });

            app.Run();
        }
    }
}
