using System;

namespace Weather.Models
{
    public class DayWeatherModels
    {
        public string Day { get; set; } 
        public string Icon { get; set; }
        public double MaxTemp { get; set; }
        public double MinTemp { get; set; } 
        public string ImagePath
        {
            get
            {
                return Icon switch
                {
                    "clear" => "/Images/sun.png",
                    "mostly_clear" => "/Images/sunrise.png",
                    "partly_cloudy" => "/Images/sun_cloud.png",
                    "cloudy" => "/Images/cloud.png",
                    "overcast" => "/Images/cloud.png",
                    "rain" => "/Images/rain.png",
                    "light_rain" => "/Images/rain_cloud.png",
                    "heavy_rain" => "/Images/storm.png",
                    "storm" => "/Images/storm.png",
                    "snow" => "/Images/snow.png",
                    "fog" => "/Images/water.png",
                    _ => "/Images/cloud.png"  
                };
            }
        }
    }
}
