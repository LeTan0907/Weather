namespace Weather.Models
{
    public class CurrentWeather
    {
        public string CityName { get; set; }
        public string DateText { get; set; }
        public double Temperature { get; set; }
        public string Summary { get; set; }
        public string Icon { get; set; }

        public double WindSpeed { get; set; }
        public string WindDirection { get; set; }
        public double Humidity { get; set; }
        public double Visibility { get; set; }
        public double UVIndex { get; set; }

        public double AirQuality { get; set; }
        public string AirQualityStatus { get; set; }

        public string SunriseTime { get; set; }
        public string SunsetTime { get; set; }

        public string Rain { get; set; }
    }
}

namespace Weather.Models
{
    public class DailyWeather
    {
        public string Day { get; set; }
        public double MaxTemperature { get; set; }
        public double MinTemperature { get; set; }
        public string Icon { get; set; }
    }
}