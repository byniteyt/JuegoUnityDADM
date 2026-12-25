using UnityEngine;
using UnityEngine.UIElements;

public class AdaptiveSystem : RotationSystem
{
    private float yaw = 0.5f;
    private float pitch = 0.5f;

    float baseYaw = 0f;
    float basePitch = 0f;

    float actualYaw = 0f;
    float actualPitch = 0f;

    float change;

    public AdaptiveSystem(GameObject gameObject, float sensitivity, float smoothSpeed)
    {
        this.gameObject = gameObject;
        this.sensitivity = sensitivity;
        this.smoothSpeed = smoothSpeed;
    }

    public override void ResetValues()
    {
        //baseYaw = targetYaw;
        basePitch = actualPitch;
    }

    public override void Start()
    {
        Input.compass.enabled = true;
        //Input.location.Start();

        Input.gyro.enabled = false;
        change = Input.compass.trueHeading;
    }

    public override void Update()
    {
        Vector3 acceleration = Input.acceleration;

        // Inclinación vertical
        actualPitch = -acceleration.y * 45f;
        float targetPitch = actualPitch - basePitch;

        // Orientación horizontal mediante brújula
        actualYaw = Input.compass.trueHeading - change;
        float targetYaw = actualYaw - baseYaw;

        pitch = Mathf.Lerp(
            pitch,
            targetPitch,
            Time.deltaTime * smoothSpeed
        );

        yaw = Mathf.LerpAngle(
            yaw,
            targetYaw,
            Time.deltaTime * smoothSpeed
        );

        gameObject.transform.localRotation = Quaternion.Euler(
            -pitch,
            yaw,
            0f
        );
    }
}
