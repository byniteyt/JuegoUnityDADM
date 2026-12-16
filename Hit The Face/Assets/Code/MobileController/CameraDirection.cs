using UnityEngine;
public class CameraDirection : MonoBehaviour
{
    RotationSystem rotMode;

    private void Start()
    {
        if (SystemInfo.supportsGyroscope)
        {
            Debug.Log("Giroscopio disponible");
            rotMode = new GyroSystem();
        }
        else
        {
            Debug.Log("Giroscopio no disponible, usando sistema adaptativo");
            rotMode = new AdaptiveSystem(gameObject, 3f, 5f);
        }
        rotMode.Start();
    }

    private void Update()
    {
        rotMode.Update();
    }

    public void ResetRotation()
    {
        rotMode.ResetValues();
    }
}