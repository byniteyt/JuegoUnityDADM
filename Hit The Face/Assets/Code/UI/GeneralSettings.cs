using UnityEngine;

public class GeneralSettings : MonoBehaviour
{
    public void SetXSensitivity(float value)
    {
        PlayerPrefs.SetFloat("XSensitivity", value);
    }
    public void SetYSensitivity(float value)
    {
        PlayerPrefs.SetFloat("YSensitivity", value);
    }
    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
        Player.Instance.gameObject.GetComponent<CameraDirection>().SetSensitivity(value);
    }
}
