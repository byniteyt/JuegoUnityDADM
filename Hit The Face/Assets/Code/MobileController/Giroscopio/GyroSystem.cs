using UnityEngine;

public class GyroSystem : RotationSystem
{
    private Gyroscope gyro;
    private Quaternion rot;

    public override void Start()
    {
        gyro = Input.gyro;
        gyro.enabled = true;
        rot = gyro.attitude;
        change = rot.y;
    }

    public override void Update()
    {
        rot = gyro.attitude;
        gameObject.transform.localRotation = 
            new Quaternion(rot.x, rot.y - change, -rot.z, -rot.w);
    }

    public override void ResetValues()
    {

    }
}
