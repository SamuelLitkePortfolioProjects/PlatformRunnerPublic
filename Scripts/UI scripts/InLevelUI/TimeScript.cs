
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.IO;

public class TimeScript : MonoBehaviour
{
    float timer = 0f;
    float fastestTime = 60000f; // stored in raw seconds

    public string level;

    public List<TextMeshProUGUI> timeDisplays = new List<TextMeshProUGUI>();
    public List<TextMeshProUGUI> fastestTimeDisplays = new List<TextMeshProUGUI>();

    public bool timerActive = false;

    void Start()
    {
        LoadFastestTime(level);
        DisplayFastestTime();
    }

    void Update()
    {
        if (timerActive)
        {
            timer += Time.deltaTime;
            DisplayCurrentTime();
        }
    }

    public void StartTimer()
    {
        timer = 0f;
        timerActive = true;
    }

    public void StopTimer()
    {
        timerActive = false;

        if (timer < fastestTime)
        {
            fastestTime = timer;
            SaveFastestTime(level);
        }

        DisplayFastestTime();
    }

    // ---------------- DISPLAY METHODS ----------------

    void DisplayCurrentTime()
    {
        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        int milliseconds = Mathf.FloorToInt((timer * 100f) % 100f);

        string formatted = $"{minutes:00}:{seconds:00}:{milliseconds:00}";

        foreach (TextMeshProUGUI score in timeDisplays)
            score.text = formatted;
    }

    void DisplayFastestTime()
    {
        int minutes = Mathf.FloorToInt(fastestTime / 60f);
        int seconds = Mathf.FloorToInt(fastestTime % 60f);
        int milliseconds = Mathf.FloorToInt((fastestTime * 100f) % 100f);

        string formatted = $"{minutes:00}:{seconds:00}:{milliseconds:00}";

        foreach (TextMeshProUGUI time in fastestTimeDisplays)
            time.text = formatted;
    }

    // ---------------- SAVE / LOAD ----------------

    public void SaveFastestTime(string level)
    {
        FastestTimeData data = new FastestTimeData();
        data.fastestTime = fastestTime;

        string json = JsonUtility.ToJson(data);
        string path = Application.persistentDataPath + "/save" + level + ".json";
        File.WriteAllText(path, json);
    }

    public void LoadFastestTime(string level)
    {
        string path = Application.persistentDataPath + "/save" + level + ".json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            FastestTimeData data = JsonUtility.FromJson<FastestTimeData>(json);
            fastestTime = data.fastestTime;
        }
        else
        {
            fastestTime = 60000f;
        }
    }

    [System.Serializable]
    public class FastestTimeData
    {
        public float fastestTime;
    }
}

//This script was completly fixed up by AI while I did write the origanal by myself my logic was off