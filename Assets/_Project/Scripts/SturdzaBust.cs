using UnityEngine;

/// <summary>
/// Brings Mihail Sturdza's marble bust to life. It is on Sturdza.prefab, so the bust beside the academy (both quest
/// modes) and the one placed in Ask Sturdza both have it. It never moves or turns the bust itself, only his head
/// and face:
/// - the head's animations (Animator on "Model", Sturdza.controller): Idle; Talk while his voice is heard (his
///   recorded lines through the Narrator, his answers through AskVoice), with a Nod as he starts; Listen while the
///   visitor asks and Think while the answer is on its way (Ask Sturdza, AppController.SturdzaCue);
/// - lip sync: the vowel shapes (V_A, V_E, V_I, V_O, V_U) from the first two formants of his voice while it plays,
///   opened with its loudness (+ a little Jaw_Open on top); V_F on hissing sounds (f, v, s); V_Closed (lips
///   together) in the short silences;
/// - bigger head and neck movement (after the Animator, in LateUpdate; the teacher's feedback, 14 Dec 2026): the
///   clips' motion made larger, and the head turning with his gaze: towards the visitor when he looks at them (the
///   eyes first, the head following), part of the way when he glances elsewhere, and now and then a look around;
/// - his eyes (after the Animator, in LateUpdate): they look around and meet the camera's in spells, more while he
///   speaks or listens, with quick saccades; blinks at random moments and now and then with a glance;
/// - brows and a slight smile with the speech and the cue.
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
    [Tooltip("How far the vowel shapes go on his loudest sounds.")]
    [SerializeField] float vowelMax = 1f;
    [Tooltip("Extra jaw opening on his loudest sounds, on top of the vowel shapes (user, 6 Dec 2026: open more).")]
    [SerializeField] float jawBoost = 0.35f;
    [Tooltip("How far the f / v shape goes on hissing sounds.")]
    [SerializeField] float fricativeMax = 0.7f;
    [Tooltip("How much the lips press together in the short silences while he speaks.")]
    [SerializeField] float closedMax = 0.6f;
    [Tooltip("Below this share of his recent loudness the mouth closes.")]
    [SerializeField] float silence = 0.12f;

    [Header("Eyes")]
    [Tooltip("Seconds between two blinks, at random within this range.")]
    [SerializeField] Vector2 blinkEvery = new Vector2(2.5f, 6f);
    [Tooltip("Seconds a blink takes (closing and opening).")]
    [SerializeField] float blinkLength = 0.2f;
    [Tooltip("Largest turn of the eyes from the face's front, in degrees.")]
    [SerializeField] float lookMax = 14f;
    [Tooltip("He can meet the camera's eyes only while it is within this angle of his face's front, in degrees.")]
    [SerializeField] float lookCone = 70f;
    [Tooltip("Share of the glances that meet the camera while he speaks or listens.")]
    [SerializeField] float contactTalking = 0.65f;
    [Tooltip("Share of the glances that meet the camera while he is quiet.")]
    [SerializeField] float contactQuiet = 0.35f;
    [Tooltip("Seconds a look at the camera lasts, at random within this range.")]
    [SerializeField] Vector2 contactHold = new Vector2(1.2f, 3.5f);
    [Tooltip("Seconds a look elsewhere lasts, at random within this range.")]
    [SerializeField] Vector2 awayHold = new Vector2(0.8f, 2.5f);
    [Tooltip("How far he looks elsewhere: degrees to the sides (x) and up or down (y).")]
    [SerializeField] Vector2 awayRange = new Vector2(12f, 7f);
    [Tooltip("Chance of a blink when his eyes jump to a new place.")]
    [SerializeField] float blinkOnGlance = 0.35f;

    [Header("Head movement")]
    [Tooltip("The clips' head and neck motion is made this many times larger.")]
    [SerializeField] float clipBoost = 2.2f;
    [Tooltip("...and the chest's (breathing).")]
    [SerializeField] float chestBoost = 1.5f;
    [Tooltip("How much of the way to the visitor the head turns when he looks at them (the eyes do the rest).")]
    [SerializeField] float followShare = 0.75f;
    [Tooltip("How much of a glance elsewhere the head turns.")]
    [SerializeField] float awayShare = 0.6f;
    [Tooltip("The head's largest turn to either side (degrees, neck and head together).")]
    [SerializeField] float headYawMax = 28f;
    [Tooltip("Its largest tilt up and down (degrees).")]
    [SerializeField] Vector2 headPitchMax = new Vector2(10f, 12f);
    [Tooltip("Seconds the head takes to follow the eyes (about).")]
    [SerializeField] float headLag = 0.35f;
    [Tooltip("The neck's share of a turn (the head does the rest).")]
    [SerializeField] float neckShare = 0.4f;
    [Tooltip("While quiet, the chance that a glance elsewhere is a look around (a bigger turn of the head).")]
    [SerializeField] float lookAroundChance = 0.3f;
    [Tooltip("A look around: degrees to the side and up.")]
    [SerializeField] Vector2 lookAroundRange = new Vector2(22f, 6f);

    const int Samples = 256;
    const int Bins = 1024;

    // Vowel formants of a man's voice (F1, F2 in Hz), close enough for English and Romanian.
    static readonly Vector2[] Formants =
    {
        new Vector2(730f, 1150f), // a
        new Vector2(530f, 1800f), // e
        new Vector2(290f, 2250f), // i
        new Vector2(560f, 880f),  // o
        new Vector2(320f, 860f),  // u
    };
    static readonly string[] VowelShapes = { "V_A", "V_E", "V_I", "V_O", "V_U" };

    // The scene's voices and the app (found once; the bust is made at runtime, so they can't be assigned).
    static Narrator narrator;
    static AskVoice askVoice;
    static AppController app;
    static bool searched;

    Animator animator;
    SkinnedMeshRenderer face;
    Transform model, head, eyeLeft, eyeRight, neck, chest;
    Quaternion headRest, neckRest, chestRest; // their local rotations in the rest pose
    // What the Animator gave them and what this script then wrote: an Animator that culls (off screen) leaves the
    // bones as they were, and the boost and the turn must not pile up on their own result.
    readonly Quaternion[] animated = new Quaternion[3], written = new Quaternion[3];
    bool wroteBones;
    Transform[] bones = new Transform[0];      // head, neck, chest
    Vector2 headTurn, headTurnSpeed;          // the head's own turn now (degrees: to the bust's +X +, up +)
    bool lookingAround;
    Vector3 eyeLeftForward, eyeRightForward; // each eye's forward, in its own space (from the rest pose)
    Quaternion eyeLeftRest, eyeRightRest;    // each eye's local rotation in the rest pose
    Vector3 headForward, headUp;             // the face's front and up, in the head's space
    readonly int[] vowelIndex = new int[5];
    int jawIndex, closedIndex, fricativeIndex, smile, browRaise, browFrown, blinkLeft, blinkRight;
    int[] resetIndex = new int[0];           // the lip shapes kept at 0 (the visemes include them)

    readonly float[] samples = new float[Samples];
    readonly float[] spectrum = new float[Bins];
    readonly float[] envelope = new float[Bins];
    readonly float[] vowelWeight = new float[5];
    readonly float[] vowelShare = { 0.2f, 0.2f, 0.2f, 0.2f, 0.2f };
    readonly float[] vowelNear = new float[5];
    string state;
    bool wasTalking, talkingNow;
    Cue cueNow;
    float lastNod = -999f, nodUntil, nodLength = 1.5f;
    float loudest = 0.05f;   // his recent loudness (RMS), slowly forgotten
    float jaw, closed, fricative, raise, frown, smiling;
    float nextBlink, blinkStart = -1f;

    // Gaze
    bool lookingAtCamera;
    float glanceUntil;
    Vector2 awayAngles;      // the current look elsewhere: degrees to his left (+) / right and up (+) / down
    Vector3 gaze;            // where the eyes point now (world direction)
    bool gazeReady;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
        model = animator != null ? animator.transform : transform;
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Head") head = t;
            else if (t.name == "Eye_L") eyeLeft = t;
            else if (t.name == "Eye_R") eyeRight = t;
            else if (t.name == "Neck") neck = t;
            else if (t.name == "Chest") chest = t;
            else if (t.name == "Bust") face = t.GetComponent<SkinnedMeshRenderer>();
        }
        if (face != null)
        {
            var mesh = face.sharedMesh;
            for (int i = 0; i < VowelShapes.Length; i++) vowelIndex[i] = mesh.GetBlendShapeIndex(VowelShapes[i]);
            jawIndex = mesh.GetBlendShapeIndex("Jaw_Open");
            closedIndex = mesh.GetBlendShapeIndex("V_Closed");
            fricativeIndex = mesh.GetBlendShapeIndex("V_F");
            smile = mesh.GetBlendShapeIndex("Smile_Slight");
            browRaise = mesh.GetBlendShapeIndex("Brow_Raise");
            browFrown = mesh.GetBlendShapeIndex("Brow_Frown");
            blinkLeft = mesh.GetBlendShapeIndex("Blink_L");
            blinkRight = mesh.GetBlendShapeIndex("Blink_R");
            resetIndex = new[]
            {
                mesh.GetBlendShapeIndex("Mouth_Round"), mesh.GetBlendShapeIndex("Mouth_Wide"),
                mesh.GetBlendShapeIndex("Mouth_Press"),
            };
        }
        // In the rest pose (before the Animator runs) the eyes look straight ahead: the model's front (+Z).
        if (eyeLeft != null)
        {
            eyeLeftForward = Quaternion.Inverse(eyeLeft.rotation) * model.forward;
            eyeLeftRest = eyeLeft.localRotation;
        }
        if (eyeRight != null)
        {
            eyeRightForward = Quaternion.Inverse(eyeRight.rotation) * model.forward;
            eyeRightRest = eyeRight.localRotation;
        }
        bones = new[] { head, neck, chest };
        if (head != null) headRest = head.localRotation;
        if (neck != null) neckRest = neck.localRotation;
        if (chest != null) chestRest = chest.localRotation;
        if (head != null)
        {
            headForward = Quaternion.Inverse(head.rotation) * model.forward;
            headUp = Quaternion.Inverse(head.rotation) * model.up;
        }
        if (animator != null)
        {
            animator.applyRootMotion = false;
            foreach (var clip in animator.runtimeAnimatorController != null
                         ? animator.runtimeAnimatorController.animationClips : new AnimationClip[0])
                if (clip.name == "Nod") nodLength = clip.length;
        }
        nextBlink = Time.time + Random.Range(blinkEvery.x, blinkEvery.y);
    }

    void OnEnable()
    {
        state = null; // the Animator starts again in Idle
        gazeReady = false;
        glanceUntil = 0f;
        headTurn = headTurnSpeed = Vector2.zero;
        wroteBones = false;
    }

    void Update()
    {
        FindVoices();
        talkingNow = Talking(out AudioSource voice);
        cueNow = app != null ? app.SturdzaCue : Cue.Quiet;
        UpdateHead(talkingNow, cueNow);
        UpdateMouth(talkingNow, voice, cueNow);
    }

    void LateUpdate()
    {
        UpdateHeadPose();
        UpdateEyes();
    }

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

    // Mouth: lip sync
    void UpdateMouth(bool talking, AudioSource voice, Cue cue)
    {
        if (face == null) return;
        float dt = Time.deltaTime;
        float level = 0f; // the voice's loudness now, as a share of his recent loudness
        float hiss = 0f;  // how much of the sound is hissing (f, v, s, sh)
        if (voice != null && voice.isPlaying)
        {
            voice.GetOutputData(samples, 0);
            float sum = 0f;
            for (int i = 0; i < Samples; i++) sum += samples[i] * samples[i];
            float rms = Mathf.Sqrt(sum / Samples);
            loudest = Mathf.Max(rms, Mathf.Max(0.02f, loudest - 0.02f * dt));
            level = rms / loudest;

            voice.GetSpectrumData(spectrum, 0, FFTWindow.Hamming);
            float binHz = AudioSettings.outputSampleRate * 0.5f / Bins;
            float low = Band(100f, 1000f, binHz), high = Band(3500f, 8000f, binHz);
            if (low + high > 1e-7f) hiss = Mathf.Clamp01((high / (low + high) - 0.3f) / 0.4f);
            if (level > silence && hiss < 0.5f) Vowels(binHz, dt);
        }
        else if (talking && narrator != null && narrator.ReadingWithEngine)
        {
            // Android's voice reads a line without a recording: no sound to follow, a plain speaking rhythm.
            float t = Time.time;
            level = Mathf.Clamp01(Mathf.PerlinNoise(t * 5f, 0.3f) * 1.4f - 0.2f);
            int vowel = Mathf.Clamp(Mathf.FloorToInt(Mathf.PerlinNoise(t * 2.5f, 7.1f) * 5f), 0, 4);
            for (int i = 0; i < 5; i++)
                vowelShare[i] = Mathf.Lerp(vowelShare[i], i == vowel ? 1f : 0f, Ease(10f, dt));
        }

        float open = Mathf.Clamp01((level - silence) / (1f - silence));
        for (int i = 0; i < 5; i++)
        {
            float to = open * (1f - hiss) * vowelShare[i] * vowelMax;
            vowelWeight[i] = Mathf.Lerp(vowelWeight[i], to, Ease(to > vowelWeight[i] ? 30f : 16f, dt));
            Set(vowelIndex[i], vowelWeight[i]);
        }
        float jawTo = open * (1f - hiss) * jawBoost;
        jaw = Mathf.Lerp(jaw, jawTo, Ease(jawTo > jaw ? 30f : 16f, dt));
        Set(jawIndex, jaw);
        float hissTo = level > silence * 0.5f ? hiss * fricativeMax : 0f;
        fricative = Mathf.Lerp(fricative, hissTo, Ease(hissTo > fricative ? 30f : 16f, dt));
        closed = Mathf.Lerp(closed, talking && level < silence ? closedMax : 0f, Ease(18f, dt));
        Set(fricativeIndex, fricative);
        Set(closedIndex, closed);
        foreach (int index in resetIndex) Set(index, 0f);

        // Brows and a slight smile: a little lift on his loudest stresses, a frown while he thinks.
        float raiseTo = cue == Cue.Listening ? 0.25f : talking && level > 0.92f ? 0.4f : 0f;
        raise = Mathf.Lerp(raise, raiseTo, Ease(raiseTo > raise ? 10f : 2f, dt));
        frown = Mathf.Lerp(frown, cue == Cue.Thinking && !talking ? 0.4f : 0f, Ease(3f, dt));
        smiling = Mathf.Lerp(smiling, talking ? 0.1f : cue == Cue.Thinking ? 0f : 0.2f, Ease(2f, dt));
        Set(browRaise, raise);
        Set(browFrown, frown);
        Set(smile, smiling);
        float blink = Blink();
        Set(blinkLeft, blink);
        Set(blinkRight, blink);
    }

    /// The vowel now, from the spectrum's envelope: F1 = its highest peak between 250 and 1000 Hz, F2 = between
    /// 800 and 2800 Hz (at least 300 Hz above F1); each vowel weighed by how near its formants are.
    void Vowels(float binHz, float dt)
    {
        int half = Mathf.Max(1, Mathf.RoundToInt(100f / binHz)); // smooth over ~200 Hz: the harmonics merge
        int last = Mathf.Min(Bins - 1, Mathf.CeilToInt(3000f / binHz) + half);
        float run = 0f;
        for (int i = 0; i <= Mathf.Min(last + half, Bins - 1); i++)
        {
            run += spectrum[i];
            if (i - 2 * half - 1 >= 0) run -= spectrum[i - 2 * half - 1];
            if (i - half >= 0) envelope[i - half] = run;
        }
        float f1 = Peak(250f, 1000f, binHz);
        float f2 = Peak(Mathf.Max(800f, f1 + 300f), 2800f, binHz);
        float total = 0f;
        for (int i = 0; i < 5; i++)
        {
            float a = (f1 - Formants[i].x) / 180f, b = (f2 - Formants[i].y) / 400f;
            vowelNear[i] = Mathf.Exp(-0.5f * (a * a + b * b));
            total += vowelNear[i];
        }
        for (int i = 0; i < 5; i++)
            vowelShare[i] = Mathf.Lerp(vowelShare[i], total > 1e-4f ? vowelNear[i] / total : 0.2f, Ease(14f, dt));
    }

    float Peak(float fromHz, float toHz, float binHz)
    {
        int a = Mathf.Clamp(Mathf.FloorToInt(fromHz / binHz), 0, Bins - 1);
        int b = Mathf.Clamp(Mathf.CeilToInt(toHz / binHz), a + 1, Bins);
        int best = a;
        for (int i = a; i < b; i++)
            if (envelope[i] > envelope[best]) best = i;
        return best * binHz;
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

    // Head movement
    /// After the Animator: the clips' motion made larger, then the head turned with the gaze (neck and head share
    /// the turn, around the bust's own up and right axes, so it never leans).
    void UpdateHeadPose()
    {
        if (head == null || neck == null || model == null) return;
        for (int i = 0; i < bones.Length; i++)
        {
            if (bones[i] == null) continue;
            // Still what this script wrote last frame: the Animator didn't update it, so start from its last pose.
            if (!wroteBones || bones[i].localRotation != written[i]) animated[i] = bones[i].localRotation;
            bones[i].localRotation = animated[i];
        }
        Boost(head, headRest, clipBoost);
        Boost(neck, neckRest, clipBoost);
        if (chest != null) Boost(chest, chestRest, chestBoost);

        Vector2 wanted = Vector2.zero;
        var cam = Camera.main;
        if (gazeReady && lookingAtCamera && cam != null)
        {
            Vector3 toCamera = cam.transform.position - head.position;
            if (TryAngles(toCamera, out Vector2 angles) && Mathf.Abs(angles.x) < lookCone)
                wanted = angles * followShare;
        }
        else if (gazeReady)
        {
            wanted = awayAngles * (lookingAround ? 0.85f : awayShare);
        }
        wanted.x = Mathf.Clamp(wanted.x, -headYawMax, headYawMax);
        wanted.y = Mathf.Clamp(wanted.y, -headPitchMax.y, headPitchMax.x);
        headTurn = Vector2.SmoothDamp(headTurn, wanted, ref headTurnSpeed, headLag, Mathf.Infinity, Time.deltaTime);

        Vector3 up = model.up, right = model.right;
        Quaternion Turn(float share) =>
            Quaternion.AngleAxis(headTurn.x * share, up) * Quaternion.AngleAxis(-headTurn.y * share, right);
        neck.rotation = Turn(neckShare) * neck.rotation;
        head.rotation = Turn(1f - neckShare) * head.rotation;
        for (int i = 0; i < bones.Length; i++)
            if (bones[i] != null) written[i] = bones[i].localRotation;
        wroteBones = true;
    }

    /// A bone's motion away from its rest pose, made the given number of times larger.
    static void Boost(Transform bone, Quaternion rest, float factor)
    {
        var delta = Quaternion.Inverse(rest) * bone.localRotation;
        bone.localRotation = rest * Quaternion.SlerpUnclamped(Quaternion.identity, delta, factor);
    }

    /// A direction as degrees from the bust's front: to the side (+ = the bust's +X, as AngleAxis about its up
    /// turns) and up (+); false if it is behind him.
    bool TryAngles(Vector3 direction, out Vector2 angles)
    {
        Vector3 local = model.InverseTransformDirection(direction);
        angles = Vector2.zero;
        if (local.z <= 0.01f) return false;
        angles.x = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        angles.y = Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg;
        return true;
    }

    // Eyes
    void UpdateEyes()
    {
        if (head == null || eyeLeft == null || eyeRight == null) return;
        // The clips don't move the eyes: start from the rest pose every frame (the turns don't pile up).
        eyeLeft.localRotation = eyeLeftRest;
        eyeRight.localRotation = eyeRightRest;
        var cam = Camera.main;
        if (cam == null) return;

        float now = Time.time, dt = Time.deltaTime;
        Vector3 front = head.rotation * headForward, up = head.rotation * headUp;
        Vector3 right = Vector3.Cross(up, front).normalized;
        Vector3 eyes = (eyeLeft.position + eyeRight.position) * 0.5f;
        Vector3 toCamera = cam.transform.position - eyes;
        bool canMeet = toCamera.sqrMagnitude > 1e-8f && Vector3.Angle(front, toCamera) < lookCone;

        if (now >= glanceUntil || (lookingAtCamera && !canMeet)) NextGlance(canMeet);
        // A look elsewhere is set from the bust's own front (the head turns part of the way there itself).
        Vector3 target = lookingAtCamera && canMeet
            ? toCamera.normalized
            : Quaternion.AngleAxis(awayAngles.x, model.up) * Quaternion.AngleAxis(-awayAngles.y, model.right) *
              model.forward;
        // A little drift while holding a look (the eyes are never quite still).
        target = Quaternion.AngleAxis((Mathf.PerlinNoise(now * 0.7f, 3.3f) - 0.5f) * 1.2f, up)
                 * Quaternion.AngleAxis((Mathf.PerlinNoise(now * 0.7f, 9.1f) - 0.5f) * 0.8f, right) * target;
        // The eyes turn only so far from the face's front.
        float angle = Vector3.Angle(front, target);
        if (angle > lookMax) target = Vector3.Slerp(front, target, lookMax / angle);

        if (!gazeReady)
        {
            gaze = front;
            gazeReady = true;
        }
        gaze = Vector3.Slerp(gaze, target, Ease(28f, dt)).normalized; // a saccade: there in about 0.1 s
        float distance = Mathf.Max(toCamera.magnitude, 0.05f);
        Vector3 point = eyes + gaze * distance;
        Turn(eyeLeft, eyeLeftForward, point);
        Turn(eyeRight, eyeRightForward, point);
    }

    /// Picks where he looks next: the camera (more often while he speaks or listens), or a place nearby (up and
    /// to one side while he thinks); a jump to a new place sometimes comes with a blink.
    void NextGlance(bool canMeet)
    {
        float now = Time.time;
        bool engaged = talkingNow || cueNow == Cue.Listening;
        float share = cueNow == Cue.Thinking && !talkingNow ? 0.1f : engaged ? contactTalking : contactQuiet;
        bool wasLooking = lookingAtCamera;
        Vector2 before = awayAngles;
        lookingAtCamera = canMeet && Random.value < share;
        lookingAround = false;
        if (lookingAtCamera)
        {
            glanceUntil = now + Random.Range(contactHold.x, contactHold.y);
        }
        else
        {
            if (cueNow == Cue.Thinking && !talkingNow)
                awayAngles = new Vector2(Random.Range(0.5f, 1f) * awayRange.x * (Random.value < 0.5f ? -1f : 1f),
                                         Random.Range(0.6f, 1f) * awayRange.y);
            else if (!engaged && Random.value < lookAroundChance)
            {
                // A look around: a bigger turn of the head, held a little longer.
                lookingAround = true;
                awayAngles = new Vector2(Random.Range(0.6f, 1f) * lookAroundRange.x * (Random.value < 0.5f ? -1f : 1f),
                                         Random.Range(-0.3f, 1f) * lookAroundRange.y);
            }
            else
                awayAngles = new Vector2(Random.Range(-awayRange.x, awayRange.x),
                                         Random.Range(-awayRange.y, awayRange.y * 0.5f));
            glanceUntil = now + Random.Range(awayHold.x, awayHold.y) * (lookingAround ? 1.5f : 1f);
        }
        bool bigJump = wasLooking != lookingAtCamera || (before - awayAngles).magnitude > 6f;
        if (bigJump && blinkStart < 0f && Random.value < blinkOnGlance) nextBlink = now;
    }

    static void Turn(Transform eye, Vector3 localForward, Vector3 target)
    {
        Vector3 current = eye.rotation * localForward;
        Vector3 wanted = target - eye.position;
        if (Vector3.Angle(current, wanted) < 0.01f) return;
        eye.rotation = Quaternion.FromToRotation(current, wanted) * eye.rotation;
    }
}
