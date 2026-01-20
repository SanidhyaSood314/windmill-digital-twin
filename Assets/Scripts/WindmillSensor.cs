using UnityEngine;

public class WindmillSensor : MonoBehaviour
{
    public float windSpeed;     // m/s
    public float rpm;           // rotor speed
    public float powerOutput;   // watts
    public string status;

    // Constants
    float airDensity = 1.225f;
    float bladeRadius = 1.2f;
    float powerCoefficient = 0.4f;

    void Start()
    {
        InvokeRepeating("UpdateSensorData", 1f, 1f);
    }

    void UpdateSensorData()
    {
        // Simulated wind speed
        windSpeed = Random.Range(4f, 15f);

        // RPM from wind speed
        rpm = windSpeed * 12f;

        // Swept area
        float area = Mathf.PI * bladeRadius * bladeRadius;

        // Power calculation
        powerOutput = 0.5f * airDensity * area * powerCoefficient * Mathf.Pow(windSpeed, 3);

        if (windSpeed > 14f)
        {
            status = "WARNING: High Wind";
        }
        else
        {
            status = "Normal Operation";
        }

    }
}

