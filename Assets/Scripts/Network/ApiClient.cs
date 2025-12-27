using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic; // Thêm thư viện này để dùng List

public class ApiClient : MonoBehaviour
{
    //private string baseUrl = "http://localhost:3000/api";
    public WeatherManager weatherManager;

    [Header("Seed Data")]
    public bool useLocalSeed = true; // Bật cái này để dùng data random thay vì gọi API
    public List<string> weatherSeeds = new List<string> { "Sunny", "Rainy", "Cloudy", "Stormy" };

    public IEnumerator FetchWeather(string region)
    {
        while (true) // Vòng lặp vô tận để tự động đổi thời tiết
        {
            if (useLocalSeed)
            {
                string randomWeatherStr = weatherSeeds[UnityEngine.Random.Range(0, weatherSeeds.Count)];
                WeatherType weather = (WeatherType)System.Enum.Parse(typeof(WeatherType), randomWeatherStr, true);
                weatherManager.SetWeather(weather);
            }
            
            // Đợi ngẫu nhiên từ 5 đến 10 giây trước khi đổi thời tiết tiếp theo
            float waitTime = UnityEngine.Random.Range(5f, 10f);
            yield return new WaitForSeconds(waitTime);
        }
    }

    [System.Serializable]
    public class WeatherResponse
    {
        public string region;
        public string weather;
        public string time;
    }
}