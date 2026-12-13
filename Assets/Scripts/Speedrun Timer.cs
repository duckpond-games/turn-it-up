using System;
using TMPro;
using UnityEngine;

public class SpeedrunTimer : MonoBehaviour
{
    [SerializeField] TMP_Text txt;
    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        var time = TimeSpan.FromSeconds(timer);
        txt.text = string.Format("{0:D2}:{1:D2}.{2}", (int)time.TotalMinutes, time.Seconds, Mathf.FloorToInt(time.Milliseconds * 0.01f));
    }

    public string GetText() 
    {
        var time = TimeSpan.FromSeconds(timer);
        return string.Format("{0:D2}:{1:D2}.{2}", (int)time.TotalMinutes, time.Seconds, Mathf.FloorToInt(time.Milliseconds * 0.01f));
    }
}
