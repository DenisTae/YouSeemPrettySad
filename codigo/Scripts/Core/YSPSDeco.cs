using System.Collections.Generic;
using UnityEngine;

/// <summary>Piezas decorativas orgánicas (no primitivas puras) reutilizadas por todos los niveles.</summary>
public static class YSPSDeco
{
    public static Mesh Lathe(Vector2[] prof, int seg = 22, string name = "lathe")
    {
        var pos = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        for (int i = 0; i < prof.Length; i++) for (int j = 0; j <= seg; j++)
        { float a = j / (float)seg * Mathf.PI * 2f; pos.Add(new Vector3(Mathf.Cos(a) * prof[i].x, prof[i].y, Mathf.Sin(a) * prof[i].x)); uv.Add(new Vector2(j / (float)seg, i / (float)(prof.Length - 1))); }
        for (int i = 0; i < prof.Length - 1; i++) for (int j = 0; j < seg; j++)
        { int a0 = i * (seg + 1) + j, b0 = a0 + 1, c0 = a0 + seg + 1, d0 = c0 + 1; tri.Add(a0); tri.Add(c0); tri.Add(b0); tri.Add(b0); tri.Add(c0); tri.Add(d0); tri.Add(a0); tri.Add(b0); tri.Add(c0); tri.Add(b0); tri.Add(d0); tri.Add(c0); }
        var m = new Mesh { name = name }; m.SetVertices(pos); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
    /// <summary>Torno con normales explícitas (suaves, y aristas duras en los ángulos cerrados). Perfil de abajo hacia arriba, el tapón superior hacia dentro.</summary>
    public static Mesh LatheSmooth(Vector2[] prof, int seg = 22, string name = "lathe")
    {
        var pos = new List<Vector3>(); var nor = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>(); int P = prof.Length;
        var sn = new Vector2[Mathf.Max(1, P - 1)];
        for (int i = 0; i < P - 1; i++) { var t = prof[i + 1] - prof[i]; if (t.sqrMagnitude < 1e-10f) { sn[i] = i > 0 ? sn[i - 1] : Vector2.right; continue; } t.Normalize(); sn[i] = new Vector2(t.y, -t.x); }
        var rs = new int[P]; var re = new int[P];
        System.Func<int, Vector2, int> ring = (i, n2) =>
        {
            int b = pos.Count;
            for (int j = 0; j <= seg; j++) { float a = j / (float)seg * Mathf.PI * 2f, c = Mathf.Cos(a), sI = Mathf.Sin(a); pos.Add(new Vector3(c * prof[i].x, prof[i].y, sI * prof[i].x)); nor.Add(new Vector3(c * n2.x, n2.y, sI * n2.x).normalized); uv.Add(new Vector2(j / (float)seg, i / (float)Mathf.Max(1, P - 1))); }
            return b;
        };
        for (int i = 0; i < P; i++)
        {
            var np = sn[Mathf.Clamp(i - 1, 0, sn.Length - 1)]; var nn = sn[Mathf.Clamp(i, 0, sn.Length - 1)];
            if (Vector2.Dot(np, nn) > 0.5f) { int r = ring(i, (np + nn).normalized); re[i] = r; rs[i] = r; } else { re[i] = ring(i, np); rs[i] = ring(i, nn); }
        }
        for (int i = 0; i < P - 1; i++) for (int j = 0; j < seg; j++)
        { int a0 = rs[i] + j, b0 = a0 + 1, c0 = re[i + 1] + j, d0 = c0 + 1; tri.Add(a0); tri.Add(c0); tri.Add(b0); tri.Add(b0); tri.Add(c0); tri.Add(d0); }   // una sola cara (evita el z-fighting con materiales de doble cara)
        var m = new Mesh { name = name }; m.SetVertices(pos); m.SetNormals(nor); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateBounds(); return m;
    }
    public static GameObject RockS(Transform p, Vector3 pos, float r, float h, Material m, int seed = 1)
    {
        var rnd = new System.Random(seed); var pr = new List<Vector2> { new Vector2(0.01f, -h) };
        int n = 9; for (int i = 1; i <= n; i++) { float t = i / (float)n; pr.Add(new Vector2(r * Mathf.Pow(t, 0.7f) * (0.85f + (float)rnd.NextDouble() * 0.3f), -h * (1f - t))); }
        pr.Add(new Vector2(r * 1.02f, 0f)); pr.Add(new Vector2(0.01f, 0f));
        return MeshObj(p, LatheSmooth(pr.ToArray(), 14, "isla"), m, pos);
    }
    public static GameObject MeshObj(Transform p, Mesh m, Material mat, Vector3 pos, float scale = 1f)
    {
        var g = new GameObject(m.name); g.transform.SetParent(p, false); g.transform.localPosition = pos; g.transform.localScale = Vector3.one * scale;
        g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g;
    }
    static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();
    static Mesh Cached(string k, System.Func<Mesh> f) { if (!cache.TryGetValue(k, out var m) || m == null) cache[k] = m = f(); return m; }

    // ── nubes mullidas ──
    public static GameObject Cloud(Transform p, Vector3 pos, float s, Material m, System.Random r)
    {
        var root = new GameObject("nube"); root.transform.SetParent(p, false); root.transform.localPosition = pos;
        int n = 6 + r.Next(4);
        for (int i = 0; i < n; i++)
        {
            float u = (i / (float)(n - 1) - 0.5f) * 2f; float rad = s * (0.55f + (float)r.NextDouble() * 0.45f) * (1f - Mathf.Abs(u) * 0.45f);
            var g = U.Sph(root.transform, new Vector3(u * s * 1.5f, (float)r.NextDouble() * s * 0.25f, (float)(r.NextDouble() - 0.5f) * s * 0.6f), rad, m);
            g.transform.localScale = new Vector3(rad * 2f, rad * 1.5f, rad * 1.7f);
        }
        return root;
    }
    // ── roca flotante invertida (isla) ──
    public static GameObject Rock(Transform p, Vector3 pos, float r, float h, Material m, int seed = 1)
    {
        var rnd = new System.Random(seed); var pr = new List<Vector2> { new Vector2(0.01f, -h) };
        int n = 9; for (int i = 1; i <= n; i++) { float t = i / (float)n; pr.Add(new Vector2(r * Mathf.Pow(t, 0.7f) * (0.85f + (float)rnd.NextDouble() * 0.3f), -h * (1f - t))); }
        pr.Add(new Vector2(r * 1.02f, 0f)); pr.Add(new Vector2(0.01f, 0f));
        return MeshObj(p, Lathe(pr.ToArray(), 14, "isla"), m, pos);
    }
    // ── piezas de ajedrez ──
    public static GameObject ChessPiece(Transform p, int kind, Vector3 pos, float s, Material m)
    {
        Vector2[] pr;
        switch (kind % 4)
        {
            case 0: pr = new[] { v(0.01f, 0), v(.32f, 0), v(.34f, .06f), v(.2f, .12f), v(.14f, .35f), v(.2f, .45f), v(.12f, .5f), v(.2f, .62f), v(.17f, .74f), v(.08f, .8f), v(.01f, .82f) }; break; // peón
            case 1: pr = new[] { v(0.01f, 0), v(.36f, 0), v(.38f, .08f), v(.22f, .16f), v(.2f, .55f), v(.3f, .62f), v(.3f, .8f), v(.22f, .8f), v(.22f, .72f), v(.1f, .72f), v(.1f, .84f), v(.01f, .84f) }; break; // torre
            case 2: pr = new[] { v(0.01f, 0), v(.36f, 0), v(.38f, .08f), v(.2f, .16f), v(.16f, .6f), v(.26f, .72f), v(.2f, .9f), v(.06f, 1.02f), v(.06f, 1.1f), v(.12f, 1.1f), v(.12f, 1.16f), v(.01f, 1.18f) }; break; // alfil
            default: pr = new[] { v(0.01f, 0), v(.38f, 0), v(.4f, .08f), v(.22f, .18f), v(.16f, .75f), v(.3f, .9f), v(.22f, 1.05f), v(.1f, 1.1f), v(.12f, 1.22f), v(.02f, 1.3f) }; break; // reina
        }
        return MeshObj(p, Cached("chess" + (kind % 4), () => Lathe(pr, 20, "pieza")), m, pos, s);
    }
    static Vector2 v(float x, float y) => new Vector2(x, y);
    // ── marco ovalado ornamentado con espejo ──
    public static GameObject OvalFrame(Transform p, Vector3 pos, float w, float h, Quaternion rot, Material gold, Material glass, bool heart = false)
    {
        var root = new GameObject(heart ? "espejo_corazon" : "marco"); root.transform.SetParent(p, false); root.transform.localPosition = pos; root.transform.localRotation = rot;
        int n = 36;
        for (int i = 0; i < n; i++)
        {
            float a = i / (float)n * Mathf.PI * 2f; float cx = Mathf.Cos(a), sy = Mathf.Sin(a);
            Vector3 q = heart ? new Vector3(w * 0.5f * Mathf.Pow(Mathf.Sin(a), 3) , h * 0.5f * (0.8125f * Mathf.Cos(a) - 0.3125f * Mathf.Cos(2 * a) - 0.125f * Mathf.Cos(3 * a) - 0.0625f * Mathf.Cos(4 * a)) * 1.2f, 0)
                                  : new Vector3(cx * w * 0.5f, sy * h * 0.5f, 0);
            var b = U.Sph(root.transform, q, i % 3 == 0 ? 0.11f * w * 0.3f : 0.07f * w * 0.3f, gold); b.transform.localScale = Vector3.one * (i % 3 == 0 ? 0.28f : 0.18f) * Mathf.Min(w, h) * 0.5f;
        }
        var q2 = U.Quad(root.transform, new Vector3(0, 0, 0.01f), new Vector2(w * 0.86f, h * 0.86f), glass, Quaternion.identity);
        return root;
    }
    // ── cerezo ──
    public static GameObject CherryTree(Transform p, Vector3 pos, float s, System.Random r)
    {
        var root = new GameObject("cerezo"); root.transform.SetParent(p, false); root.transform.localPosition = pos;
        var bark = Pal.Lit(Pal.H("#3A2230"), 0.2f);
        MeshObj(root.transform, Cached("trunk", () => Lathe(new[] { v(.3f, 0), v(.18f, 1.2f), v(.14f, 2.4f), v(.1f, 3.4f), v(.01f, 3.6f) }, 10, "tronco")), bark, Vector3.zero, s);
        var bl1 = Pal.Lit(Pal.H("#F7A6CC"), 0.1f, 0.35f); var bl2 = Pal.Lit(Pal.H("#E57FB4"), 0.1f, 0.25f);
        for (int i = 0; i < 14; i++)
        {
            float a = (float)r.NextDouble() * 6.28f; float d = (float)r.NextDouble() * 2.2f * s;
            var g = U.Sph(root.transform, new Vector3(Mathf.Cos(a) * d, (3.4f + (float)r.NextDouble() * 2.2f) * s, Mathf.Sin(a) * d), (0.9f + (float)r.NextDouble() * 0.9f) * s, i % 2 == 0 ? bl1 : bl2);
        }
        return root;
    }
    // ── farola ──
    public static GameObject StreetLamp(Transform p, Vector3 pos, float h, Color glow, bool light = true)
    {
        var root = new GameObject("farola"); root.transform.SetParent(p, false); root.transform.localPosition = pos;
        var iron = Pal.Lit(Pal.H("#1E1428"), 0.6f);
        MeshObj(root.transform, Cached("lamp", () => Lathe(new[] { v(.22f, 0), v(.22f, .25f), v(.1f, .35f), v(.07f, 1f), v(.06f, 3.8f), v(.1f, 3.9f), v(.01f, 3.95f) }, 12, "poste")), iron, Vector3.zero, h / 4f);
        var g = U.Sph(root.transform, new Vector3(0, h * 0.99f, 0), 0.3f, Pal.Glow(glow, 2.6f)); g.transform.localScale = new Vector3(0.5f, 0.7f, 0.5f);
        if (light) U.Lamp(root.transform, new Vector3(0, h * 0.95f, 0), glow, 2.2f, 11f);
        return root;
    }
}
