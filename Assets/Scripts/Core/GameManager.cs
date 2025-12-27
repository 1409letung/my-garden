using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string currentRegion = "tropical";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 1. Đồng bộ thời gian từ Server
        StartCoroutine(TimeService.Instance.SyncServerTime());
        
        // 2. Gọi API lấy thời tiết cho vùng hiện tại
        StartCoroutine(GetComponent<ApiClient>().FetchWeather(currentRegion));
    }
}
