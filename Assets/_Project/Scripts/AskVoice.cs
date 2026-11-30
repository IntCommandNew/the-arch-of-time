using UnityEngine;

/// <summary>
/// Plays Sturdza's spoken answer (Ask Sturdza): one clip at a time, paused and resumed by the app's voice switch
/// (the narrator's, so the switch is the same everywhere). The clip is made by the server for each answer and
/// thrown away with it. Its AudioSource is on a child object of its own: the narrator takes the first AudioSource on
/// this object, so one added here could end up shared with it.
/// </summary>
public class AskVoice : MonoBehaviour
{
    AudioSource source;
    AudioClip clip;
    bool paused;

    public bool IsPlaying => source != null && clip != null && (source.isPlaying || paused);
    public bool IsPaused => paused;

    /// <summary>True while his answer is heard (not paused): his bust talks.</summary>
    public bool IsSpeaking => source != null && clip != null && source.isPlaying && !paused;

    /// <summary>The source playing his answer (for his mouth).</summary>
    public AudioSource Source => source;

    void Awake()
    {
        var holder = new GameObject("Ask Voice");
        holder.transform.SetParent(transform, false);
        source = holder.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
    }

    /// <summary>Plays a new answer (the one before is dropped).</summary>
    public void Play(AudioClip newClip)
    {
        Stop();
        if (newClip == null) return;
        clip = newClip;
        source.clip = clip;
        source.Play();
    }

    /// <summary>Pauses where it is (the voice switched off).</summary>
    public void Pause()
    {
        if (clip == null || paused || !source.isPlaying) return;
        source.Pause();
        paused = true;
    }

    /// <summary>Carries on from where it paused; false if nothing was paused.</summary>
    public bool Resume()
    {
        if (clip == null || !paused) return false;
        source.UnPause();
        paused = false;
        return true;
    }

    /// <summary>Stops and drops the clip (a new question, leaving the screen).</summary>
    public void Stop()
    {
        if (source != null) source.Stop();
        paused = false;
        if (clip != null) Destroy(clip);
        clip = null;
    }

    void OnDisable() => Stop();
}
