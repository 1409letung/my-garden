using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlantGrowth : MonoBehaviour
{
    [Header("Visuals")]
    public SpriteRenderer plantRenderer; 
    public List<Sprite> growthSprites;   // Element 0-4: Lớn dần, Element 5: Héo chết

    [Header("Settings")]
    public PlantState state = PlantState.Seed;
    public float growthValue = 0f;
    public float health = 100f;
    public WeatherManager weatherManager;

    [Header("Effects")]
    public float shakeIntensity = 0.05f; // Độ rung khi quá nóng
    private Vector3 originalPosition;

    private void Start()
    {
        if (plantRenderer == null) plantRenderer = GetComponent<SpriteRenderer>();
        originalPosition = transform.position;

        // Bắt đầu vòng lặp cập nhật mỗi giây
        InvokeRepeating("UpdatePlantEverySecond", 1f, 1f);
    }

    private void Update()
    {
        // Hiệu ứng rung rinh nếu nhiệt độ quá cao (>35 độ) và cây còn sống
        if (state != PlantState.Withered && weatherManager != null && weatherManager.currentTemp > 35f)
        {
            float x = Random.Range(-1f, 1f) * shakeIntensity;
            float y = Random.Range(-1f, 1f) * shakeIntensity;
            transform.position = originalPosition + new Vector3(x, y, 0);
        }
        else
        {
            transform.position = originalPosition;
        }
    }

    void UpdatePlantEverySecond()
    {
        if (state == PlantState.Withered) return;

        // 1. Logic Tăng trưởng
        float modifier = (weatherManager != null) ? weatherManager.growthModifier : 1f;
        growthValue += 10f * modifier; 

        // 2. Logic Sức khỏe (Health)
        if (weatherManager != null)
        {
            // Quá nóng (>35 độ): Trừ máu
            if (weatherManager.currentTemp > 35f) 
            {
                health -= 5f; // Tăng mức trừ máu để dễ test
                Debug.Log("<color=red>Cây đang quá nóng!</color>");
            }

            // Mưa quá lớn: Cũng có thể trừ máu nếu bạn muốn
            if (weatherManager.currentWeather == WeatherType.Rainy) 
            {
                health -= 1f;
            }
        }

        // 3. Kiểm tra cái chết
        if (health <= 0)
        {
            health = 0;
            state = PlantState.Withered;
            UpdateVisual();
            Debug.Log("<color=black>Cây đã héo chết!</color>");
            return;
        }

        UpdateState();
        UpdateVisual();
    }

    private void UpdateState()
    {
        if (growthValue >= 100) state = PlantState.Bloom;
        else if (growthValue >= 40) state = PlantState.Sprout;
    }

    private void UpdateVisual()
    {
        if (growthSprites == null || growthSprites.Count < 6) 
        {
            Debug.LogWarning("Vui lòng kéo đủ ít nhất 6 Sprites vào List!");
            return;
        }

        // TRƯỜNG HỢP CÂY CHẾT: Dùng hình cuối cùng (Element 5)
        if (state == PlantState.Withered)
        {
            plantRenderer.sprite = growthSprites[5]; // Ép buộc dùng Element 5
            plantRenderer.color = new Color(0.6f, 0.5f, 0.5f); // Đổi màu xỉn đi
            return;
        }

        // TRƯỜNG HỢP CÂY SỐNG: Chia giai đoạn từ Element 0 đến Element 4
        // (Lấy growthValue chia cho 100 rồi nhân với 4 để ra index từ 0-4)
        int index = Mathf.FloorToInt((growthValue / 100f) * 4);
        index = Mathf.Clamp(index, 0, 4); 

        plantRenderer.sprite = growthSprites[index];
        plantRenderer.color = Color.white; // Màu bình thường
    }

    // Hàm hỗ trợ để hồi sinh cây từ Code khác (ví dụ từ Inventory)
    public void RevivePlant()
    {
        health = 100f;
        growthValue = 0f;
        state = PlantState.Seed;
        UpdateVisual();
    }
}