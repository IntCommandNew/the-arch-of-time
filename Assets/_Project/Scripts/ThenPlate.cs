using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The "Then" half of the Then & Now photo: the academy as a one-colour engraving on paper (docs/Design.md),
/// drawn from its 3D model in a fixed three-quarter view, like a period view of the building.
///
/// Render() copies the placed academy's meshes (with the arch as it stands now; the bust left out) far below the
/// scene, draws them once with EngraveSource into a data texture (tone, distance, direction) with a camera of its
/// own, turns that into ink on paper with EngraveFilter, and removes everything again in the same call. The AR
/// scene's light and camera play no part, so the plate looks the same wherever the photo is taken.
///
/// Setup: on App; EngraveSource.mat and EngraveFilter.mat (Materials/Photo).
/// </summary>
public class ThenPlate : MonoBehaviour
{
    [SerializeField] Material sourceMaterial;
    [SerializeField] Material filterMaterial;

    [Tooltip("The plate's size in pixels.")]
    [SerializeField] Vector2Int size = new Vector2Int(1600, 1000);

    [Tooltip("Where the view comes from, in the academy's own space (-X = the front, Y = up).")]
    [SerializeField] Vector3 viewFrom = new Vector3(-1f, 0.3f, 0.75f);

    [Tooltip("Where the light comes from, in the academy's own space.")]
    [SerializeField] Vector3 lightFrom = new Vector3(-0.9f, 0.8f, -0.35f);

    [Tooltip("Tone of a surface turned away from the light (0 black .. 1 as lit).")]
    [SerializeField, Range(0f, 1f)] float ambient = 0.5f;

    [Tooltip("A surface colour this light or lighter counts as white paper (pale walls drawn by light and shade " +
             "only, as an engraver draws them; dark glass and iron stay dark).")]
    [SerializeField, Range(0.1f, 1f)] float white = 0.7f;

    [Tooltip("Parts of the model left out of the plate (and everything under them), by name.")]
    [SerializeField] string[] leaveOutNames = { "Platform" };

    [Tooltip("The camera's vertical field of view, in degrees (small = little perspective).")]
    [SerializeField] float fieldOfView = 24f;

    [Tooltip("Paper around the building, as a share of the plate (each side).")]
    [SerializeField, Range(0f, 0.3f)] float margin = 0.06f;

    const string ModelShader = "TheArchOfTime/Lit Near Fade";
    readonly List<Bounds> parts = new List<Bounds>(); // each copied part's box, for the framing
    static readonly Vector3 HiddenAt = new Vector3(0f, -2000f, 0f); // far below what the AR camera sees (500 m)

    static readonly int LightDirId = Shader.PropertyToID("_EngraveLightDir");
    static readonly int AmbientId = Shader.PropertyToID("_EngraveAmbient");
    static readonly int WhiteId = Shader.PropertyToID("_EngraveWhite");
    static readonly int NearId = Shader.PropertyToID("_EngraveNear");
    static readonly int FarId = Shader.PropertyToID("_EngraveFar");
    static readonly int PaperId = Shader.PropertyToID("_Paper");
    static readonly int InkId = Shader.PropertyToID("_Ink");

