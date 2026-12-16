using UnityEngine;

public class SensorDebugger : MonoBehaviour
{
    void Start()
    {
        Input.compass.enabled = true;

        Debug.Log("Acelerómetro: " + Input.acceleration);
        Debug.Log("Brújula disponible: " + Input.compass.enabled);
        Debug.Log("Giroscopio: " + SystemInfo.supportsGyroscope);
    }

    void Update()
    {
        Debug.Log("Acceleration: " + Input.acceleration);
        Debug.Log("Heading: " + Input.compass.trueHeading);
    }
}