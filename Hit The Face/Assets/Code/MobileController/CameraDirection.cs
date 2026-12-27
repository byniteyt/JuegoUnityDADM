using UnityEngine;
public class CameraDirection : MonoBehaviour
{
    RotationSystem rotMode;

    private void Start()
    {
        //Esto lo he puesto así para que funcione con la ventana de pausa
        //Habría que cambiarlo creo
        //rotMode = new AdaptiveSystem(gameObject, 3f, 5f);
        //rotMode.Start();
        
        if (SystemInfo.supportsGyroscope)
        {
            Debug.Log("Giroscopio disponible");
            rotMode = new GyroSystem(gameObject);
        }
        else
        {
            Debug.Log("Giroscopio no disponible, usando sistema adaptativo");
            rotMode = new AdaptiveSystem(gameObject, 3f, 5f);
        }
        rotMode.Start();
        /**/
    }

    private void Update()
    {
        if (Time.timeScale > 0f)
        {
            rotMode.Update();
        }
    }

    public void ResetRotation()
    {
        rotMode.ResetValues();
    }

    public void SetSensitivity(float value)
    {
        rotMode.SetSensitivity(value);
    }
}