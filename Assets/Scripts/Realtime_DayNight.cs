using System;
using UnityEngine;

public class Realtime_DayNight : MonoBehaviour
{
    void Update()
    {
        DateTime now = DateTime.Now;

        float secondsToday = now.Hour * 3600f + now.Minute * 60f + now.Second;
        float dayFraction = secondsToday / 86400f;

        float sunAngle = dayFraction * 360f;

        transform.rotation = Quaternion.Euler(sunAngle - 90f, 170f, 0);
    }
}
