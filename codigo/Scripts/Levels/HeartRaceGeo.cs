using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ═══════════════════════════════════════════════════════════════════════════
//  NIVEL 4 · CIGARETTE SMOKE — base geométrica: matemáticas, texturas procedurales,
//  constructor de mallas (tubos de rama, conos de espinas) y la curva del circuito.
// ═══════════════════════════════════════════════════════════════════════════
public static class HRMath
{
    /// <summary>Interpolación suave tipo GLSL (Mathf.SmoothStep no lo es).</summary>
    public static float SS(float e0, float e1, float x) { float t = Mathf.Clamp01((x - e0) / (e1 - e0)); return t * t * (3 - 2 * t); }
    /// <summary>Línea en zig-zag de la grieta del corazón (x normalizado) según la altura normalizada 0..1.</summary>
    public static float CrackX(float y01) { float k = Mathf.Sqrt(Mathf.Max(0f, Mathf.Sin(Mathf.Clamp01(y01) * Mathf.PI))); return (0.10f * Mathf.Sin(y01 * 15f) + 0.05f * Mathf.Sin(y01 * 41f + 1f)) * k; }
    public static Vector3 CatmullRom(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    { float t2 = t * t, t3 = t2 * t; return 0.5f * ((2 * b) + (-a + c) * t + (2 * a - 5 * b + 4 * c - d) * t2 + (-a + 3 * b - 3 * c + d) * t3); }
    public static Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    { float u = 1 - t; return u * u * u * p0 + 3 * u * u * t * p1 + 3 * u * t * t * p2 + t * t * t * p3; }
}

public static class HRTex
{
    static float SS(float a, float b, float x) => HRMath.SS(a, b, x);
    static float Hs(int x, int y, int s) { unchecked { int h = x * 374761393 + y * 668265263 + s * 1274126177; h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; return (h & 0xffff) / 65535f; } }
    static int Mod(int a, int m) { int r = a % m; return r < 0 ? r + m : r; }
    /// <summary>Ruido de valor periódico (px,py = periodo en celdas) para que la textura repita sin costuras.</summary>
    static float VN(float x, float y, int s, int px, int py)
    {
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y); float fx = x - xi, fy = y - yi; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        int x0 = Mod(xi, px), x1 = Mod(xi + 1, px), y0 = Mod(yi, py), y1 = Mod(yi + 1, py);
        return Mathf.Lerp(Mathf.Lerp(Hs(x0, y0, s), Hs(x1, y0, s), fx), Mathf.Lerp(Hs(x0, y1, s), Hs(x1, y1, s), fx), fy);
    }
    public static float Fbm(float u, float v, int fx, int fy, int s, int oct = 4)
    { float a = 0.5f, sum = 0, tot = 0; for (int o = 0; o < oct; o++) { int px = fx << o, py = fy << o; sum += a * VN(u * px, v * py, s + o * 31, px, py); tot += a; a *= 0.5f; } return sum / tot; }
    static void Vor(float u, float v, int n, int s, out float d1, out float d2, out float id)
    {
        float x = u * n, y = v * n; int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y); d1 = 9; d2 = 9; id = 0;
        for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
            {
                int cx = xi + i, cy = yi + j; int wx = Mod(cx, n), wy = Mod(cy, n); float px = cx + Hs(wx, wy, s), py = cy + Hs(wx, wy, s + 7);
                float d = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py)); if (d < d1) { d2 = d1; d1 = d; id = Hs(wx, wy, s + 13); } else if (d < d2) d2 = d;
            }
    }
    public static Texture2D Make(int w, int h, System.Func<float, float, Color> f, bool repeat = true, bool mips = true)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, mips); var px = new Color[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = f((x + 0.5f) / w, (y + 0.5f) / h);
        t.SetPixels(px); t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear; t.anisoLevel = 4; t.Apply(mips); return t;
    }

    /// <summary>Corteza de rama seca: vetas largas, grietas oscuras y reflejos rosados.</summary>
    public static Texture2D Bark()
    {
        Color c0 = Pal.H("#0E0711"), c1 = Pal.H("#2B1A2E"), c2 = Pal.H("#6A4455"), hi = Pal.H("#C98AAE");
        return Make(256, 256, (u, v) =>
        {
            float n = Fbm(u, v, 4, 10, 3, 5), m = Fbm(u, v, 9, 3, 8, 3), rid = 1 - Mathf.Abs(2 * Fbm(u, v, 3, 14, 21, 4) - 1);
            Color c = Color.Lerp(c1, c2, SS(0.25f, 0.8f, n)); c = Color.Lerp(c, c0, SS(0.78f, 0.95f, rid) * 0.85f);
            c = Color.Lerp(c, hi, SS(0.72f, 0.95f, m) * 0.3f * SS(0.4f, 0.8f, n)); return c;
        });
    }
    /// <summary>Superficie de la pista: ramas entrelazadas oscuras, huellas de rueda y listones.</summary>
    public static Texture2D Deck()
    {
        Color a = Pal.H("#211330"), b = Pal.H("#4B3362"), lite = Pal.H("#9170AE");
        return Make(256, 256, (u, v) =>
        {
            float grain = Fbm(u, v, 24, 4, 11, 4), blot = Fbm(u, v, 5, 5, 4, 4), tw = Fbm(u, v, 16, 2, 31, 3);
            Color c = Color.Lerp(a, b, SS(0.3f, 0.75f, grain * 0.7f + blot * 0.5f));
            float lane = Mathf.Exp(-Mathf.Pow((u - 0.3f) / 0.05f, 2)) + Mathf.Exp(-Mathf.Pow((u - 0.7f) / 0.05f, 2)); c = Color.Lerp(c, a * 0.55f, lane * 0.4f);
            c = Color.Lerp(c, lite, SS(0.8f, 0.96f, tw) * 0.25f);
            float band = Mathf.Exp(-Mathf.Pow((Mathf.Repeat(v * 3f + 0.5f, 1f) - 0.5f) / 0.012f, 2)); c *= 1 - 0.4f * band;
            float dashOn = Mathf.Repeat(v * 2f, 1f) < 0.5f ? 1f : 0f; c = Color.Lerp(c, Pal.H("#F7D7E8"), SS(0.008f, 0.004f, Mathf.Abs(u - 0.5f)) * dashOn * 0.85f); c.a = 1; return c;
        });
    }
    public static Texture2D Rock()
    {
        Color a = Pal.H("#150B1E"), b = Pal.H("#432A5E"), vein = Pal.H("#D95CB4");
        return Make(256, 256, (u, v) =>
        {
            float n = Fbm(u, v, 6, 6, 5, 5), st = Fbm(u, v, 3, 14, 12, 4), rid = 1 - Mathf.Abs(2 * Fbm(u, v, 5, 5, 40, 4) - 1);
            Color c = Color.Lerp(a, b, SS(0.2f, 0.85f, n * 0.6f + st * 0.5f)); c = Color.Lerp(c, vein, SS(0.965f, 0.995f, rid) * 0.8f); c.a = 1; return c;
        });
    }
    /// <summary>Roca de cuarzo rosa con facetas (voronoi), destellos y la grieta pintada del corazón.</summary>
    public static Texture2D Crystal()
    {
        Color a = Pal.H("#C9498F"), b = Pal.H("#FFB8DC"), e = Pal.H("#7A1F5E"), crack = Pal.H("#2A0620");
        return Make(512, 512, (u, v) =>
        {
            Vor(u, v, 9, 3, out float d1, out float d2, out float id); float edge = SS(0.0f, 0.09f, d2 - d1); float n = Fbm(u, v, 6, 6, 9, 4);
            Color c = Color.Lerp(a, b, Mathf.Clamp01(id * 0.8f + (n - 0.5f) * 0.6f)); c = Color.Lerp(e, c, edge);
            float cx = 0.5f + HRMath.CrackX(v) * 0.5f; float dd = Mathf.Abs(u - cx); c = Color.Lerp(c, crack, SS(0.012f, 0.004f, dd));
            float sp = Hs(Mathf.FloorToInt(u * 256), Mathf.FloorToInt(v * 256), 77); if (sp > 0.992f) c = Color.Lerp(c, Color.white, 0.9f); c.a = 1; return c;
        }, false);
    }
    public static Texture2D Cloud()
    {
        return Make(256, 128, (u, v) =>
        {
            float dx = (u - 0.5f) * 2, dy = (v - 0.5f) * 2 * 1.6f; float r = Mathf.Sqrt(dx * dx + dy * dy); float n = Fbm(u, v, 5, 3, 2, 5);
            float a = Mathf.Clamp01(1 - r); a = a * a * (3 - 2 * a); a *= SS(0.22f, 0.75f, n + (1 - r) * 0.35f); return new Color(1, 1, 1, a);
        }, false, false);
    }
    public static Texture2D Sky()
    {
        Color[] stops = { Pal.H("#240B3A"), Pal.H("#4A1A66"), Pal.H("#C1569F"), Pal.H("#6A2E96"), Pal.H("#2C1252"), Pal.H("#0C0618") }; float[] at = { 0f, 0.4f, 0.5f, 0.58f, 0.74f, 1f };
        return Make(1024, 512, (u, v) =>
        {
            Color c = stops[stops.Length - 1]; for (int i = 0; i < at.Length - 1; i++) if (v <= at[i + 1]) { c = Color.Lerp(stops[i], stops[i + 1], (v - at[i]) / (at[i + 1] - at[i])); break; }
            if (v > 0.56f) { float sp = Hs(Mathf.FloorToInt(u * 1024), Mathf.FloorToInt(v * 512), 91); if (sp > 0.9965f) c = Color.Lerp(c, Color.white, 0.4f + 0.6f * Hs(Mathf.FloorToInt(u * 1024), Mathf.FloorToInt(v * 512), 92)); }
            float haze = Fbm(u, v, 8, 3, 6, 4); c = Color.Lerp(c, Pal.H("#E07BC0"), SS(0.52f, 0.62f, v) * (1 - SS(0.62f, 0.7f, v)) * haze * 0.35f); c.a = 1; return c;
        }, false, false);
    }
    public static Texture2D Moon()
    {
        return Make(256, 256, (u, v) =>
        {
            float dx = u - 0.5f, dy = v - 0.5f; float r = Mathf.Sqrt(dx * dx + dy * dy) * 2; float a = SS(1.0f, 0.97f, r); float n = Fbm(u, v, 5, 5, 14, 5);
            Color c = Color.Lerp(Pal.H("#F7D6EA"), Pal.H("#D9A6CF"), SS(0.35f, 0.8f, n)); float cr = SS(0.62f, 0.7f, Fbm(u, v, 9, 9, 3, 3)); c = Color.Lerp(c, Pal.H("#B77FB0"), cr * 0.35f); c.a = a; return c;
        }, false, false);
    }
    public static Texture2D Chain()
    {
        return Make(32, 64, (u, v) =>
        {
            float f = Mathf.Repeat(v * 4f, 1f); bool even = Mathf.FloorToInt(v * 4f) % 2 == 0; float ring = even ? Mathf.Abs(Mathf.Abs(u - 0.5f) - 0.28f) : Mathf.Abs(u - 0.5f);
            float on = even ? SS(0.1f, 0.06f, ring) : SS(0.2f, 0.12f, ring) * SS(0.9f, 0.5f, f);
            Color c = Color.Lerp(Pal.H("#0B0711"), Pal.H("#8A7CA0"), on * (0.5f + 0.5f * Mathf.Sin(f * 6f))); c.a = on > 0.1f ? 1 : 0.0f; return c;
        });
    }
    /// <summary>Corazón de LED en matriz de puntos (semáforo de la salida).</summary>
    public static Texture2D HeartLed(Color on, float glow)
    {
        return Make(128, 128, (u, v) =>
        {
            float X = (u - 0.5f) * 2.5f, Y = (v - 0.5f) * 2.5f; float f = Mathf.Pow(X * X + Y * Y - 1, 3) - X * X * Y * Y * Y; bool inside = f <= 0;
            float dot = (Mathf.Abs(Mathf.Repeat(u * 34, 1) - 0.5f) < 0.36f && Mathf.Abs(Mathf.Repeat(v * 34, 1) - 0.5f) < 0.36f) ? 1f : 0.35f;
            Color bg = Color.Lerp(Pal.H("#2B0912"), on, 0.1f * glow); Color c = inside ? Color.Lerp(bg, on, dot * glow) : bg * 0.8f; c.a = 1; return c;
        }, false, true);
    }
    public static Texture2D CigPaper()
    {
        return Make(64, 256, (u, v) =>
        {
            float n = Fbm(u, v, 4, 16, 6, 3); Color c;
            if (v < 0.27f) { c = Color.Lerp(Pal.H("#D68A4C"), Pal.H("#F2B37A"), n); if (Hs(Mathf.FloorToInt(u * 64), Mathf.FloorToInt(v * 256), 5) > 0.86f) c *= 0.7f; }
            else if (v < 0.30f) c = Pal.H("#B8B2C4");
            else if (v < 0.92f) { c = Color.Lerp(Pal.H("#F7F1F5"), Pal.H("#E7DCE6"), n); float pr = Mathf.Abs(Mathf.Repeat(v * 40f, 1f) - 0.5f); if (v > 0.38f && v < 0.52f && u > 0.2f && u < 0.45f && pr < 0.2f) c = Color.Lerp(c, Pal.H("#C85A8A"), 0.45f); if (Mathf.Abs(u - 0.5f) < 0.004f) c = Color.Lerp(c, Pal.H("#B79BC0"), 0.5f); }
            else c = Color.Lerp(Pal.H("#3A3340"), Pal.H("#8C8696"), n);
            c.a = 1; return c;
        }, false, true);
    }
    public static Texture2D LighterBody()
    {
        return Make(256, 256, (u, v) =>
        {
            Color c = Color.Lerp(Pal.H("#FFE3EE"), Pal.H("#FAC9DD"), Fbm(u, v, 4, 4, 2, 3)); float X = (u - 0.5f) * 3.2f, Y = (v - 0.45f) * 3.2f; float f = Mathf.Pow(X * X + Y * Y - 1, 3) - X * X * Y * Y * Y;
            if (f <= 0) c = Color.Lerp(Pal.H("#F2478F"), Pal.H("#FF86B8"), v); else if (f < 0.35f) c = Color.Lerp(c, Pal.H("#FFFFFF"), 0.9f); c.a = 1; return c;
        }, false, true);
    }
    public static Texture2D ClockFace()
    {
        Color cream = Pal.H("#FDEAF1"), pink = Pal.H("#E58AB0"), dark = Pal.H("#B85A86");
        return Make(512, 512, (u, v) =>
        {
            float dx = (u - 0.5f) * 2, dy = (v - 0.5f) * 2; float r = Mathf.Sqrt(dx * dx + dy * dy); float ang = Mathf.Atan2(dy, dx); float n = Fbm(u, v, 8, 8, 17, 5);
            Color c = Color.Lerp(cream, Pal.H("#F4C4D8"), SS(0.4f, 0.9f, n) * 0.6f); float a = 1;
            if (r > 0.86f && r < 0.995f) { int cell = Mathf.FloorToInt((ang + Mathf.PI) / (Mathf.PI * 2) * 48); c = (cell % 2 == 0) ? pink : Pal.H("#F7B9D2"); }
            if (r > 0.995f) a = 0; if (r > 0.80f && r <= 0.86f) c = Color.Lerp(c, dark, SS(0.005f, 0.0f, Mathf.Abs(r - 0.83f) - 0.004f));
            float tick = Mathf.Abs(Mathf.Repeat((ang + Mathf.PI) / (Mathf.PI * 2) * 60, 1f) - 0.5f); if (r > 0.72f && r < 0.80f && tick > 0.42f) c = dark;
            if (Mathf.Abs(r - 0.52f) < 0.008f || Mathf.Abs(r - 0.49f) < 0.004f) c = pink;
            c = Color.Lerp(c, pink, SS(0.7f, 0.95f, Fbm(u, v, 7, 7, 53, 4)) * 0.4f * (r > 0.8f ? 1 : 0)); c.a = a; return c;
        }, false, true);
    }
    public static Texture2D Checker() => Checker2(Pal.H("#F7E6F0"), Pal.H("#1D1326"));
    static Texture2D Checker2(Color a, Color b) { return Make(64, 16, (u, v) => (Mathf.FloorToInt(u * 16) + Mathf.FloorToInt(v * 4)) % 2 == 0 ? a : b, true, false); }
}

