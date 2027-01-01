using UnityEngine;

public class GyroSystem : RotationSystem
{
    private Gyroscope gyro;
    private Quaternion rot;
    private Quaternion initialRotation;

    public GyroSystem(GameObject gameObject)
    {
        this.gameObject = gameObject;
    }

    public override void Start()
    {
        gyro = Input.gyro;
        gyro.enabled = true;
        initialRotation = gyro.attitude;
        //rot = gyro.attitude;
        //change = rot.y;
    }

    public override void Update()
    {
        rot = gyro.attitude;
        Quaternion offset = Quaternion.Inverse(initialRotation);
        Quaternion targetRotation = offset * rot;

        targetRotation.ToAngleAxis(out float angle, out Vector3 axis);

        angle *= -sensitivity;

        gameObject.transform.localRotation = Quaternion.AngleAxis(angle, axis);
        //gameObject.transform.localRotation = offset * rot;
        //gameObject.transform.localRotation = 
        //  new Quaternion(rot.x, rot.y - change, -rot.z, -rot.w);
    }

    public override void ResetValues()
    {
        initialRotation = gyro.attitude;
        //rot = gyro.attitude;
        //change = rot.y;
    }
}
