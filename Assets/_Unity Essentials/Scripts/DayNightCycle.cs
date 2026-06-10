using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Min(0.1f)]
    [Tooltip("The number of real-time seconds required for one complete day.")]
    public float dayLengthInSeconds = 120f;

    private void Update()
    {
        float degreesPerSecond = 360f / dayLengthInSeconds;
        transform.Rotate(Vector3.right, degreesPerSecond * Time.deltaTime, Space.Self);
    }

    private void OnValidate()
    {
        dayLengthInSeconds = Mathf.Max(0.1f, dayLengthInSeconds);
    }
}
