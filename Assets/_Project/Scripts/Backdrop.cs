using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// In Iasi: a fake ground and sky around the academy, to hide the street and the apartment block that stand on
/// its site today (user, 29 Nov 2026). A box with no lid around the academy, the arch and the bust: a pavement
/// floor and four sky walls. Its shader ("TheArchOfTime/Backdrop") is clear within a few metres of the user (the
/// real street under their feet) and solid beyond; seen from outside, the box fades out towards the edges of the
/// sides the user stands outside of, so the wall on that side never hides the academy. The walls fade out
/// towards their top into the real sky; where they meet the floor the edge stays solid.
///
/// A child of the placed academy model, so it moves and turns with it. Shown only when switched on (off at
/// every launch) and allowed (In Iasi); AppController offers the switch while the academy shows, except during
/// the finale, which keeps whatever was chosen before it.
/// </summary>
public class Backdrop : MonoBehaviour
{
    [SerializeField] PlacementController placement;
    [Tooltip("The pavement floor: TheArchOfTime/Backdrop, Sky 0.")]
    [SerializeField] Material groundMaterial;
    [Tooltip("The sky walls: TheArchOfTime/Backdrop, Sky 1.")]
    [SerializeField] Material skyMaterial;

    [Header("What it encloses, in the academy model's units (scale 1)")]
    [Tooltip("The academy with its base, the arch and the bust: X from the base's front edge (-0.555, past the " +
             "arch) to the back wall's slab (0.357), Z the slab's width (+/-0.307).")]
    [SerializeField] Vector2 contentMinXZ = new Vector2(-0.555f, -0.307f);
    [SerializeField] Vector2 contentMaxXZ = new Vector2(0.357f, 0.307f);
    [Tooltip("Street level (the arch's and the bust's): the floor lies just under it.")]
    [SerializeField] float streetLevel = 0.0147f;
    [Header("Size, in metres")]
    [Tooltip("Floor beyond the enclosed models, on every side.")]
    [SerializeField] float margin = 10f;
    [Tooltip("Height of the walls (the academy is about 15 m tall at its In Iasi size).")]
    [SerializeField] float wallHeight = 45f;
    [Tooltip("The floor lies this far under street level, so the academy's own paving always covers it.")]
    [SerializeField] float floorDrop = 0.02f;

    static readonly int BoxId = Shader.PropertyToID("_Box");
    static readonly int MetresPerUnitId = Shader.PropertyToID("_MetresPerUnit");

    Transform model;
    Transform root;
    MeshRenderer groundRenderer, wallsRenderer;
    Mesh groundMesh, wallsMesh;
    float builtScale = -1f;
    Vector4 box; // the floor: min x, min z, max x, max z, model units
    MaterialPropertyBlock block;

    /// <summary>Switched on by the user (off at every launch).</summary>
    public bool IsOn { get; private set; }

    /// <summary>The mode allows it (In Iasi).</summary>
    public bool Allowed { get; private set; }

    public void SetOn(bool on)
    {
        if (IsOn == on) return;
        IsOn = on;
        Debug.Log($"[Backdrop] {(on ? "on" : "off")}");
    }

    public void SetAllowed(bool allowed) => Allowed = allowed;

    void LateUpdate()
    {
        var current = placement != null ? placement.AcademyModel : null;
        if (current != model) Attach(current);
        if (root == null) return;

        bool show = IsOn && Allowed;
        if (root.gameObject.activeSelf != show) root.gameObject.SetActive(show);
        if (!show) return;

        float scale = model.lossyScale.x;
        if (!Mathf.Approximately(scale, builtScale)) Build(scale);

        block ??= new MaterialPropertyBlock();
        block.SetVector(BoxId, box);
        block.SetFloat(MetresPerUnitId, scale);
        groundRenderer.SetPropertyBlock(block);
        wallsRenderer.SetPropertyBlock(block);
    }

    void Attach(Transform newModel)
    {
        model = newModel;
        root = null; // destroyed with the old model; its meshes are not
        DestroyMeshes();
        builtScale = -1f;
        if (model == null || groundMaterial == null || skyMaterial == null) return;

        var go = new GameObject("Backdrop");
        root = go.transform;
        root.SetParent(model, false);
        groundRenderer = CreatePart("Ground", groundMaterial, out groundMesh);
        wallsRenderer = CreatePart("Sky", skyMaterial, out wallsMesh);
        go.SetActive(false);
    }

    MeshRenderer CreatePart(string name, Material material, out Mesh mesh)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        mesh = new Mesh { name = "Backdrop " + name };
        mesh.MarkDynamic();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.lightProbeUsage = LightProbeUsage.BlendProbes; // the scene's ambient probe (SceneLighting)
        r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        return r;
    }

    /// The floor and the walls in the model's units, for the model's current size in metres.
    void Build(float scale)
    {
        builtScale = scale;
        float m = margin / scale, h = wallHeight / scale;
        float x0 = contentMinXZ.x - m, x1 = contentMaxXZ.x + m;
        float z0 = contentMinXZ.y - m, z1 = contentMaxXZ.y + m;
        float y = streetLevel - floorDrop / scale;
        box = new Vector4(x0, z0, x1, z1);

        var a = new Vector3(x0, y, z0);
        var b = new Vector3(x1, y, z0);
        var c = new Vector3(x1, y, z1);
        var d = new Vector3(x0, y, z1);

        groundMesh.Clear();
        groundMesh.vertices = new[] { a, b, c, d };
        groundMesh.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
        groundMesh.uv = new Vector2[4];
        groundMesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
        groundMesh.RecalculateBounds();

        // Four walls standing on the floor's edges: uv.y 0 at the floor .. 1 at the top (the shader's fade).
        var corners = new[] { a, b, c, d };
        var vertices = new Vector3[16];
        var normals = new Vector3[16];
        var uv = new Vector2[16];
        var triangles = new int[24];
        var up = Vector3.up * h;
        for (int i = 0; i < 4; i++)
        {
            var p = corners[i];
            var q = corners[(i + 1) % 4];
            int v = i * 4;
            vertices[v] = p;
            vertices[v + 1] = q;
            vertices[v + 2] = q + up;
            vertices[v + 3] = p + up;
            var inward = Vector3.Cross(Vector3.up, q - p).normalized;
            for (int k = 0; k < 4; k++) normals[v + k] = inward;
            uv[v] = new Vector2(0f, 0f);
            uv[v + 1] = new Vector2(1f, 0f);
            uv[v + 2] = new Vector2(1f, 1f);
            uv[v + 3] = new Vector2(0f, 1f);
            int t = i * 6;
            triangles[t] = v;
            triangles[t + 1] = v + 2;
            triangles[t + 2] = v + 1;
            triangles[t + 3] = v;
            triangles[t + 4] = v + 3;
            triangles[t + 5] = v + 2;
        }
        wallsMesh.Clear();
        wallsMesh.vertices = vertices;
        wallsMesh.normals = normals;
        wallsMesh.uv = uv;
        wallsMesh.triangles = triangles;
        wallsMesh.RecalculateBounds();
        Debug.Log($"[Backdrop] Built for x{scale:0.#}: {(x1 - x0) * scale:0} x {(z1 - z0) * scale:0} m, " +
                  $"walls {wallHeight:0} m.");
    }

    void OnDestroy() => DestroyMeshes();

    void DestroyMeshes()
    {
        if (groundMesh != null) Destroy(groundMesh);
        if (wallsMesh != null) Destroy(wallsMesh);
        groundMesh = null;
        wallsMesh = null;
    }
}