    /// <summary>
    /// Draws the plate of the academy model (leaveOut: a part not drawn, e.g. the bust). Null if there is
    /// nothing to draw. The caller owns the texture.
    /// </summary>
    public Texture2D Render(Transform academy, Transform leaveOut)
    {
        if (academy == null || sourceMaterial == null || filterMaterial == null) return null;

        var copyRoot = new GameObject("Then plate (copy)") { hideFlags = HideFlags.HideAndDontSave };
        copyRoot.transform.position = HiddenAt;
        var engraved = new Dictionary<Material, Material>();
        GameObject cameraObject = null;
        RenderTexture data = null, plate = null;
        var previousActive = RenderTexture.active; // Blit makes its target the active texture
        try
        {
            if (!CopyModel(academy, leaveOut, copyRoot.transform, engraved, out Bounds bounds)) return null;

            cameraObject = new GameObject("Then plate (camera)") { hideFlags = HideFlags.HideAndDontSave };
            var camera = SetUpCamera(cameraObject);
            Frame(camera, bounds, out float near, out float far);

            Shader.SetGlobalVector(LightDirId, lightFrom.normalized);
            Shader.SetGlobalFloat(AmbientId, ambient);
            Shader.SetGlobalFloat(WhiteId, white);
            Shader.SetGlobalFloat(NearId, near);
            Shader.SetGlobalFloat(FarId, far);

            data = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
            {
                antiAliasing = 1,
                filterMode = FilterMode.Point,
            };
            camera.targetTexture = data;
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = data };
            if (RenderPipeline.SupportsRenderRequest(camera, request))
                RenderPipeline.SubmitRenderRequest(camera, request);
            else camera.Render();

            plate = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            filterMaterial.SetColor(PaperId, Palette.Paper);
            filterMaterial.SetColor(InkId, Palette.Ink);
            Graphics.Blit(data, plate, filterMaterial);

            RenderTexture.active = plate;
            var result = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
            result.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
            result.Apply();
            return result;
        }
        finally
        {
            RenderTexture.active = previousActive;
            DestroyNow(copyRoot);
            DestroyNow(cameraObject);
            foreach (var material in engraved.Values) DestroyNow(material);
            if (data != null) data.Release();
            if (plate != null) plate.Release();
            DestroyNow(data);
            DestroyNow(plate);
        }
    }

    /// Copies the model's visible meshes under copyRoot, in the academy's own orientation and at its real size.
    bool CopyModel(Transform academy, Transform leaveOut, Transform copyRoot,
                   Dictionary<Material, Material> engraved, out Bounds bounds)
    {
        bounds = default;
        bool any = false;
        parts.Clear();
        var toAcademy = Matrix4x4.TRS(academy.position, academy.rotation, Vector3.one).inverse;
        var toCopy = Matrix4x4.TRS(HiddenAt, Quaternion.identity, Vector3.one) * toAcademy;
        foreach (var renderer in academy.GetComponentsInChildren<MeshRenderer>())
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
            if (leaveOut != null && renderer.transform.IsChildOf(leaveOut)) continue;
            if (LeftOutByName(renderer.transform, academy)) continue;
            var source = renderer.sharedMaterial;
            if (source == null || source.shader == null || source.shader.name != ModelShader) continue;
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) continue;

            var matrix = toCopy * renderer.localToWorldMatrix;
            var part = new GameObject(renderer.name) { hideFlags = HideFlags.HideAndDontSave };
            part.transform.SetParent(copyRoot, false);
            part.transform.SetPositionAndRotation(matrix.GetPosition(), matrix.rotation);
            part.transform.localScale = matrix.lossyScale;
            part.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
            var copy = part.AddComponent<MeshRenderer>();
            copy.shadowCastingMode = ShadowCastingMode.Off;
            copy.receiveShadows = false;
            copy.lightProbeUsage = LightProbeUsage.Off;
            copy.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++) materials[i] = Engraved(materials[i], engraved);
            copy.sharedMaterials = materials;

            parts.Add(copy.bounds);
            if (any) bounds.Encapsulate(copy.bounds);
            else bounds = copy.bounds;
            any = true;
        }
        return any;
    }

    bool LeftOutByName(Transform part, Transform academy)
    {
        if (leaveOutNames == null) return false;
        for (var t = part; t != null && t != academy; t = t.parent)
            if (System.Array.IndexOf(leaveOutNames, t.name) >= 0) return true;
        return false;
    }

    /// The EngraveSource material for one of the model's materials (its texture and colour).
    Material Engraved(Material source, Dictionary<Material, Material> engraved)
    {
        if (source == null) return sourceMaterial;
        if (engraved.TryGetValue(source, out var material)) return material;
        material = new Material(sourceMaterial) { hideFlags = HideFlags.HideAndDontSave };
        if (source.HasProperty("_BaseMap"))
        {
            material.SetTexture("_BaseMap", source.GetTexture("_BaseMap"));
            material.SetTextureScale("_BaseMap", source.GetTextureScale("_BaseMap"));
            material.SetTextureOffset("_BaseMap", source.GetTextureOffset("_BaseMap"));
        }
        if (source.HasProperty("_BaseColor")) material.SetColor("_BaseColor", source.GetColor("_BaseColor"));
        engraved[source] = material;
        return material;
    }

    Camera SetUpCamera(GameObject cameraObject)
    {
        var camera = cameraObject.AddComponent<Camera>();
        camera.enabled = false; // drawn once, on request
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(1f, 1f, 0.5f, 0.5f); // paper tone, as far as can be, facing the camera
        camera.fieldOfView = fieldOfView;
        camera.aspect = (float)size.x / size.y;
        camera.allowHDR = false;
        camera.allowMSAA = false;
        var data = camera.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = false;
        data.renderShadows = false;
        data.requiresColorTexture = false;
        data.requiresDepthTexture = false;
        data.antialiasing = AntialiasingMode.None;
        return camera;
    }

    /// Points the camera at the model from viewFrom and moves it so the model fills the plate, less the margin.
    void Frame(Camera camera, Bounds bounds, out float near, out float far)
    {
        var direction = viewFrom.sqrMagnitude > 0f ? viewFrom.normalized : new Vector3(-1f, 0.4f, -0.8f).normalized;
        float radius = Mathf.Max(0.001f, bounds.extents.magnitude);
        float distance = radius / Mathf.Sin(0.5f * fieldOfView * Mathf.Deg2Rad);
        Vector3 target = bounds.center;
        // The corners of each part's box: much closer to the model's outline than the corners of one box around all.
        var corners = new List<Vector3>(parts.Count * 8);
        foreach (var part in parts)
            for (int i = 0; i < 8; i++)
                corners.Add(part.center + Vector3.Scale(part.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));

        // A few rounds: centre the model's box on the plate, then move closer or back until it fits.
        float usable = 1f - 2f * margin;
        for (int round = 0; round < 4; round++)
        {
            camera.transform.position = target + direction * distance;
            camera.transform.rotation = Quaternion.LookRotation(-direction, Vector3.up);
            Vector2 min = Vector2.one * float.MaxValue, max = Vector2.one * float.MinValue;
            foreach (var corner in corners)
            {
                Vector3 p = camera.WorldToViewportPoint(corner);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            Vector2 middle = 0.5f * (min + max) - new Vector2(0.5f, 0.5f);
            Vector3 shift = camera.transform.right * middle.x * 2f * distance * Mathf.Tan(0.5f * fieldOfView *
                            Mathf.Deg2Rad) * camera.aspect + camera.transform.up * middle.y * 2f * distance *
                            Mathf.Tan(0.5f * fieldOfView * Mathf.Deg2Rad);
            target += shift;
            float fill = Mathf.Max(max.x - min.x, max.y - min.y);
            distance *= Mathf.Clamp(fill / usable, 0.5f, 2f);
        }
        camera.transform.position = target + direction * distance;
        camera.transform.rotation = Quaternion.LookRotation(-direction, Vector3.up);
        near = Mathf.Max(0.01f, distance - radius * 1.5f);
        far = distance + radius * 1.5f;
        camera.nearClipPlane = near;
        camera.farClipPlane = far;
    }

    // At once, also in Play mode: nothing of the plate may be left for the next frame.
    static void DestroyNow(Object thing)
    {
        if (thing != null) DestroyImmediate(thing);
    }
}
