using System;
using UnityEngine;

public class Clock : MonoBehaviour
{
    //TEST COMMENT
    #region Instance Variables
    float hoursDegree = 30;
    float minutesDegree = 6;
    float secondsDegree = 6;
    int lastSecond = -1;
    #endregion

    #region Clock Arm Pivots
    [SerializeField]
    Transform hoursPivot,
        minutesPivot,
        secondsPivot;
    [SerializeField] AudioSource tickSound;
    #endregion

    void Update()
    {
        DateTime now = DateTime.Now;

        float hourAngle = (now.Hour % 12) * hoursDegree + (now.Minute / 60f) * hoursDegree;
        hoursPivot.localRotation = Quaternion.Euler(hourAngle, 0, 0);

        if (now.Second != lastSecond)
        {
            lastSecond = now.Second;

            float minuteAngle = now.Minute * minutesDegree;
            float secondAngle = now.Second * secondsDegree;

            minutesPivot.localRotation = Quaternion.Euler(minuteAngle, 0, 0);
            secondsPivot.localRotation = Quaternion.Euler(secondAngle, 0, 0);

            if (tickSound != null)
                tickSound.Play();
        }
    }

    void Start()
    {
        
    }
}
