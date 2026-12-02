using System;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

// VR HW3: Arduino <-> Unity bridge
// Arduino -> VR : potentiometer value (0-1023) rotates sensorTarget
// VR -> Arduino : SetServoAngle(0-180) is sent to the servo motor
public class ArduinoBridge : MonoBehaviour
{
    [Header("Serial")]
    public string portName = "COM3";   // check Arduino IDE > Tools > Port
    public int baudRate = 9600;

    [Header("Arduino -> VR")]
    public Transform sensorTarget;     // object rotated by the potentiometer
    public float maxAngle = 360f;      // pot 1023 = this angle
    public float smoothing = 10f;

    [Header("VR -> Arduino")]
    public float sendInterval = 0.05f; // send at most 20 times per second

    SerialPort port;
    Thread readThread;
    volatile bool running;
    volatile int latestSensor = -1;

    int pendingAngle = -1;
    int lastSentAngle = -1;
    float lastSendTime;
    float currentY;

    void Start()
    {
        try
        {
            port = new SerialPort(portName, baudRate);
            port.ReadTimeout = 100;
            port.NewLine = "\n";
            port.DtrEnable = true;
            port.Open();

            running = true;
            readThread = new Thread(ReadLoop) { IsBackground = true };
            readThread.Start();
            Debug.Log($"[ArduinoBridge] Opened {portName}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[ArduinoBridge] Cannot open {portName}: {e.Message}");
        }
    }

    // Runs in the background so reading serial never freezes the game
    void ReadLoop()
    {
        while (running)
        {
            try
            {
                string line = port.ReadLine();
                if (int.TryParse(line.Trim(), out int v)) latestSensor = v;
            }
            catch (TimeoutException) { }
            catch (Exception) { if (!running) break; }
        }
    }

    void Update()
    {
        // Arduino -> VR
        int v = latestSensor;
        if (sensorTarget != null && v >= 0)
        {
            float targetY = v / 1023f * maxAngle;
            currentY = Mathf.LerpAngle(currentY, targetY, Time.deltaTime * smoothing);
            sensorTarget.localRotation = Quaternion.Euler(0f, currentY, 0f);
        }

        // VR -> Arduino (only when changed, throttled)
        if (pendingAngle >= 0 && pendingAngle != lastSentAngle &&
            Time.time - lastSendTime >= sendInterval)
        {
            Send(pendingAngle);
        }
    }

    // Hook this to Slider > On Value Changed (Dynamic float). Slider range 0-180.
    public void SetServoAngle(float angle)
    {
        pendingAngle = Mathf.Clamp(Mathf.RoundToInt(angle), 0, 180);
    }

    void Send(int angle)
    {
        if (port == null || !port.IsOpen) return;
        try
        {
            port.WriteLine(angle.ToString());
            lastSentAngle = angle;
            lastSendTime = Time.time;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[ArduinoBridge] Send failed: {e.Message}");
        }
    }

    void OnDestroy()
    {
        running = false;
        if (readThread != null && readThread.IsAlive) readThread.Join(200);
        if (port != null && port.IsOpen) port.Close();
    }
}
