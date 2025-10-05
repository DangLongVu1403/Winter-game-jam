using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNight2DLight : MonoBehaviour
{
    public float dayMultiplier = 100f;

    [SerializeField] private Light2D globalLight;   // Global Light 2D
    [SerializeField] private Gradient gradient;     // đổi màu ngày/đêm
    [SerializeField] private Light2D[] spotLights;  // các Spot Light của nhân vật

    [Range(0, 1)]
    public float darknessThreshold = 0.3f; // Ngưỡng để bật spot light (0 = sáng nhất, 1 = tối nhất)

    private void Update()
    {
        DateTime realtime = DateTime.Now;
        float realSecondsInDay = (realtime.Hour * 3600) + (realtime.Minute * 60) + realtime.Second;
        realSecondsInDay = (realSecondsInDay * dayMultiplier) % 86400f;

        ChangeColorByTime(realSecondsInDay);
    }

    public void ChangeColorByTime(float seconds)
    {
        float t = seconds / 86400f;

        // Đổi màu global light
        globalLight.color = gradient.Evaluate(t);

        // Tính độ sáng (có thể dùng intensity thay vì brightness của màu)
        float brightness = globalLight.color.maxColorComponent;

        // Nếu tối (dưới threshold) thì bật Spot Light, nếu sáng thì tắt
        bool isDark = brightness < darknessThreshold;

        foreach (var spot in spotLights)
        {
            spot.enabled = isDark;
        }
    }
}
