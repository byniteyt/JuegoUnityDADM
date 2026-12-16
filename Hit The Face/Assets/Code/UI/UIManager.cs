using UnityEngine;

public class UIManager : MonoBehaviour
{
    public void RestartRotation()
    {
        Player.Instance.GetComponent<CameraDirection>().ResetRotation();
    }
}
