using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Weather.Models;

namespace Weather.Services
{
    public class WeatherService
    {
        private const string ApiKey = "9956dd403b884bf48b160807252610";
        private readonly HttpClient _client = new HttpClient();

        public async Task<(CurrentWeather, DailyWeather[])> GetWeatherAsync(string city, int days = 7)
        {
            string url = $"http://api.weatherapi.com/v1/forecast.json?key={ApiKey}&q={city}&days={days}&aqi=yes&alerts=no";
            string response = await _client.GetStringAsync(url);

            dynamic data = JsonConvert.DeserializeObject(response);

            // --- Current Weather ---
            var current = new CurrentWeather
            {
                CityName = data.location.name,
                DateText = DateTime.Now.ToString("dddd, MMM dd"),
                Temperature = data.current.temp_c,
                Summary = data.current.condition.text,
                Icon = "https:" + data.current.condition.icon,
                WindSpeed = data.current.wind_kph,
                WindDirection = data.current.wind_dir,
                Humidity = data.current.humidity,
                Visibility = data.current.vis_km,
                UVIndex = data.current.uv,
                Rain = data.current.precip_mm + " mm",
                AirQuality = data.current.air_quality["us-epa-index"],
                AirQualityStatus = GetAirQualityStatus((int)data.current.air_quality["us-epa-index"])
            };

            if (data.forecast.forecastday[0] != null)
            {
                current.SunriseTime = data.forecast.forecastday[0].astro.sunrise;
                current.SunsetTime = data.forecast.forecastday[0].astro.sunset;
            }

            // --- Daily Forecast ---
            var dailyArray = new DailyWeather[days];
            for (int i = 0; i < days; i++)
            {
                var day = data.forecast.forecastday[i];
                DateTime dt = DateTime.Parse((string)day.date);
                dailyArray[i] = new DailyWeather
                {
                    Day = dt.ToString("ddd"),
                    MaxTemperature = day.day.maxtemp_c,
                    MinTemperature = day.day.mintemp_c,
                    Icon = "https:" + (string)day.day.condition.icon
                };
            }

            return (current, dailyArray);
        }

        private string GetAirQualityStatus(int index)
        {
            return index switch
            {
                1 => "Good",
                2 => "Moderate",
                3 => "Unhealthy for Sensitive Groups",
                4 => "Unhealthy",
                5 => "Very Unhealthy",
                6 => "Hazardous",
                _ => "Unknown"
            };
        }
    }
}
