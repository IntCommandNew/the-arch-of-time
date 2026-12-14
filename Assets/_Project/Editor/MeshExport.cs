using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor helper (14 Dec 2026): writes a mesh as JSON (vertices, normals, uv, triangles per submesh with the
/// material names), in the mesh's own coordinates, so a Blender script can rebuild it exactly (the academy's
/// longer base moved into academy.fbx). Also lists a model's meshes, for comparing two imports of a model.
/// </summary>
public static class MeshExport
{
    /// <summary>The mesh of a child (by name) of a model or prefab, or a mesh asset (child null).</summary>
    public static string Write(string assetPath, string child, string jsonPath)
    {
        Mesh mesh;
        Material[] materials = null;
        if (string.IsNullOrEmpty(child))
        {
            mesh = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
        }
        else
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            var part = root != null ? Find(root.transform, child) : null;
            if (part == null) return "no " + child + " in " + assetPath;
            mesh = part.GetComponent<MeshFilter>()?.sharedMesh;
            materials = part.GetComponent<MeshRenderer>()?.sharedMaterials;
        }
        if (mesh == null) return "no mesh";

        var c = CultureInfo.InvariantCulture;
        var sb = new StringBuilder("{\"name\":\"" + mesh.name + "\",\"v\":[");
        var v = mesh.vertices;
        var n = mesh.normals;
        var uv = mesh.uv;
        for (int i = 0; i < v.Length; i++)
            sb.Append(i > 0 ? "," : "").AppendFormat(c, "[{0},{1},{2}]", v[i].x, v[i].y, v[i].z);
        sb.Append("],\"n\":[");
        for (int i = 0; i < n.Length; i++)
            sb.Append(i > 0 ? "," : "").AppendFormat(c, "[{0},{1},{2}]", n[i].x, n[i].y, n[i].z);
        sb.Append("],\"uv\":[");
        for (int i = 0; i < uv.Length; i++)
            sb.Append(i > 0 ? "," : "").AppendFormat(c, "[{0},{1}]", uv[i].x, uv[i].y);
        sb.Append("],\"sub\":[");
        for (int s = 0; s < mesh.subMeshCount; s++)
        {
            bool named = materials != null && s < materials.Length && materials[s] != null;
            string material = named ? materials[s].name : "";
            sb.Append(s > 0 ? "," : "").Append("{\"material\":\"" + material + "\",\"t\":[");
            var t = mesh.GetTriangles(s);
            for (int i = 0; i < t.Length; i++) sb.Append(i > 0 ? "," : "").Append(t[i]);
            sb.Append("]}");
        }
        sb.Append("]}");
        File.WriteAllText(jsonPath, sb.ToString());
        return $"{mesh.name}: {v.Length} vertices, {mesh.subMeshCount} submeshes, bounds {mesh.bounds}";
    }

    /// <summary>One line per mesh of a model: path, vertices, triangles, bounds, materials, transform.</summary>
    public static string Summary(string assetPath)
    {
        var root = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (root == null) return "no model at " + assetPath;
        var sb = new StringBuilder();
        foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            var mesh = filter.sharedMesh;
            var renderer = filter.GetComponent<MeshRenderer>();
            var names = new StringBuilder();
            if (renderer != null)
                foreach (var m in renderer.sharedMaterials) names.Append(m != null ? m.name : "-").Append(' ');
            var t = filter.transform;
            sb.AppendLine($"{t.name}: {mesh?.vertexCount} v, {(mesh != null ? mesh.triangles.Length / 3 : 0)} t, " +
                          $"bounds {mesh?.bounds}, materials {names}, pos {t.localPosition:F4} rot " +
                          $"{t.localEulerAngles:F1} scale {t.localScale:F4}");
        }
        return sb.ToString();
    }

    static Transform Find(Transform t, string name)
    {
        if (t.name == name) return t;
        foreach (Transform c in t)
        {
            var found = Find(c, name);
            if (found != null) return found;
        }
        return null;
    }
}
