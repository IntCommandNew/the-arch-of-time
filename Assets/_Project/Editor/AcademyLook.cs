using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor tool (14 Dec 2026, the author's request: the academy looked "fake" next to the marble bust): remakes the
/// academy's colour textures from the originals and gives them normal maps, so they catch the light like the bust.
///   - Roof (building.jpg, the red parts): a washed-out brown, about half as saturated, its square patches levelled.
///   - Grass (ground.jpg): a muted olive with darker and lighter patches. The gravel stays as it is.
///   - Street and base (ground.jpg, base.jpg, the even grey): worn stone setts at their real size at life size (x35),
///     each stone its own tone, dark joints, fine grain and a few stains; the baked contact shadows are kept.
///   - Normal maps (*_normal.png) for building, facade, facade_sill, ground and base, from the new textures' brightness
///     (the setts' joints become grooves), set on their materials; the author's smoothness values are not touched.
/// The originals stay in .claude/work/academy-textures/original (and in git); run again after changing a setting.
/// Tools > The Arch of Time > Academy: remake the textures. Each jpg keeps its .meta (GUID, import settings).
/// </summary>
public static class AcademyLook
{
    const string Originals = ".claude/work/academy-textures/original";
    const string TextureFolder = "Assets/_Project/Models/Academy/Textures";
    const string MaterialFolder = "Assets/_Project/Models/Academy/Materials";
    const string PrefabPath = "Assets/_Project/Prefabs/academy.prefab";
    const int JpegQuality = 95;

    // The long base's top has one UV map (Blender, 14 Dec 2026): the original base.jpg's 4096 rows, then new rows
    // for the 0.198 m added at the front (it had mirrored copies of a thin strip, which showed as seams).
    const int BaseRows = 5233;
    const int BaseSampleRows = 200; // the plain paving at the original's front edge, copied into the new rows

    // The setts: real size (metres) at life size, which is 35 times the model's size at scale 1.
    const float LifeScale = 35f;
    const float SettWidth = 0.14f;   // across a row
    const float SettLength = 0.22f;  // along a row

    static readonly string[] WithNormals = { "building", "facade", "facade_sill", "ground", "base" };
    static readonly float[] NormalStrength = { 2.5f, 2.5f, 2.5f, 3f, 3f };

    [MenuItem("Tools/The Arch of Time/Academy: remake the textures")]
    public static void RemakeFromMenu() => Debug.Log("[AcademyLook] " + Remake());

    /// <summary>Remakes the textures and normal maps; returns what was done (one line per texture).</summary>
    public static string Remake()
    {
        var log = new System.Text.StringBuilder();
        try
        {
            float groundDensity = PixelsPerMetre("ground", 3520, 4096);
            float baseDensity = PixelsPerMetre("base", 3520, BaseRows);
            log.AppendLine($"Density: ground {groundDensity:0} px/m, base {baseDensity:0} px/m (model units).");

            var building = Load("building");
            log.AppendLine("building: roof " + Roof(building));
            Save(building, "building");

            var ground = Load("ground");
            log.AppendLine("ground: grass " + Grass(ground) + ", street " + Paving(ground, groundDensity, 11));
            Save(ground, "ground");

            var slab = Load("base");
            log.AppendLine("base: front " + LengthenBase(slab) + ", street " + Paving(slab, baseDensity, 23));
            Save(slab, "base");

            AssetDatabase.Refresh();
            for (int i = 0; i < WithNormals.Length; i++)
            {
                var image = WithNormals[i] == "building" ? building : WithNormals[i] == "ground" ? ground
                    : WithNormals[i] == "base" ? slab : Load(WithNormals[i]);
                log.AppendLine(WithNormals[i] + ": " + MakeNormalMap(image, WithNormals[i], NormalStrength[i]));
            }
            AssetDatabase.SaveAssets();
        }
        catch (Exception e)
        {
            log.AppendLine("FAILED: " + e.Message);
            Debug.LogException(e);
        }
        return log.ToString();
    }

    // Images

    class Image
    {
        public int width, height;
        public float[] r, g, b; // linear 0..1 values of the sRGB file (no gamma change: all edits are relative)
    }

    static Image Load(string name)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGB24, false);
        texture.LoadImage(File.ReadAllBytes(Path.Combine(Originals, name + ".jpg")));
        var pixels = texture.GetPixels32();
        var image = new Image { width = texture.width, height = texture.height };
        int n = pixels.Length;
        image.r = new float[n];
        image.g = new float[n];
        image.b = new float[n];
        for (int i = 0; i < n; i++)
        {
            image.r[i] = pixels[i].r / 255f;
            image.g[i] = pixels[i].g / 255f;
            image.b[i] = pixels[i].b / 255f;
        }
        UnityEngine.Object.DestroyImmediate(texture);
        return image;
    }

    static void Save(Image image, string name)
    {
        var texture = new Texture2D(image.width, image.height, TextureFormat.RGB24, false);
        var pixels = new Color32[image.r.Length];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color32(Byte(image.r[i]), Byte(image.g[i]), Byte(image.b[i]), 255);
        texture.SetPixels32(pixels);
        File.WriteAllBytes(Path.Combine(TextureFolder, name + ".jpg"), texture.EncodeToJPG(JpegQuality));
        UnityEngine.Object.DestroyImmediate(texture);
    }

    static byte Byte(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);

    static float Luma(float r, float g, float b) => 0.2126f * r + 0.7152f * g + 0.0722f * b;

    // Roof

    /// The red parts: brown, half as saturated, their square patches softened, with gentle weathering.
    static string Roof(Image image)
    {
        int n = image.r.Length;
        var mask = new float[n];
        var luma = new float[n];
        double sum = 0, weight = 0;
        for (int i = 0; i < n; i++)
        {
            Color.RGBToHSV(new Color(image.r[i], image.g[i], image.b[i]), out float h, out float s, out float v);
            float red = h < 0.07f ? 1f : h > 0.93f ? 1f : h < 0.1f ? (0.1f - h) / 0.03f : 0f;
            mask[i] = red * Mathf.InverseLerp(0.16f, 0.26f, s) * Mathf.InverseLerp(0.12f, 0.2f, v);
            luma[i] = Luma(image.r[i], image.g[i], image.b[i]);
            sum += luma[i] * mask[i];
            weight += mask[i];
        }
        if (weight < 1) return "none found";
        float mean = (float)(sum / weight);
        // The patches have sharp edges: keep only the roof's fine detail (a small blur's difference) around its mean,
        // so the patches go and the tiles' grain stays.
        var low = MaskedBlur(luma, mask, image.width, image.height, image.width / 400);
        // A washed-out brown, normalised to a luminance of 1.
        var brown = new Vector3(0.60f, 0.52f, 0.45f);
        brown /= Luma(brown.x, brown.y, brown.z);
        for (int i = 0; i < n; i++)
        {
            if (mask[i] <= 0f) continue;
            int x = i % image.width, y = i / image.width;
            float l = (luma[i] - low[i]) * 0.9f + Mathf.Lerp(low[i], mean, 0.9f);
            l *= 1.06f * (1f + 0.07f * Fractal(x, y, 0.004f, 3, 5));
            // Keep a little of the original colour, for the tiles' own variation.
            float keep = 0.25f;
            float nr = l * brown.x, ng = l * brown.y, nb = l * brown.z;
            float m = mask[i];
            image.r[i] = Mathf.Lerp(image.r[i], Mathf.Lerp(nr, image.r[i] * l / luma[i], keep), m);
            image.g[i] = Mathf.Lerp(image.g[i], Mathf.Lerp(ng, image.g[i] * l / luma[i], keep), m);
            image.b[i] = Mathf.Lerp(image.b[i], Mathf.Lerp(nb, image.b[i] * l / luma[i], keep), m);
        }
        return $"{weight / n:P0} of the texture, mean brightness {mean:0.00}";
    }

    // Grass

    /// Muted olive, a little darker, with patches of darker and lighter grass.
    static string Grass(Image image)
    {
        int n = image.r.Length, count = 0;
        for (int i = 0; i < n; i++)
        {
            Color.RGBToHSV(new Color(image.r[i], image.g[i], image.b[i]), out float h, out float s, out float v);
            float m = Mathf.InverseLerp(0.13f, 0.18f, h) * Mathf.InverseLerp(0.5f, 0.42f, h) *
                      Mathf.InverseLerp(0.15f, 0.25f, s);
            if (m <= 0f) continue;
            count++;
            int x = i % image.width, y = i / image.width;
            float patches = Fractal(x, y, 0.0035f, 3, 7);
            float h2 = h - 0.03f;                             // towards yellow-olive
            float s2 = s * (0.62f + 0.08f * patches);
            float v2 = v * 0.9f * (1f + 0.13f * patches) * (1f + 0.04f * Fractal(x, y, 0.06f, 2, 9));
            var c = Color.HSVToRGB(Mathf.Repeat(h2, 1f), Mathf.Clamp01(s2), Mathf.Clamp01(v2));
            image.r[i] = Mathf.Lerp(image.r[i], c.r, m);
            image.g[i] = Mathf.Lerp(image.g[i], c.g, m);
            image.b[i] = Mathf.Lerp(image.b[i], c.b, m);
        }
        return $"{(float)count / n:P0} of the texture";
    }

    // Street

    /// Adds the base's front rows (above the original's, v up): each column gets the mean colour of the original's
    /// last plain rows, so the setts drawn next run on without a break.
    static string LengthenBase(Image image)
    {
        int w = image.width, h = image.height;
        if (h >= BaseRows) return "already " + h + " rows";
        int last = h - 1 - (int)(0.001f * h) - 1; // inside the 0.001 margin at the original's edge
        float spread = 0f;
        var mean = new Vector3[w];
        for (int x = 0; x < w; x++)
        {
            Vector3 sum = Vector3.zero;
            for (int y = last - BaseSampleRows + 1; y <= last; y++)
            {
                int i = y * w + x;
                sum += new Vector3(image.r[i], image.g[i], image.b[i]);
            }
            mean[x] = sum / BaseSampleRows;
        }
        for (int x = 0; x < w; x++)
            for (int y = last - BaseSampleRows + 1; y <= last; y++)
            {
                int i = y * w + x;
                spread = Mathf.Max(spread, Mathf.Abs(Luma(image.r[i], image.g[i], image.b[i]) -
                                                     Luma(mean[x].x, mean[x].y, mean[x].z)));
            }

        var r = new float[w * BaseRows];
        var g = new float[w * BaseRows];
        var b = new float[w * BaseRows];
        Array.Copy(image.r, r, image.r.Length);
        Array.Copy(image.g, g, image.g.Length);
        Array.Copy(image.b, b, image.b.Length);
        for (int y = last + 1; y < BaseRows; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                r[i] = mean[x].x;
                g[i] = mean[x].y;
                b[i] = mean[x].z;
            }
        image.r = r;
        image.g = g;
        image.b = b;
        image.height = BaseRows;
        return $"{h} -> {BaseRows} rows (sampled rows' largest step from their mean {spread:0.000})";
    }

    /// The even grey becomes worn stone setts; its darker baked contact shadows and outlines are kept.
    static string Paving(Image image, float pixelsPerMetre, int seed)
    {
        int n = image.r.Length, w = image.width;
        var mask = new float[n];
        double sum = 0, weight = 0;
        for (int i = 0; i < n; i++)
        {
            Color.RGBToHSV(new Color(image.r[i], image.g[i], image.b[i]), out _, out float s, out float v);
            mask[i] = Mathf.InverseLerp(0.12f, 0.07f, s) * Mathf.InverseLerp(0.1f, 0.16f, v) *
                      Mathf.InverseLerp(0.45f, 0.4f, v);
            float l = Luma(image.r[i], image.g[i], image.b[i]);
            sum += l * mask[i];
            weight += mask[i];
        }
        if (weight < 1) return "none found";
        float mean = (float)(sum / weight);

        // The setts' size in pixels (rows run along the texture's width).
        float rowHeight = Mathf.Max(4f, SettWidth / LifeScale * pixelsPerMetre);
        float stoneLength = Mathf.Max(6f, SettLength / LifeScale * pixelsPerMetre);
        float joint = Mathf.Max(1f, rowHeight * 0.1f);
        var stone = new Vector3(0.36f, 0.345f, 0.325f); // a warm, worn grey
        for (int i = 0; i < n; i++)
        {
            float m = mask[i];
            if (m <= 0f) continue;
            int x = i % w, y = i / w;
            float l = Luma(image.r[i], image.g[i], image.b[i]);
            float shade = Mathf.Clamp(l / mean, 0.45f, 1.15f); // baked contact shadow / outline

            int row = Mathf.FloorToInt(y / rowHeight);
            float inRowY = y - row * rowHeight;
            float shift = Hash(row, seed) * stoneLength;
            float along = x + shift;
            int index = Mathf.FloorToInt(along / stoneLength);
            float start = index * stoneLength + (Hash(index, row + seed * 7) - 0.5f) * 0.3f * stoneLength;
            if (along < start)
            {
                index--;
                start = index * stoneLength + (Hash(index, row + seed * 7) - 0.5f) * 0.3f * stoneLength;
            }
            float end = (index + 1) * stoneLength + (Hash(index + 1, row + seed * 7) - 0.5f) * 0.3f * stoneLength;
            float edge = Mathf.Min(Mathf.Min(inRowY, rowHeight - inRowY), Mathf.Min(along - start, end - along));

            float tone = 1f + 0.1f * (Hash(index * 31 + 7, row * 17 + seed) * 2f - 1f);
            if (Hash(index * 13, row * 29 + seed) > 0.93f) tone *= 0.82f;  // a few dark stones
            float worn = Mathf.Clamp01(edge / (joint * 2.5f));            // rounded, worn edges
            float joints = edge < joint ? 0.55f : Mathf.Lerp(0.8f, 1f, worn);
            float grain = 1f + 0.05f * Fractal(x, y, 0.35f, 2, seed + 3);
            float stains = 1f + 0.07f * Fractal(x, y, 0.003f, 3, seed + 5);
            float f = shade * tone * joints * grain * stains;
            image.r[i] = Mathf.Lerp(image.r[i], stone.x * f, m);
            image.g[i] = Mathf.Lerp(image.g[i], stone.y * f, m);
            image.b[i] = Mathf.Lerp(image.b[i], stone.z * f, m);
        }
        return $"{weight / n:P0} of the texture, setts {stoneLength:0} x {rowHeight:0} px";
    }

    // Normal maps

    /// A tangent-space normal map from the image's brightness (darker = lower), saved as name_normal.png and set on
    /// the material of that name.
    static string MakeNormalMap(Image image, string name, float strength)
    {
        int w = image.width, h = image.height, n = w * h;
        var height = new float[n];
        for (int i = 0; i < n; i++) height[i] = Luma(image.r[i], image.g[i], image.b[i]);
        height = Blur(height, w, h, 1);
        var pixels = new Color32[n];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // Sobel; rows go up the texture (v), as Texture2D stores them.
                float tl = At(height, w, h, x - 1, y + 1), t = At(height, w, h, x, y + 1);
                float tr = At(height, w, h, x + 1, y + 1), l = At(height, w, h, x - 1, y);
                float r = At(height, w, h, x + 1, y), bl = At(height, w, h, x - 1, y - 1);
                float b = At(height, w, h, x, y - 1), br = At(height, w, h, x + 1, y - 1);
                float dx = (tr + 2f * r + br) - (tl + 2f * l + bl);
                float dy = (tl + 2f * t + tr) - (bl + 2f * b + br);
                var normal = new Vector3(-dx * strength, -dy * strength, 1f).normalized;
                pixels[y * w + x] = new Color32(Byte(normal.x * 0.5f + 0.5f), Byte(normal.y * 0.5f + 0.5f),
                    Byte(normal.z * 0.5f + 0.5f), 255);
            }
        }
        // Half size, like the bust's normal maps (2048): the relief is fine, and memory and the APK stay small.
        if (w > MaxNormalSize)
        {
            pixels = Halve(pixels, w, h);
            w /= 2;
            h /= 2;
        }
        var texture = new Texture2D(w, h, TextureFormat.RGB24, false, true);
        texture.SetPixels32(pixels);
        string path = $"{TextureFolder}/{name}_normal.png";
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        var colourImporter = (TextureImporter)AssetImporter.GetAtPath($"{TextureFolder}/{name}.jpg");
        if (importer != null)
        {
            importer.textureType = TextureImporterType.NormalMap;
            importer.sRGBTexture = false;
            importer.maxTextureSize = MaxNormalSize;
            var android = colourImporter != null ? colourImporter.GetPlatformTextureSettings("Android") : null;
            if (android != null && android.overridden)
            {
                var settings = importer.GetPlatformTextureSettings("Android");
                settings.overridden = true;
                settings.maxTextureSize = MaxNormalSize;
                settings.format = android.format;
                importer.SetPlatformTextureSettings(settings);
            }
            importer.SaveAndReimport();
        }

        var material = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialFolder}/{name}.mat");
        var map = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (material == null || map == null) return "normal map made, but no material / texture to set";
        material.SetTexture("_BumpMap", map);
        material.SetFloat("_BumpScale", 1f);
        material.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(material);
        return $"normal map {w} x {h}, strength {strength}, set on {name}.mat";
    }

    const int MaxNormalSize = 2048;

    /// Averages each 2 x 2 block of normals (renormalised).
    static Color32[] Halve(Color32[] pixels, int w, int h)
    {
        int hw = w / 2, hh = h / 2;
        var result = new Color32[hw * hh];
        for (int y = 0; y < hh; y++)
        {
            for (int x = 0; x < hw; x++)
            {
                var sum = Vector3.zero;
                for (int k = 0; k < 4; k++)
                {
                    var c = pixels[(y * 2 + k / 2) * w + x * 2 + k % 2];
                    sum += new Vector3(c.r / 127.5f - 1f, c.g / 127.5f - 1f, c.b / 127.5f - 1f);
                }
                var n = sum.normalized;
                result[y * hw + x] = new Color32(Byte(n.x * 0.5f + 0.5f), Byte(n.y * 0.5f + 0.5f),
                    Byte(n.z * 0.5f + 0.5f), 255);
            }
        }
        return result;
    }

    static float At(float[] a, int w, int h, int x, int y) =>
        a[Mathf.Clamp(y, 0, h - 1) * w + Mathf.Clamp(x, 0, w - 1)];

    // Blurs and noise

    /// A box blur (radius in pixels), two passes for a softer result.
    static float[] Blur(float[] source, int w, int h, int radius)
    {
        var a = BoxPass(source, w, h, radius, true);
        a = BoxPass(a, w, h, radius, false);
        return a;
    }

    /// The mean of the masked pixels around each pixel (the mask's weights), to separate a region's low frequencies.
    static float[] MaskedBlur(float[] values, float[] mask, int w, int h, int radius)
    {
        var weighted = new float[values.Length];
        for (int i = 0; i < values.Length; i++) weighted[i] = values[i] * mask[i];
        var top = Blur(Blur(weighted, w, h, radius), w, h, radius);
        var bottom = Blur(Blur(mask, w, h, radius), w, h, radius);
        for (int i = 0; i < top.Length; i++) top[i] = bottom[i] > 1e-4f ? top[i] / bottom[i] : values[i];
        return top;
    }

    static float[] BoxPass(float[] source, int w, int h, int radius, bool horizontal)
    {
        var result = new float[source.Length];
        int lines = horizontal ? h : w, length = horizontal ? w : h;
        float scale = 1f / (2 * radius + 1);
        for (int line = 0; line < lines; line++)
        {
            float acc = 0f;
            for (int k = -radius; k <= radius; k++) acc += source[Index(line, Mathf.Clamp(k, 0, length - 1))];
            for (int p = 0; p < length; p++)
            {
                result[Index(line, p)] = acc * scale;
                acc += source[Index(line, Mathf.Min(p + radius + 1, length - 1))];
                acc -= source[Index(line, Mathf.Max(p - radius, 0))];
            }
        }
        return result;

        int Index(int line, int p) => horizontal ? line * w + p : p * w + line;
    }

    /// Fractal value noise in -1..1 (frequency in cycles per pixel).
    static float Fractal(float x, float y, float frequency, int octaves, int seed)
    {
        float total = 0f, amplitude = 1f, norm = 0f;
        for (int o = 0; o < octaves; o++)
        {
            total += amplitude * (Value(x * frequency, y * frequency, seed + o * 101) * 2f - 1f);
            norm += amplitude;
            amplitude *= 0.5f;
            frequency *= 2f;
        }
        return total / norm;
    }

    static float Value(float x, float y, int seed)
    {
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
        float fx = x - xi, fy = y - yi;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        float a = Hash(xi, yi + seed * 7919), b = Hash(xi + 1, yi + seed * 7919);
        float c = Hash(xi, yi + 1 + seed * 7919), d = Hash(xi + 1, yi + 1 + seed * 7919);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
    }

    /// A repeatable pseudo-random number in 0..1 for two integers.
    static float Hash(int x, int y)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777215f;
        }
    }

    // Texel density

    /// Texture pixels per metre (model units at scale 1) on the academy's parts that use the material.
    static float PixelsPerMetre(string material, int textureWidth, int textureHeight)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null) throw new Exception("no prefab at " + PrefabPath);
        double world = 0, uv = 0;
        foreach (var renderer in prefab.GetComponentsInChildren<MeshRenderer>(true))
        {
            var filter = renderer.GetComponent<MeshFilter>();
            var mesh = filter != null ? filter.sharedMesh : null;
            if (mesh == null) continue;
            var materials = renderer.sharedMaterials;
            var toRoot = prefab.transform.worldToLocalMatrix * renderer.transform.localToWorldMatrix;
            var vertices = mesh.vertices;
            var uvs = mesh.uv;
            if (uvs.Length != vertices.Length) continue;
            for (int s = 0; s < mesh.subMeshCount && s < materials.Length; s++)
            {
                if (materials[s] == null || materials[s].name != material) continue;
                var triangles = mesh.GetTriangles(s);
                for (int t = 0; t < triangles.Length; t += 3)
                {
                    Vector3 a = toRoot.MultiplyPoint3x4(vertices[triangles[t]]);
                    Vector3 b = toRoot.MultiplyPoint3x4(vertices[triangles[t + 1]]);
                    Vector3 c = toRoot.MultiplyPoint3x4(vertices[triangles[t + 2]]);
                    world += Vector3.Cross(b - a, c - a).magnitude * 0.5;
                    Vector2 ua = uvs[triangles[t]], ub = uvs[triangles[t + 1]], uc = uvs[triangles[t + 2]];
                    uv += Mathf.Abs((ub.x - ua.x) * (uc.y - ua.y) - (uc.x - ua.x) * (ub.y - ua.y)) * 0.5;
                }
            }
        }
        if (world <= 0) throw new Exception("no faces with the material " + material);
        return (float)Math.Sqrt(uv * textureWidth * textureHeight / world);
    }
}
