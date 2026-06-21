namespace EmployeeAPI.DTO
{
    public class WeatherResponse
    {
        public MainInfo Main { get; set; }
    }

    public class MainInfo
    {
        public decimal Temp { get; set; }

        public int Humidity { get; set; }
    }

}
