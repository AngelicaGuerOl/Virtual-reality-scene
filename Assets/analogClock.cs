using UnityEngine;
using System; // Para DateTime

public class AnalogClock : MonoBehaviour
{
    public Transform hourHand;   // Asigna Clock_Analog_A_Hour
    public Transform minuteHand; // Asigna Clock_Analog_A_Minute
    public Transform secondHand; // Asigna Clock_Analog_A_Second

    void Update()
    {
        DateTime now = DateTime.Now;

        // Ángulos de cada manecilla
        float hourAngle = (now.Hour % 12 + now.Minute / 60f) * 30f; // 360° / 12 = 30°
        float minuteAngle = (now.Minute + now.Second / 60f) * 6f;   // 360° / 60 = 6°
        float secondAngle = now.Second * 6f;                        // 360° / 60 = 6°

        // Aplicar rotaciones (normalmente sobre eje Z)
        hourHand.localRotation = Quaternion.Euler(0, 0, -hourAngle);
        minuteHand.localRotation = Quaternion.Euler(0, 0, -minuteAngle);
        secondHand.localRotation = Quaternion.Euler(0, 0, -secondAngle);
    }
}
