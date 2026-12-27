using UnityEngine;

public abstract class RotationSystem
{
    [Header("Sensibilidad")]
    [SerializeField] protected float sensitivity = 3f;
    [SerializeField] protected float smoothSpeed = 5f;
    protected GameObject gameObject;
    protected float change;

    public abstract void Start();
    public abstract void Update();
    public abstract void ResetValues();
    public void SetSensitivity(float value)
    {
        sensitivity = value;
        Debug.Log("Sensitivity set to: " + sensitivity);
    }
}
