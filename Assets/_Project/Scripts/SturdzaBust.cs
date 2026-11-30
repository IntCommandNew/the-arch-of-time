using UnityEngine;

/// <summary>
/// Brings Mihail Sturdza's bust to life. It is on Sturdza.prefab, so the bust beside the academy (both quest modes)
/// and the one placed in Ask Sturdza both have it. It never moves or turns the bust itself, only his head and face:
/// - the head's animations (Animator on "Model", Sturdza.controller): Idle; Talk while his voice is heard (his
///   recorded lines through the Narrator, his answers through AskVoice), with a Nod as he starts; Listen while the
///   visitor asks and Think while the answer is on its way (Ask Sturdza, AppController.SturdzaCue);
/// - the mouth (shape keys), from the loudness and brightness of his voice while it plays: the jaw opens with the
///   loudness, the lips round on dark sounds and widen on bright ones, and press together in the short silences;
/// - blinks now and then, and his eyes turned a little towards the camera (after the Animator, in LateUpdate).
/// </summary>
public class SturdzaBust : MonoBehaviour
{
    /// <summary>What he does while he isn't speaking (Ask Sturdza).</summary>
    public enum Cue { Quiet, Listening, Thinking }

    [Header("Head")]
    [Tooltip("Seconds to cross-fade from one animation to the next.")]
    [SerializeField] float crossFade = 0.4f;
    [Tooltip("He nods as he starts speaking, at most once in this many seconds.")]
    [SerializeField] float nodEvery = 10f;

    [Header("Mouth (0 to 1 of each shape key)")]
    [Tooltip("The jaw's opening on his loudest sounds.")]
    [SerializeField] float jawMax = 0.8f;
    [Tooltip("How round the lips get on dark sounds (o, u).")]
    [SerializeField] float roundMax = 0.55f;
    [Tooltip("How wide the lips get on bright sounds (e, i).")]
    [SerializeField] float wideMax = 0.5f;
    [Tooltip("How much the lips press together in the short silences while he speaks.")]
    [SerializeField] float pressMax = 0.35f;
    [Tooltip("Below this share of his recent loudness the mouth closes.")]
    [SerializeField] float silence = 0.12f;

    [Header("Eyes")]
    [Tooltip("Seconds between two blinks, at random within this range.")]
    [SerializeField] Vector2 blinkEvery = new Vector2(2.5f, 6f);
    [Tooltip("Seconds a blink takes (closing and opening).")]
    [SerializeField] float blinkLength = 0.2f;
    [Tooltip("Largest turn of the eyes towards the camera, in degrees.")]
    [SerializeField] float lookMax = 12f;
    [Tooltip("The eyes follow the camera only while it is within this angle of his face's front, in degrees.")]
    [SerializeField] float lookCone = 70f;

    const int Samples = 256;
    const int Bins = 512;

    // The scene's voices and the app (found once; the bust is made at runtime, so they can't be assigned).
    static Narrator narrator;
    static AskVoice askVoice;
    static AppController app;
    static bool searched;

    Animator animator;
    SkinnedMeshRenderer face;
    Transform model, head, eyeLeft, eyeRight;
    Vector3 eyeLeftForward, eyeRightForward; // each eye's forward, in its own space (from the rest pose)
    Vector3 headForward;                     // the face's front, in the head's space (from the rest pose)
    int jawOpen, mouthRound, mouthWide, mouthPress, smile, browRaise, browFrown, blinkLeft, blinkRight;

