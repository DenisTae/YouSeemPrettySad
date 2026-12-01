using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Fusiona los objetos estáticos de un tramo (edificios, farolas, rayas...) en pocas mallas por material
/// para bajar cientos de draw calls y que el nivel corra fluido.
/// </summary>
public static class YSPSCombine
{
    static string Key(Material m)
    {
        if (m == null) return "null";
        string k = m.shader != null ? m.shader.name : "?"; k += "|" + m.renderQueue;
        if (m.HasProperty("_BaseColor")) k += "|" + m.GetColor("_BaseColor").ToString("F3");
        else if (m.HasProperty("_Color")) k += "|" + m.GetColor("_Color").ToString("F3");
        var t = m.mainTexture; k += "|" + (t != null ? t.GetHashCode().ToString() : "0") + "|" + m.mainTextureScale.x.ToString("F2") + "," + m.mainTextureScale.y.ToString("F2") + "," + m.mainTextureOffset.x.ToString("F2");
        if (m.HasProperty("_EmissionColor")) k += "|" + m.GetColor("_EmissionColor").ToString("F3");
        if (m.HasProperty("_Smoothness")) k += "|" + m.GetFloat("_Smoothness").ToString("F2");
        if (m.HasProperty("_Metallic")) k += "|" + m.GetFloat("_Metallic").ToString("F2");
        if (m.HasProperty("_Surface")) k += "|" + m.GetFloat("_Surface").ToString("F0");
        return k;
    }

    /// <summary>Combina todo lo que sea MeshFilter+MeshRenderer simple debajo de root (sin scripts propios ni TextMesh).</summary>
    public static void Chunk(Transform root)
    {
        var filters = root.GetComponentsInChildren<MeshFilter>(false);
        var groups = new Dictionary<string, List<MeshFilter>>(); var mats = new Dictionary<string, Material>(); var rends = new Dictionary<string, MeshRenderer>();
        var used = new List<MeshFilter>();
        foreach (var mf in filters)
        {
            if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) continue;
            var mr = mf.GetComponent<MeshRenderer>(); if (mr == null || !mr.enabled || mr.sharedMaterials.Length != 1 || mr.sharedMaterial == null) continue;
            if (mf.sharedMesh.name == "isla" || mf.sharedMesh.name == "columna" || mf.sharedMesh.name == "torre") continue;   // tornos: al fusionarlos salían caras negras
            if (mf.GetComponent<TextMesh>() != null || mf.GetComponent<MonoBehaviour>() != null || mf.GetComponent<ParticleSystem>() != null) continue;
            string k = Key(mr.sharedMaterial);
            if (!groups.TryGetValue(k, out var l)) { l = new List<MeshFilter>(); groups[k] = l; mats[k] = mr.sharedMaterial; rends[k] = mr; }
            l.Add(mf); used.Add(mf);
        }
        int n = 0;
        foreach (var kv in groups)
        {
            var list = kv.Value; if (list.Count < 2) { continue; }
            var ci = new CombineInstance[list.Count]; var inv = root.worldToLocalMatrix;
            for (int i = 0; i < list.Count; i++) { ci[i].mesh = list[i].sharedMesh; ci[i].transform = inv * list[i].transform.localToWorldMatrix; }
            var mesh = new Mesh { name = "combined", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; mesh.CombineMeshes(ci, true, true); mesh.RecalculateBounds();
            var g = new GameObject("combined_" + (n++)); g.transform.SetParent(root, false); g.layer = root.gameObject.layer;
            g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mats[kv.Key];
            var src = rends[kv.Key]; r.shadowCastingMode = src.shadowCastingMode; r.receiveShadows = src.receiveShadows;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var go = list[i].gameObject; var rr = go.GetComponent<MeshRenderer>(); if (rr) Object.DestroyImmediate(rr); Object.DestroyImmediate(list[i]);
                var col = go.GetComponent<Collider>(); if (col) Object.DestroyImmediate(col);
                if (go.transform.childCount == 0 && go.GetComponents<Component>().Length == 1) Object.DestroyImmediate(go);
            }
        }
    }
}
