using System;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

/// <summary>
/// Records a spoken question while "Hold to ask" is held (Ask Sturdza) and hands it over as a WAV file (16-bit mono,
/// 16 kHz when the microphone allows it). The microphone permission is asked the first time it is needed, never at
/// launch. Nothing is kept: the recording only lives until it is sent.
/// </summary>
public class AskRecorder : MonoBehaviour
{
    public enum PermissionState { Granted, Asking, Denied }

    [Tooltip("Longest recording (seconds): it stops by itself after this.")]
    [SerializeField] int maxSeconds = 30;
    [Tooltip("Shorter recordings are treated as a tap, not a question (seconds).")]
    [SerializeField] float minSeconds = 0.5f;
    [SerializeField] int preferredRate = 16000;

    /// <summary>Raised when the permission answer comes in (granted or not).</summary>
    public event Action PermissionChanged;

    public bool HasMicrophone => Microphone.devices.Length > 0;

    /// <summary>
    /// Whether to offer "Hold to ask". Android lists no microphone until its permission is granted (phone test,
    /// 28 Nov 2026: the button stayed hidden, so the permission was never asked), so before that one is assumed;
    /// the first press asks for the permission.
    /// </summary>
    public bool CanOffer
    {
        get
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
                return true;
#endif
            return HasMicrophone;
        }
    }
    public bool IsRecording { get; private set; }
    public PermissionState Permission { get; private set; } = PermissionState.Granted;

    /// <summary>The recording reached its longest length and stopped by itself.</summary>
    public bool ReachedMax => IsRecording && Time.realtimeSinceStartup - startTime >= maxSeconds;

    AudioClip clip;
    string device;
    int rate;
    float startTime;

    /// <summary>True when recording may start now; otherwise asks for the permission (see Permission).</summary>
    public bool EnsurePermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
        {
            Permission = PermissionState.Granted;
            return true;
        }
        if (Permission == PermissionState.Asking) return false;
        Permission = PermissionState.Asking;
        var callbacks = new PermissionCallbacks();
        callbacks.PermissionGranted += _ => SetPermission(PermissionState.Granted);
        callbacks.PermissionDenied += _ => SetPermission(PermissionState.Denied);
        UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone, callbacks);
        Debug.Log("[AskRecorder] Asking for the microphone permission.");
        return false;
#else
        Permission = PermissionState.Granted;
        return true;
#endif
    }

    void SetPermission(PermissionState state)
    {
        Permission = state;
        Debug.Log($"[AskRecorder] Microphone permission: {state}.");
        PermissionChanged?.Invoke();
    }

    /// <summary>Starts recording (false if there is no microphone or it could not start).</summary>
    public bool Begin()
    {
        if (IsRecording) return false;
        if (!HasMicrophone)
        {
            Debug.LogWarning("[AskRecorder] No microphone found.");
            return false;
        }
        device = Microphone.devices[0];
        Microphone.GetDeviceCaps(device, out int minRate, out int maxRate);
        rate = minRate == 0 && maxRate == 0 ? preferredRate : Mathf.Clamp(preferredRate, minRate, maxRate);
        clip = Microphone.Start(device, false, maxSeconds, rate);
        if (clip == null) return false;
        IsRecording = true;
        startTime = Time.realtimeSinceStartup;
        return true;
    }

    /// <summary>Stops recording; the WAV file, or null when it was too short (a tap) or failed.</summary>
    public byte[] End(out float seconds)
    {
        seconds = 0f;
        if (!IsRecording) return null;
        IsRecording = false;
        int samples = Microphone.GetPosition(device);
        if (samples <= 0 && !Microphone.IsRecording(device)) samples = clip.samples; // ran to its full length
        Microphone.End(device);
        seconds = clip != null && clip.frequency > 0 ? samples / (float)clip.frequency : 0f;
        byte[] wav = null;
        if (clip != null && seconds >= minSeconds)
        {
            var data = new float[samples * clip.channels];
            clip.GetData(data, 0);
            wav = ToWav(data, clip.channels, clip.frequency);
        }
        if (clip != null) Destroy(clip);
        clip = null;
        Debug.Log($"[AskRecorder] Recorded {seconds:0.0} s at {rate} Hz" + (wav == null ? " (too short)." : "."));
        return wav;
    }

    /// <summary>Drops a recording in progress (leaving the screen).</summary>
    public void Cancel()
    {
        if (!IsRecording) return;
        IsRecording = false;
        Microphone.End(device);
        if (clip != null) Destroy(clip);
        clip = null;
    }

    void OnDisable() => Cancel();

    void OnApplicationPause(bool paused)
    {
        if (paused) Cancel();
    }

    /// 16-bit PCM WAV, mono (channels are averaged).
    static byte[] ToWav(float[] data, int channels, int frequency)
    {
        int frames = data.Length / Mathf.Max(1, channels);
        var bytes = new byte[44 + frames * 2];
        void Text(int at, string s)
        {
            for (int i = 0; i < s.Length; i++) bytes[at + i] = (byte)s[i];
        }
        void Int32(int at, int v) => BitConverter.GetBytes(v).CopyTo(bytes, at);
        void Int16(int at, short v) => BitConverter.GetBytes(v).CopyTo(bytes, at);
        Text(0, "RIFF");
        Int32(4, 36 + frames * 2);
        Text(8, "WAVEfmt ");
        Int32(16, 16);
        Int16(20, 1);
        Int16(22, 1);
        Int32(24, frequency);
        Int32(28, frequency * 2);
        Int16(32, 2);
        Int16(34, 16);
        Text(36, "data");
        Int32(40, frames * 2);
        for (int f = 0; f < frames; f++)
        {
            float sum = 0f;
            for (int c = 0; c < channels; c++) sum += data[f * channels + c];
            short sample = (short)Mathf.Clamp(Mathf.RoundToInt(sum / channels * 32767f), -32768, 32767);
            Int16(44 + f * 2, sample);
        }
        return bytes;
    }
}