    readonly float[] samples = new float[Samples];
    readonly float[] spectrum = new float[Bins];
    string state;
    bool wasTalking;
    float lastNod = -999f, nodUntil, nodLength = 1.5f;
    float loudest = 0.05f;   // his recent loudness (RMS), slowly forgotten
    float jaw, round, wide, press, raise, frown, smiling, look;
    float brightness = 0.4f;
    float nextBlink, blinkStart = -1f;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
        model = animator != null ? animator.transform : transform;
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Head") head = t;
            else if (t.name == "Eye_L") eyeLeft = t;
            else if (t.name == "Eye_R") eyeRight = t;
            else if (t.name == "Bust") face = t.GetComponent<SkinnedMeshRenderer>();
        }
        if (face != null)
        {
            var mesh = face.sharedMesh;
            jawOpen = mesh.GetBlendShapeIndex("Jaw_Open");
            mouthRound = mesh.GetBlendShapeIndex("Mouth_Round");
            mouthWide = mesh.GetBlendShapeIndex("Mouth_Wide");
            mouthPress = mesh.GetBlendShapeIndex("Mouth_Press");
            smile = mesh.GetBlendShapeIndex("Smile_Slight");
            browRaise = mesh.GetBlendShapeIndex("Brow_Raise");
            browFrown = mesh.GetBlendShapeIndex("Brow_Frown");
            blinkLeft = mesh.GetBlendShapeIndex("Blink_L");
            blinkRight = mesh.GetBlendShapeIndex("Blink_R");
        }
        // In the rest pose (before the Animator runs) the eyes look straight ahead: the model's front (+Z).
        if (eyeLeft != null) eyeLeftForward = Quaternion.Inverse(eyeLeft.rotation) * model.forward;
        if (eyeRight != null) eyeRightForward = Quaternion.Inverse(eyeRight.rotation) * model.forward;
        if (head != null) headForward = Quaternion.Inverse(head.rotation) * model.forward;
        if (animator != null)
        {
            animator.applyRootMotion = false;
            foreach (var clip in animator.runtimeAnimatorController != null
                         ? animator.runtimeAnimatorController.animationClips : new AnimationClip[0])
                if (clip.name == "Nod") nodLength = clip.length;
        }
        nextBlink = Time.time + Random.Range(blinkEvery.x, blinkEvery.y);
    }

    void OnEnable() => state = null; // the Animator starts again in Idle

    void Update()
    {
        FindVoices();
        bool talking = Talking(out AudioSource voice);
        var cue = app != null ? app.SturdzaCue : Cue.Quiet;
        UpdateHead(talking, cue);
        UpdateMouth(talking, voice, cue);
    }

    void LateUpdate() => LookAtCamera();

    static void FindVoices()
    {
        if (searched && app != null) return; // searched again after a scene change
        searched = true;
        narrator = FindFirstObjectByType<Narrator>();
        askVoice = FindFirstObjectByType<AskVoice>();
        app = FindFirstObjectByType<AppController>();
    }

    /// He speaks: his recorded line (the Narrator, Sturdza's role) or his answer (Ask Sturdza). voice = the
    /// source playing it, or null (between two lines, or Android's voice reading a line without a recording).
    static bool Talking(out AudioSource voice)
    {
        voice = null;
        if (askVoice != null && askVoice.IsSpeaking)
        {
            voice = askVoice.Source;
            return true;
        }
        if (narrator != null && narrator.CurrentRole == VoiceRole.Sturdza)
        {
            voice = narrator.PlayingSource;
            return true;
        }
        return false;
    }

    // Head
    void UpdateHead(bool talking, Cue cue)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;
        float now = Time.time;
        if (talking && !wasTalking && now - lastNod >= nodEvery)
        {
            lastNod = now;
            nodUntil = now + nodLength - crossFade;
            Play("Nod");
        }
        wasTalking = talking;
        if (now < nodUntil) return;
        Play(talking ? "Talk" : cue == Cue.Listening ? "Listen" : cue == Cue.Thinking ? "Think" : "Idle");
    }

    void Play(string next)
    {
        if (next == state) return;
        if (state == null) animator.Play(next, 0, 0f);
        else animator.CrossFadeInFixedTime(next, crossFade);
        state = next;
    }

    // Face
    void UpdateMouth(bool talking, AudioSource voice, Cue cue)
    {
        if (face == null) return;
        float dt = Time.deltaTime;
        float level = 0f; // the voice's loudness now, as a share of his recent loudness
        if (voice != null && voice.isPlaying)
        {
            voice.GetOutputData(samples, 0);
            float sum = 0f;
            for (int i = 0; i < Samples; i++) sum += samples[i] * samples[i];
            float rms = Mathf.Sqrt(sum / Samples);
            loudest = Mathf.Max(rms, Mathf.Max(0.02f, loudest - 0.02f * dt));
            level = rms / loudest;

            // Brightness: the share of 1.8 to 5 kHz against 150 Hz to 5 kHz (bright e, i; dark o, u).
            voice.GetSpectrumData(spectrum, 0, FFTWindow.Hamming);
            float binHz = AudioSettings.outputSampleRate * 0.5f / Bins;
            float low = Band(150f, 900f, binHz), high = Band(1800f, 5000f, binHz);
            if (low + high > 1e-6f) brightness = Mathf.Lerp(brightness, high / (low + high), Ease(12f, dt));
        }
        else if (talking && narrator != null && narrator.ReadingWithEngine)
        {
            // Android's voice reads a line without a recording: no sound to follow, a plain speaking rhythm.
            float t = Time.time;
            level = Mathf.Clamp01(Mathf.PerlinNoise(t * 5f, 0.3f) * 1.4f - 0.2f);
            brightness = Mathf.PerlinNoise(t * 1.3f, 7.1f) * 0.6f;
        }

        float open = Mathf.Clamp01((level - silence) / (1f - silence));
        jaw = Mathf.Lerp(jaw, open * jawMax, Ease(open * jawMax > jaw ? 30f : 14f, dt));
        float bright = Mathf.Clamp01((brightness - 0.15f) / 0.35f);
        round = Mathf.Lerp(round, open * (1f - bright) * roundMax, Ease(14f, dt));
        wide = Mathf.Lerp(wide, open * bright * wideMax, Ease(14f, dt));
        press = Mathf.Lerp(press, talking && level < silence ? pressMax : 0f, Ease(18f, dt));

        // Brows and a slight smile: a little lift on his loudest stresses, a frown while he thinks.
        float raiseTo = cue == Cue.Listening ? 0.25f : talking && level > 0.92f ? 0.4f : 0f;
        raise = Mathf.Lerp(raise, raiseTo, Ease(raiseTo > raise ? 10f : 2f, dt));
        frown = Mathf.Lerp(frown, cue == Cue.Thinking && !talking ? 0.4f : 0f, Ease(3f, dt));
        smiling = Mathf.Lerp(smiling, talking ? 0.1f : cue == Cue.Thinking ? 0f : 0.2f, Ease(2f, dt));

        Set(jawOpen, jaw);
        Set(mouthRound, round);
        Set(mouthWide, wide);
        Set(mouthPress, press);
        Set(browRaise, raise);
        Set(browFrown, frown);
        Set(smile, smiling);
        float blink = Blink();
        Set(blinkLeft, blink);
        Set(blinkRight, blink);
    }

    float Band(float fromHz, float toHz, float binHz)
    {
        int a = Mathf.Clamp(Mathf.FloorToInt(fromHz / binHz), 0, Bins - 1);
        int b = Mathf.Clamp(Mathf.CeilToInt(toHz / binHz), a + 1, Bins);
        float sum = 0f;
        for (int i = a; i < b; i++) sum += spectrum[i];
        return sum;
    }

    float Blink()
    {
        float now = Time.time;
        if (blinkStart < 0f && now >= nextBlink)
        {
            blinkStart = now;
            // Now and then a second blink right after the first.
            nextBlink = now + (Random.value < 0.15f ? blinkLength + 0.15f : Random.Range(blinkEvery.x, blinkEvery.y));
        }
        if (blinkStart < 0f) return 0f;
        float t = (now - blinkStart) / blinkLength;
        if (t >= 1f)
        {
            blinkStart = -1f;
            return 0f;
        }
        return t < 0.4f ? t / 0.4f : 1f - (t - 0.4f) / 0.6f; // closes fast, opens a little slower
    }

    void Set(int index, float weight)
    {
        if (index >= 0) face.SetBlendShapeWeight(index, weight * 100f);
    }

    static float Ease(float rate, float dt) => 1f - Mathf.Exp(-rate * dt);

    // Eyes
    void LookAtCamera()
    {
        var cam = Camera.main;
        if (cam == null || head == null) return;
        // Only while the camera is in front of his face.
        Vector3 toCamera = cam.transform.position - head.position;
        Vector3 faceFront = head.rotation * headForward;
        bool inFront = toCamera.sqrMagnitude > 1e-8f && Vector3.Angle(faceFront, toCamera) < lookCone;
        look = Mathf.Lerp(look, inFront ? 1f : 0f, Ease(4f, Time.deltaTime));
        if (look < 0.01f) return;
        Turn(eyeLeft, eyeLeftForward, cam.transform.position);
        Turn(eyeRight, eyeRightForward, cam.transform.position);
    }

    void Turn(Transform eye, Vector3 localForward, Vector3 target)
    {
        if (eye == null) return;
        Vector3 gaze = eye.rotation * localForward;
        Vector3 wanted = target - eye.position;
        float angle = Vector3.Angle(gaze, wanted);
        if (angle < 0.01f) return;
        Quaternion turn = Quaternion.FromToRotation(gaze, wanted);
        float limited = Mathf.Min(angle, lookMax) / angle * look;
        eye.rotation = Quaternion.Slerp(Quaternion.identity, turn, limited) * eye.rotation;
    }
}
