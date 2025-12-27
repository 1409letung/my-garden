using UnityEngine;
using System.Collections.Generic;

public class WeatherManager : MonoBehaviour
{
    public WeatherType currentWeather;
    public float growthModifier = 1f;
    public float currentTemp = 25f;

    [Header("Visuals")]
    public SpriteRenderer backgroundRenderer; 
    public List<Sprite> backgroundSprites;    
    public GameObject sunObject;              
    public GameObject cloudObject;            // Thêm Object đám mây
    public GameObject rainParticles;          
    public GameObject snowParticles;          

    public ThermometerUI thermometerUI;       // Thêm tham chiếu UI nhiệt kế

    public void SetWeather(WeatherType weather)
    {
        currentWeather = weather;
        ResetVisuals(); 

        switch (weather)
        {
            case WeatherType.Sunny:
                growthModifier = 1.2f;
                currentTemp = 38f;
                SetBackgroundSprite(0); 
                if (sunObject != null) sunObject.SetActive(true);
                break;

            case WeatherType.Cloudy: // THÊM TRƯỜNG HỢP CLOUDY TẠI ĐÂY
                growthModifier = 1.0f;
                currentTemp = 25f;
                SetBackgroundSprite(1); // Giả sử index 1 là hình mây
                if (cloudObject != null) cloudObject.SetActive(true);
                break;

            case WeatherType.Rainy:
                growthModifier = 0.5f;
                currentTemp = 20f;
                SetBackgroundSprite(2); 
                if (rainParticles != null) rainParticles.SetActive(true);
                if (cloudObject != null) cloudObject.SetActive(true); // Mưa thì thường có mây
                if (backgroundRenderer != null) 
                    backgroundRenderer.color = new Color(0.6f, 0.6f, 0.7f); // Làm tối nền một chút
                break;

            case WeatherType.Stormy:
                growthModifier = 0.2f;
                currentTemp = 15f;
                SetBackgroundSprite(3); 
                if (rainParticles != null) rainParticles.SetActive(true);
                if (cloudObject != null) cloudObject.SetActive(true);
                break;

            case WeatherType.Snow:
                growthModifier = 0.1f;
                currentTemp = -5f;
                SetBackgroundSprite(4); 
                if (snowParticles != null) snowParticles.SetActive(true);
                break;

            default:
                growthModifier = 1.0f;
                currentTemp = 25f;
                SetBackgroundSprite(0);
                break;
        }

        // Cập nhật nhiệt kế mỗi khi thời tiết đổi
        if (thermometerUI != null) 
            thermometerUI.UpdateThermometer(currentTemp);

        Debug.Log($"<color=blue>Weather:</color> {weather} | Temp: {currentTemp}°C");
    }

    private void ResetVisuals()
    {
        if (sunObject != null) sunObject.SetActive(false);
        if (cloudObject != null) cloudObject.SetActive(false);
        if (rainParticles != null) rainParticles.SetActive(false);
        if (snowParticles != null) snowParticles.SetActive(false);
    }

    private void SetBackgroundSprite(int index)
    {
        if (backgroundRenderer != null && backgroundSprites != null && index < backgroundSprites.Count)
        {
            backgroundRenderer.sprite = backgroundSprites[index];
        }
    }
}