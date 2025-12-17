namespace WeatherApp.Models
{
    public class WeatherModel
    {
        public string City { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }

        public List<ForecastDay> Forecast { get; set; }
    }

    public class ForecastDay
    {
        public DateTime Date { get; set; }
        public double Temperature { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
    }
}
