using System.Threading.Tasks;
using Farming.Domain.ValueObjects;

namespace Farming.Infrastructure.Services;

public class WeatherApiClient
{
    public async Task<WeatherCondition> GetWeatherAsync(string location)
    {
        // Stub: Simulate API call
        return new WeatherCondition("Sunny", 25.0, 60.0);
    }
}