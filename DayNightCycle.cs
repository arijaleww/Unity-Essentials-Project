using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Number of real-time seconds for a full in-game day (360° rotation)")]
    public float secondsPerDay = 120f;

    private void Update()
    {
        // Calculate rotation speed (degrees per second)
        float rotationSpeed = 360f / secondsPerDay;

        // Rotate around the X-axis to simulate the sun moving across the sky
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