// ═══════════════════════════════════════════════════════════════════════════
//  Constructor de mallas
// ═══════════════════════════════════════════════════════════════════════════
public class MB
{
    public List<Vector3> V = new List<Vector3>(); public List<Vector2> UV = new List<Vector2>(); public List<int>[] T;
    public MB(int subs = 1) { T = new List<int>[subs]; for (int i = 0; i < subs; i++) T[i] = new List<int>(); }
    public int Add(Vector3 p, Vector2 uv) { V.Add(p); UV.Add(uv); return V.Count - 1; }
    public void Tri(int s, int a, int b, int c) { T[s].Add(a); T[s].Add(b); T[s].Add(c); }
    /// <summary>Cuadrilátero con 4 vértices propios; voltea el orden si la normal no mira hacia "want".</summary>
    public void Quad(int s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 want, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
    {
        int i0 = Add(a, ua), i1 = Add(b, ub), i2 = Add(c, uc), i3 = Add(d, ud);
        Vector3 n = Vector3.Cross(b - a, c - a); if (n.sqrMagnitude < 1e-10f) n = Vector3.Cross(c - a, d - a);
        if (Vector3.Dot(n, want) >= 0) { Tri(s, i0, i1, i2); Tri(s, i0, i2, i3); } else { Tri(s, i0, i2, i1); Tri(s, i0, i3, i2); }
    }
    public Mesh Build(string name)
    {
        var m = new Mesh { name = name }; if (V.Count > 60000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.SetVertices(V); m.SetUVs(0, UV); m.subMeshCount = T.Length; for (int i = 0; i < T.Length; i++) m.SetTriangles(T[i], i); m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
    /// <summary>Tubo curvo (rama) con radio variable; transporte paralelo del marco para no retorcerse.</summary>
    public void Tube(IList<Vector3> p, IList<float> r, int sides, int sub, float vTile, float uTile = 1f)
    {
        int n = p.Count; if (n < 2) return;
        Vector3 t0 = (p[1] - p[0]).normalized; if (t0.sqrMagnitude < 1e-8f) t0 = Vector3.up; Vector3 refV = Mathf.Abs(Vector3.Dot(t0, Vector3.up)) > 0.95f ? Vector3.right : Vector3.up; Vector3 nrm = Vector3.Cross(t0, refV).normalized;
        int baseIdx = V.Count; float dist = 0;
        for (int i = 0; i < n; i++)
        {
            Vector3 t = i == 0 ? t0 : i == n - 1 ? (p[i] - p[i - 1]).normalized : (p[i + 1] - p[i - 1]).normalized; if (t.sqrMagnitude < 1e-8f) t = t0;
            nrm = nrm - Vector3.Dot(nrm, t) * t; if (nrm.sqrMagnitude < 1e-8f) nrm = Vector3.Cross(t, Vector3.right); nrm.Normalize(); Vector3 bin = Vector3.Cross(t, nrm);
            if (i > 0) dist += Vector3.Distance(p[i], p[i - 1]);
            for (int j = 0; j <= sides; j++) { float a = j / (float)sides * Mathf.PI * 2; Add(p[i] + (Mathf.Cos(a) * nrm + Mathf.Sin(a) * bin) * r[i], new Vector2(j / (float)sides * uTile, dist / vTile)); }
        }
        for (int i = 0; i < n - 1; i++) for (int j = 0; j < sides; j++) { int a = baseIdx + i * (sides + 1) + j, b = a + 1, c = a + sides + 1, d = c + 1; Tri(sub, a, b, c); Tri(sub, b, d, c); }
    }
    public void Cone(Vector3 b, Vector3 dir, float len, float rad, int sides, int sub)
    {
        Vector3 t = dir.normalized; Vector3 refV = Mathf.Abs(Vector3.Dot(t, Vector3.up)) > 0.95f ? Vector3.right : Vector3.up; Vector3 n1 = Vector3.Cross(t, refV).normalized, n2 = Vector3.Cross(t, n1);
        int bi = V.Count; for (int j = 0; j <= sides; j++) { float a = j / (float)sides * Mathf.PI * 2; Add(b + (Mathf.Cos(a) * n1 + Mathf.Sin(a) * n2) * rad, new Vector2(j / (float)sides, 0)); }
        int ap = Add(b + t * len, new Vector2(0.5f, 1)); for (int j = 0; j < sides; j++) Tri(sub, bi + j, ap, bi + j + 1);
    }
    public void Append(MB o, Matrix4x4 m)
    {
        int off = V.Count; for (int i = 0; i < o.V.Count; i++) { V.Add(m.MultiplyPoint3x4(o.V[i])); UV.Add(o.UV[i]); }
        for (int s = 0; s < T.Length && s < o.T.Length; s++) foreach (int k in o.T[s]) T[s].Add(k + off);
    }
}

public static class HRGO
{
    public static GameObject Make(string name, Transform parent, Mesh m, params Material[] mats)
    {
        var g = new GameObject(name); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = mats; return g;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
//  Curva cerrada del circuito: un corazón grande con curvas en S
// ═══════════════════════════════════════════════════════════════════════════
public class HRSpline
{
    public int N, M; public const int CK = 3; public float L, step; public Vector3[] P, F, R; public Vector3 center; public float minDistCenter;
    public int idxLeft, idxRight, idxCusp;
    static readonly Vector2[] Ctl = {
        new Vector2(0,-17), new Vector2(-4.5f,-13.6f), new Vector2(-9.8f,-8.6f), new Vector2(-14.2f,-3.2f), new Vector2(-16.6f,2.4f), new Vector2(-16.4f,7.6f), new Vector2(-13.6f,11.8f), new Vector2(-9.4f,13.6f),
        new Vector2(-5.6f,12.2f), new Vector2(-3.4f,9.4f), new Vector2(-1.6f,7.4f), new Vector2(0,6.9f), new Vector2(1.6f,7.4f), new Vector2(3.4f,9.4f), new Vector2(5.6f,12.2f), new Vector2(9.4f,13.6f),
        new Vector2(13.6f,11.8f), new Vector2(16.4f,7.6f), new Vector2(16.6f,2.4f), new Vector2(14.2f,-3.2f), new Vector2(9.8f,-8.6f), new Vector2(4.5f,-13.6f) };

    public HRSpline(float targetLen)
    {
        // 1) Catmull-Rom cerrada por los puntos de control del corazón
        const int raw = 1400; var q = new Vector3[raw]; int nc = Ctl.Length;
        for (int i = 0; i < raw; i++)
        {
            float f = i / (float)raw * nc; int k = Mathf.FloorToInt(f); float t = f - k;
            Vector3 a = V3(Ctl[(k - 1 + nc) % nc]), b = V3(Ctl[k % nc]), c = V3(Ctl[(k + 1) % nc]), d = V3(Ctl[(k + 2) % nc]); q[i] = HRMath.CatmullRom(a, b, c, d, t);
        }
        // 2) suavizado circular para redondear la punta y el valle
        for (int pass = 0; pass < 2; pass++) { var tmp = new Vector3[raw]; int w = 16; for (int i = 0; i < raw; i++) { Vector3 s = Vector3.zero; for (int j = -w; j <= w; j++) s += q[(i + j + raw) % raw]; tmp[i] = s / (2 * w + 1); } q = tmp; }
        float len = Len(q); float sc = targetLen / len; for (int i = 0; i < raw; i++) q[i] *= sc;
        // 3) curvas en S: desplazamiento lateral sinusoidal (más suave en la punta y en el valle del corazón)
        var w2 = new Vector3[raw];
        for (int i = 0; i < raw; i++)
        {
            Vector3 tg = (q[(i + 1) % raw] - q[(i - 1 + raw) % raw]).normalized; Vector3 rt = Vector3.Cross(Vector3.up, tg);
            float amp = 9f * HRMath.SS(10f, 70f, Mathf.Abs(q[i].x)); w2[i] = q[i] + rt * amp * Mathf.Sin(i / (float)raw * Mathf.PI * 2 * 7 + 0.6f);
        }
        q = w2; len = Len(q); sc = targetLen / len; for (int i = 0; i < raw; i++) q[i] *= sc;
        // 4) la salida queda un poco después de la punta, en un tramo casi recto de la diagonal
        int shift = Mathf.RoundToInt(raw * 0.065f); var qs = new Vector3[raw]; for (int i = 0; i < raw; i++) qs[i] = q[(i + shift) % raw]; q = qs;
        // 5) remuestreo uniforme
        L = Len(q); M = Mathf.RoundToInt(L / (CK * 3f)); N = M * CK; step = L / N; P = new Vector3[N]; F = new Vector3[N]; R = new Vector3[N];
        var cum = new float[raw + 1]; for (int i = 0; i < raw; i++) cum[i + 1] = cum[i] + Vector3.Distance(q[i], q[(i + 1) % raw]);
        int seg = 0; for (int i = 0; i < N; i++)
        {
            float s = i * step; while (seg < raw - 1 && cum[seg + 1] < s) seg++; float f = (s - cum[seg]) / Mathf.Max(0.0001f, cum[seg + 1] - cum[seg]); P[i] = Vector3.Lerp(q[seg], q[(seg + 1) % raw], f);
        }
        // 6) elevación suave (plana en la salida)
        for (int i = 0; i < N; i++)
        {
            float s = i * step; float dStart = Mathf.Min(s, L - s); float flat = HRMath.SS(0f, 90f, dStart);
            P[i].y = flat * (4.2f * Mathf.Sin(s / L * Mathf.PI * 2 * 3 + 0.6f) + 1.6f * Mathf.Sin(s / L * Mathf.PI * 2 * 7));
        }
        for (int i = 0; i < N; i++)
        {
            Vector3 d = (P[(i + 1) % N] - P[(i - 1 + N) % N]).normalized; F[i] = d; Vector3 dh = new Vector3(d.x, 0, d.z).normalized; R[i] = Vector3.Cross(Vector3.up, dh).normalized;
        }
        // 7) puntos notables
        center = Vector3.zero; for (int i = 0; i < N; i++) center += P[i]; center /= N; center.y = 0; minDistCenter = 1e9f; float mx = 1e9f, Mx = -1e9f, mc = 1e9f;
        for (int i = 0; i < N; i++)
        {
            float d = new Vector2(P[i].x - center.x, P[i].z - center.z).magnitude; if (d < minDistCenter) minDistCenter = d;
            if (P[i].x < mx) { mx = P[i].x; idxLeft = i; } if (P[i].x > Mx) { Mx = P[i].x; idxRight = i; }
            if (P[i].z > center.z && Mathf.Abs(P[i].x) < mc) { mc = Mathf.Abs(P[i].x); idxCusp = i; }
        }
    }
    static Vector3 V3(Vector2 a) => new Vector3(a.x, 0, a.y);
    static float Len(Vector3[] q) { float l = 0; for (int i = 0; i < q.Length; i++) l += Vector3.Distance(q[i], q[(i + 1) % q.Length]); return l; }
    public int Wrap(int i) { return ((i % N) + N) % N; }
    /// <summary>Posición, tangente y vector derecho en la distancia s (m) a lo largo de la curva (cíclica).</summary>
    public void At(float s, out Vector3 pos, out Vector3 fwd, out Vector3 right)
    {
        float u = Mathf.Repeat(s, L) / step; int i = Mathf.Min(N - 1, Mathf.FloorToInt(u)); float f = u - i; int j = (i + 1) % N;
        pos = Vector3.Lerp(P[i], P[j], f); fwd = Vector3.Slerp(F[i], F[j], f).normalized; right = Vector3.Cross(Vector3.up, new Vector3(fwd.x, 0, fwd.z)).normalized;
    }
}
