using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor tool: makes the In Iasi backdrop's assets (Backdrop.cs): the pavement texture (a 4 m tile of 50 cm
/// grey concrete slabs, each a little lighter or darker, with fine grain and darker joints; it repeats without a
/// seam) and the two materials on "TheArchOfTime/Backdrop" (pavement, sky). An existing material keeps its
/// values; only the texture is made again.
///
/// Menu: Tools > The Arch of Time > Make backdrop assets.
/// </summary>
public static class BackdropBaker
{
    const string Folder = "Assets/_Project/Materials/Backdrop";
    public const string TexturePath = Folder + "/pavement.png";
    public const string GroundPath = Folder + "/BackdropGround.mat";
    public const string SkyPath = Folder + "/BackdropSky.mat";
    const string ShaderName = "TheArchOfTime/Backdrop";

    const int Size = 512;           // pixels per tile
    const int Slabs = 8;            // slabs per tile side (4 m tile -> 50 cm slabs)
    const int Joint = 2;            // joint width, pixels (about 1.5 cm)
    const float Base = 0.50f;       // sRGB grey of the concrete
    const float SlabTone = 0.035f;  // each slab: +/- this
    const float Grain = 0.03f;      // per pixel: +/- this
    const float Mottle = 0.04f;     // soft stains: +/- this
    const float JointDark = 0.72f;  // joints: this share of the slab's brightness

    [MenuItem("Tools/The Arch of Time/Make backdrop assets")]
    static void MakeFromMenu() => Debug.Log("[BackdropBaker] " + Make());

    public static string Make()
    {
        var shader = Shader.Find(ShaderName);
        if (shader == null) return "Shader " + ShaderName + " not found.";
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project/Materials", "Backdrop");

        File.WriteAllBytes(TexturePath, MakePavement().EncodeToPNG());
        AssetDatabase.ImportAsset(TexturePath, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.mipmapEnabled = true;
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 4; // seen at a grazing angle
        importer.sRGBTexture = true;
        importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
        {
            name = "Android",
            overridden = true,
            maxTextureSize = Size,
            format = TextureImporterFormat.ASTC_6x6,
        });
        importer.SaveAndReimport();
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);

        var ground = LoadOrCreate(GroundPath, shader);
        ground.SetFloat("_Sky", 0f);
        ground.SetTexture("_BaseMap", texture);
        var sky = LoadOrCreate(SkyPath, shader);
        sky.SetFloat("_Sky", 1f);
        EditorUtility.SetDirty(ground);
        EditorUtility.SetDirty(sky);
        AssetDatabase.SaveAssets();
        return $"{TexturePath} ({Size} px, {Slabs} x {Slabs} slabs), {GroundPath}, {SkyPath}";
    }

    static Material LoadOrCreate(string path, Shader shader)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static Texture2D MakePavement()
    {
        var random = new System.Random(1835);
        int slab = Size / Slabs;
        var slabTone = new float[Slabs * Slabs];
        for (int i = 0; i < slabTone.Length; i++) slabTone[i] = ((float)random.NextDouble() * 2f - 1f) * SlabTone;

        // Soft stains: a coarse random lattice, wrapped so the tile repeats, smoothly interpolated.
        const int Lattice = 16;
        var mottle = new float[Lattice * Lattice];
        for (int i = 0; i < mottle.Length; i++) mottle[i] = (float)random.NextDouble() * 2f - 1f;

        var pixels = new Color32[Size * Size];
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                int sx = x / slab, sy = y / slab;
                int lx = x % slab, ly = y % slab;
                bool joint = lx < Joint || ly < Joint;
                float v = Base + slabTone[sy * Slabs + sx];
                v += Lattice2(mottle, Lattice, x * (float)Lattice / Size, y * (float)Lattice / Size) * Mottle;
                v += ((float)random.NextDouble() * 2f - 1f) * Grain;
                if (joint) v *= JointDark;
                byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);
                byte bl = (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f) + 2, 0, 255); // a hint cooler
                pixels[y * Size + x] = new Color32(g, g, bl, 255);
            }
        }
        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }

    static float Lattice2(float[] lattice, int n, float x, float y)
    {
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        float fx = x - x0, fy = y - y0;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        float At(int i, int j) => lattice[((j % n + n) % n) * n + ((i % n + n) % n)];
        float top = Mathf.Lerp(At(x0, y0), At(x0 + 1, y0), fx);
        float bottom = Mathf.Lerp(At(x0, y0 + 1), At(x0 + 1, y0 + 1), fx);
        return Mathf.Lerp(top, bottom, fy);
    }
}
