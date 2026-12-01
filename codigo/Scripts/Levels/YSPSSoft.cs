using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Formas blandas: colchones, edredones, almohadas, cojines, dados redondeados.
/// Caja con esquinas redondeadas y normales suaves (sin costuras), con "inflado" opcional en las caras grandes.
/// </summary>
public static class YSPSSoft
{
    static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

    /// <param name="round">radio de las esquinas (0..1 del medio tamaño)</param>
    /// <param name="puff">inflado en el centro de las caras (0..0.6)</param>
    /// <param name="taper">adelgazamiento hacia los bordes en horizontal (0..0.8): almohadas</param>
    public static Mesh BoxMesh(Vector3 size, float round, float puff, float taper, int n = 14)
    {
        string key = size.x.ToString("F3") + "|" + size.y.ToString("F3") + "|" + size.z.ToString("F3") + "|" + round + "|" + puff + "|" + taper + "|" + n;
        if (cache.TryGetValue(key, out var cm) && cm != null) return cm;
        var V = new List<Vector3>(); var N = new List<Vector3>(); var UV = new List<Vector2>(); var T = new List<int>();
        Vector3 half = size * 0.5f; float rr = Mathf.Clamp(round, 0.02f, 0.98f); float inner = 1f - rr;
        for (int axis = 0; axis < 3; axis++) for (int sgn = -1; sgn <= 1; sgn += 2)
        {
            int a1 = (axis + 1) % 3, a2 = (axis + 2) % 3; int b0 = V.Count;
            for (int i = 0; i <= n; i++) for (int j = 0; j <= n; j++)
            {
                float ti = i / (float)n * 2f - 1f, tj = j / (float)n * 2f - 1f;
                float ui = Mathf.Sign(ti) * (1f - (1f - Mathf.Abs(ti)) * (1f - Mathf.Abs(ti))), uj = Mathf.Sign(tj) * (1f - (1f - Mathf.Abs(tj)) * (1f - Mathf.Abs(tj)));
                var c = Vector3.zero; c[axis] = sgn; c[a1] = ui; c[a2] = uj;
                var cl = new Vector3(Mathf.Clamp(c.x, -inner, inner), Mathf.Clamp(c.y, -inner, inner), Mathf.Clamp(c.z, -inner, inner));
                var d = c - cl; Vector3 nrm = d.sqrMagnitude > 1e-8f ? d.normalized : (Vector3)Vector3.zero; if (nrm == Vector3.zero) { nrm[axis] = sgn; }
                var q = cl + nrm * rr;
                // inflado: las caras se abomban hacia afuera en el centro
                if (puff > 0f) { float k = (1f - ui * ui) * (1f - uj * uj); q += nrm * puff * k * 0.5f; }
                // almohada: se afina hacia los bordes horizontales (x,z)
                if (taper > 0f) { float e = Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.z)); q.y *= 1f - taper * e * e; }
                var p = new Vector3(q.x * half.x, q.y * half.y, q.z * half.z);
                var wn = new Vector3(nrm.x / Mathf.Max(half.x, 0.001f), nrm.y / Mathf.Max(half.y, 0.001f), nrm.z / Mathf.Max(half.z, 0.001f)).normalized;
                V.Add(p); N.Add(wn); UV.Add(new Vector2(i / (float)n, j / (float)n));
            }
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++)
            {
                int v00 = b0 + i * (n + 1) + j, v10 = v00 + (n + 1), v01 = v00 + 1, v11 = v10 + 1;
                var nn = Vector3.Cross(V[v10] - V[v00], V[v01] - V[v00]);
                bool flip = Vector3.Dot(nn, N[v00] + N[v11]) < 0;
                if (!flip) { T.Add(v00); T.Add(v10); T.Add(v01); T.Add(v01); T.Add(v10); T.Add(v11); }
                else { T.Add(v00); T.Add(v01); T.Add(v10); T.Add(v01); T.Add(v11); T.Add(v10); }
            }
        }
        var m = new Mesh { name = "soft" }; m.SetVertices(V); m.SetNormals(N); m.SetUVs(0, UV); m.SetTriangles(T, 0); m.RecalculateBounds();
        cache[key] = m; return m;
    }

    public static GameObject Make(Transform parent, Vector3 pos, Vector3 size, Material mat, float round = 0.35f, float puff = 0f, float taper = 0f, bool collider = false, string name = "soft")
    {
        var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = pos;
        g.AddComponent<MeshFilter>().sharedMesh = BoxMesh(size, round, puff, taper); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat != null ? mat : Pal.Lit(Color.white, 0.2f);
        if (collider) g.AddComponent<BoxCollider>().size = size;
        return g;
    }
    public static GameObject Pillow(Transform parent, Vector3 pos, float w, float l, Material mat, float yaw = 0f, float tilt = 0f)
    {
        var g = Make(parent, pos, new Vector3(w, 0.2f, l), mat, 0.55f, 0.55f, 0.7f, false, "almohada"); g.transform.localRotation = Quaternion.Euler(tilt, yaw, 0); return g;
    }
}
