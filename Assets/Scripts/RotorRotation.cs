using UnityEngine;

public class RotorRotation : MonoBehaviour
{
    public WindmillSensor sensor;   // reference to sensor
    public float rotationMultiplier = 1.2f;

    void Update()
    {
        if (sensor != null)
        {
            float rotationSpeed = sensor.rpm * rotationMultiplier;
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        }
    }
}