using UnityEngine;
using UnityEngine.UI;

public class UIDashboard : MonoBehaviour
{
    public WindmillSensor sensor;

    public Text windSpeedText;
    public Text rpmText;
    public Text powerText;
    public Text statusText;


    void Update()
    {
        if (sensor != null)
        {
            windSpeedText.text = "Wind Speed: " + sensor.windSpeed.ToString("F2") + " m/s";
            rpmText.text = "RPM: " + sensor.rpm.ToString("F1");
            powerText.text = "Power: " + sensor.powerOutput.ToString("F1") + " W";
            statusText.text = "Status: " + sensor.status;

        }
    }
}
