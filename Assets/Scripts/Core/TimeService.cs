using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;

public class TimeService : MonoBehaviour
{
    public static TimeService Instance;

    public DateTime serverTime;

    private void Awake()
    {
        Instance = this;
    }

    public IEnumerator SyncServerTime()
    {
        using (UnityWebRequest req =
            UnityWebRequest.Get("http://localhost:3000/api/time"))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                ServerTimeResponse res =
                    JsonUtility.FromJson<ServerTimeResponse>(req.downloadHandler.text);

                serverTime = DateTime.Parse(res.serverTime);
            }
        }
    }

    public double GetHoursSince(DateTime lastTime)
    {
        return (serverTime - lastTime).TotalHours;
    }

    [Serializable]
    public class ServerTimeResponse
    {
        public string serverTime;
    }
}
