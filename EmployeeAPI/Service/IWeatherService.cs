using EmployeeAPI.DTO;

namespace EmployeeAPI.Service
{
    public interface IWeatherService
    {
        Task<WeatherResponse> GetWeather(string city);

    }
}
