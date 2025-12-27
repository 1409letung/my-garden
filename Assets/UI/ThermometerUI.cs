using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ThermometerUI : MonoBehaviour
{
    public Slider tempSlider;
    public TextMeshProUGUI tempText;
    public Image fillImage;

    [Header("Gradient Colors")]
    public Color coldColor = Color.cyan;  // Màu tại mốc Min
    public Color hotColor = Color.red;    // Màu tại mốc Max

    [Header("Temp Range for Color")]
    public float minTempForColor = -10f;
    public float maxTempForColor = 40f;

    private float targetTemperature;
    private float currentVelocity;
    public float smoothTime = 0.5f;

    private void Start()
    {
        if (tempSlider == null) tempSlider = GetComponent<Slider>();
        if (fillImage == null && tempSlider != null) 
            fillImage = tempSlider.fillRect.GetComponent<Image>();
    }

    private void Update()
    {
        // 1. Chạy giá trị mượt mà
        float newTemp = Mathf.SmoothDamp(tempSlider.value, targetTemperature, ref currentVelocity, smoothTime);
        tempSlider.value = newTemp;

        // 2. Chuyển màu mượt mà (Lerp)
        if (fillImage != null)
        {
            // Tính toán tỉ lệ 't' từ 0 đến 1 dựa trên dải nhiệt độ
            float t = Mathf.InverseLerp(minTempForColor, maxTempForColor, newTemp);
            
            // Pha màu dựa trên tỉ lệ t
            fillImage.color = Color.Lerp(coldColor, hotColor, t);
        }

        // 3. Cập nhật chữ
        if (tempText != null)
        {
            tempText.text = $"{Mathf.RoundToInt(newTemp)}°C";
        }
    }

    public void UpdateThermometer(float temperature)
    {
        targetTemperature = temperature;
    }
}