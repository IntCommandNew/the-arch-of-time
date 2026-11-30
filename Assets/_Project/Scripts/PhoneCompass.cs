using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#if UNITY_ANDROID
using UnityEngine.InputSystem.Android;
#endif

/// <summary>
/// The phone's compass heading (0 = true north, 90 = east), from the new Input System.
///
/// The project uses only the new Input System, so the legacy Input.compass gives nothing (the needle was never
/// seen on the phone before this, 22 Nov 2026). Source: Android's rotation vector sensor (accelerometer +
/// gyroscope + magnetometer, referenced to magnetic north). Not AttitudeSensor.current: on Android the game
/// rotation vector is an AttitudeSensor too, and its yaw has no north.
///
/// The heading follows how the phone is held: where its top points when it lies flat, where the back camera
/// looks when it is held up, and in between a mix of both (the direction of top + back, which never vanishes
/// between those two). Magnetic north is turned into true north with the declination, since the target's
/// bearing is a true bearing.
/// </summary>
public static class PhoneCompass
{
    /// <summary>Magnetic declination (degrees, east positive): about +6 in Iasi in 2026.</summary>
    public const float Declination = 6f;

    const float LogSeconds = 5f;
    // Readings per second asked of the sensor (the needle is drawn every frame).
    const float SamplingHz = 50f;

    /// <summary>
    /// How far the screen is from facing straight up, from the last reading: 0 = flat on a table, screen up;
    /// 90 = held upright; 180 = screen down.
    /// </summary>
    public static float Tilt { get; private set; } = 90f;

    static AttitudeSensor sensor;
    static double enabledAt;
    static bool searched;
    static float nextLog;

    /// <summary>Switches the sensor on (safe to call again).</summary>
    public static void Start()
    {
        if (sensor == null && !searched) Find();
        if (sensor == null || sensor.enabled) return;
        InputSystem.EnableDevice(sensor);
        enabledAt = InputState.currentTime;
        sensor.samplingFrequency = SamplingHz;
        string rate;
        try { rate = sensor.samplingFrequency.ToString("0"); }
        catch (System.NotSupportedException) { rate = "?"; }
        Debug.Log($"[PhoneCompass] Rotation vector on: {sensor.name}, {rate} Hz");
    }

    /// <summary>Switches the sensor off.</summary>
    public static void Stop()
    {
        if (sensor != null && sensor.enabled) InputSystem.DisableDevice(sensor);
    }

    /// <summary>The heading, once the sensor has sent a reading since it was switched on.</summary>
    public static bool TryGetHeading(out float heading)
    {
        heading = 0f;
        if (sensor == null || !sensor.enabled || sensor.lastUpdateTime <= enabledAt) return false;

        // Android's frames: device x right, y top, z out of the screen; world x east, y north, z up.
        // The quaternion turns device vectors into world vectors.
        Quaternion q = sensor.attitude.ReadValue();
        Tilt = Mathf.Acos(Mathf.Clamp((q * Vector3.forward).z, -1f, 1f)) * Mathf.Rad2Deg;
        Vector3 world = q * new Vector3(0f, 1f, -1f);
        if (world.x * world.x + world.y * world.y < 0.01f) return false;
        float magnetic = Mathf.Atan2(world.x, world.y) * Mathf.Rad2Deg;
        heading = Mathf.Repeat(magnetic + Declination, 360f);

        if (Time.unscaledTime >= nextLog)
        {
            nextLog = Time.unscaledTime + LogSeconds;
            Debug.Log($"[PhoneCompass] heading {heading:0} (magnetic {Mathf.Repeat(magnetic, 360f):0}), " +
                      $"tilt {Tilt:0}, " +
                      $"q {q.x:0.00} {q.y:0.00} {q.z:0.00} {q.w:0.00}");
        }
        return true;
    }

    static void Find()
    {
        searched = true;
#if UNITY_ANDROID
        foreach (var device in InputSystem.devices)
        {
            if (device is AndroidRotationVector rotation)
            {
                sensor = rotation;
                return;
            }
        }
#endif
        string names = "";
        foreach (var device in InputSystem.devices)
            if (device is Sensor) names += (names.Length > 0 ? ", " : "") + device.layout;
        Debug.LogWarning($"[PhoneCompass] No rotation vector sensor; sensors: {names}");
    }
}
