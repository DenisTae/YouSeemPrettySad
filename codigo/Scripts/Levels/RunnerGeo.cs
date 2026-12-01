using System.Collections.Generic;
using UnityEngine;

// ═══════════════ Nivel 3 · utilidades: texturas procedurales, mallas (corazón, cintas) y pequeños comportamientos ═══════════════

/// <summary>Texturas del nivel 3. Las pantallas gigantes usan las imágenes de Assets/Resources/Nyc/Screens
/// y cualquier imagen que pongas en Assets/Resources/Pantallas (se añaden solas).</summary>
public static class RNTex
{
    static List<Texture2D> screens; static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>(); static readonly Dictionary<Texture2D, Material> screenMats = new Dictionary<Texture2D, Material>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { screens = null; cache.Clear(); screenMats.Clear(); }
    static Texture2D Rep(Texture2D t) { t.wrapMode = TextureWrapMode.Repeat; return t; }
    static Texture2D C(string k, System.Func<Texture2D> f) { if (cache.TryGetValue(k, out var t) && t != null) return t; t = f(); cache[k] = t; return t; }

    /// <summary>Las pantallas del nivel 3 son solo fotos: se descartan las imágenes que traen escrito un título de canción.</summary>
    static bool HasSongTitle(string n) { n = (n ?? "").ToLowerInvariant(); return n.Contains("begged") || n.Contains("grudge") || n.Contains("cure") || n.Contains("honey"); }

    public static List<Texture2D> Screens()
    {
        if (screens != null && screens.Count > 0 && screens[0] != null) return screens;
        screens = new List<Texture2D>();
        try { foreach (var t in Resources.LoadAll<Texture2D>("Nyc/Screens")) if (t != null && !HasSongTitle(t.name)) screens.Add(t); } catch { }
        try { foreach (var t in Resources.LoadAll<Texture2D>("Pantallas")) if (t != null && !HasSongTitle(t.name)) screens.Add(t); } catch { }
        if (screens.Count == 0) for (int i = 0; i < 5; i++) screens.Add(NeonPoster(i));
        return screens;
    }
    public static Material ScreenMat(Texture2D t)
    {
        if (screenMats.TryGetValue(t, out var m) && m != null) return m;
        t.wrapMode = TextureWrapMode.Clamp; m = Pal.Textured(t, 0.25f, null, 0.95f); screenMats[t] = m; return m;
    }
    /// <summary>Cartel de respaldo (si no hay imágenes): degradado neón con corazón.</summary>
    public static Texture2D NeonPoster(int i)
    {
        return C("poster" + i, () =>
        {
            var cols = new[] { "#FF5FB8", "#9A7BFF", "#FF9BD2", "#7FE3FF", "#FFB86B" }; var c = Pal.H(cols[i % cols.Length]);
            var t = new Tex(96, 128, c * 0.35f).Grad(c * 0.9f, Pal.H("#1A0B33"));
            t.Heart(48, 58, 24, Pal.H("#FFF1F8")); t.Heart(48, 58, 16, c); t.Ring(48, 58, 40, 3, Pal.H("#FFFFFF"));
            return t.Make();
        });
    }
    public static Texture2D PinkWood() => C("wood", () =>
    {
        var t = new Tex(64, 128, Pal.H("#E7A2BF")); var r = new System.Random(4);
        for (int y = 0; y < 128; y++) { float k = 0.9f + (float)r.NextDouble() * 0.16f; t.Rect(0, y, 64, y + 1, Pal.H("#E7A2BF") * k); }
        for (int i = 0; i < 40; i++) { float x = (float)r.NextDouble() * 64, y = (float)r.NextDouble() * 128; t.Line(x, y, x + 10 + (float)r.NextDouble() * 20, y + (float)r.NextDouble() * 2 - 1, 1f, Pal.H("#C9739C"), 0.35f); }
        return Rep(t.Noise(0.015f, 9).Make());
    });
    public static Texture2D Bark() => C("bark", () =>
    {
        var t = new Tex(32, 64, Pal.H("#6B5646")); var r = new System.Random(8);
        for (int i = 0; i < 26; i++) { float x = (float)r.NextDouble() * 32; t.Line(x, 0, x + (float)r.NextDouble() * 4 - 2, 64, 1.4f, r.NextDouble() < 0.5 ? Pal.H("#3E3027") : Pal.H("#8A7360"), 0.6f); }
        for (int i = 0; i < 12; i++) t.Disc((float)r.NextDouble() * 32, (float)r.NextDouble() * 64, 1.5f, Pal.H("#6F8A5A"), 1f, 0.5f);   // musgo
        return Rep(t.Noise(0.03f, 3).Make());
    });
    public static Texture2D Road() => C("road", () => Rep(new Tex(64, 64, Pal.H("#18121F")).Noise(0.035f, 5).Make()));
    public static Texture2D Sidewalk() => C("sidewalk", () => { var t = new Tex(64, 64, Pal.H("#2E2440")); t.Rect(0, 0, 64, 2, Pal.H("#1B1429")); t.Rect(0, 0, 2, 64, Pal.H("#1B1429")); return Rep(t.Noise(0.03f, 2).Make()); });
    public static Texture2D Tile(string key, Color tile, Color grout, int border = 2) => C("tile" + key, () => { var t = new Tex(64, 64, grout); t.Rect(border, border, 64 - border, 64 - border, tile); t.Rect(border, 64 - border - 4, 64 - border, 64 - border, tile * 1.25f, 0.5f); return Rep(t.Noise(0.025f, 6).Make()); });
    public static Texture2D Tactile() => C("tactile", () => { var t = new Tex(64, 64, Pal.H("#D9A62E")); for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) t.Disc(4 + x * 8, 4 + y * 8, 2.4f, Pal.H("#F7D45E")); return Rep(t.Noise(0.02f, 2).Make()); });
    public static Texture2D Sheet() => C("sheet", () =>
    {
        var ink = Pal.H("#3A2A36"); var t = new Tex(256, 160, Pal.H("#F6EBDD")); var r = new System.Random(12);
        for (int s = 0; s < 2; s++)
        {
            float y0 = 96 - s * 62; for (int l = 0; l < 5; l++) t.Rect(12, y0 + l * 6, 244, y0 + l * 6 + 1.3f, ink);
            t.Ring(26, y0 + 12, 8, 2.2f, ink); t.Line(26, y0 - 6, 26, y0 + 30, 2f, ink);   // clave de sol estilizada
            for (int n = 0; n < 11; n++) { float nx = 52 + n * 17, ny = y0 + (float)r.Next(-2, 7) * 3f; t.Ellipse(nx, ny, 4.6f, 3.4f, ink); t.Line(nx + 4, ny, nx + 4, ny + 17, 1.5f, ink); if (n % 3 == 2) t.Line(nx + 4, ny + 17, nx - 13, ny + 15, 2.5f, ink); }
        }
        t.Heart(222, 140, 9, Pal.H("#E0527F"));
        return t.Noise(0.02f, 3).Make();
    });
    public static Texture2D Streak(string hex) => C("streak" + hex, () =>
    {
        var c = Pal.H(hex); var t = new Texture2D(16, 64, TextureFormat.RGBA32, false); var px = new Color[16 * 64];
        for (int y = 0; y < 64; y++) for (int x = 0; x < 16; x++) { float ax = Mathf.Pow(1f - Mathf.Abs(x / 15f * 2f - 1f), 2f), ay = Mathf.Pow(1f - Mathf.Abs(y / 63f * 2f - 1f), 1.4f); px[y * 16 + x] = new Color(c.r, c.g, c.b, ax * ay); }
        t.SetPixels(px); t.Apply(); t.wrapMode = TextureWrapMode.Clamp; return t;
    });
    public static Texture2D GlobeBase() => C("globebase", () =>
    {
        var t = Resources.Load<Texture2D>("Nyc/globe_base"); if (t != null) { t.wrapMode = TextureWrapMode.Repeat; return t; }
        var p = new Tex(128, 96, Pal.H("#F2C4D6")); p.Heart(64, 46, 30, Pal.H("#BFE3E8")); p.Heart(64, 46, 12, Pal.H("#D86F96")); p.Rect(0, 0, 128, 4, Pal.H("#E8C77A")); p.Rect(0, 92, 128, 96, Pal.H("#E8C77A")); return Rep(p.Make());
    });
    public static Texture2D Dot() => C("dot", () => Tex.SoftDot());
}

public static class RNGeo
{
    static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { cache.Clear(); }

    /// <summary>Punto del contorno de un corazón (altura total 1, centrado). t=0 es la muesca superior; crece en sentido horario.</summary>
    public static Vector2 HeartPt(float t)
    {
        float x = 16f * Mathf.Pow(Mathf.Sin(t), 3f), y = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2 * t) - 2f * Mathf.Cos(3 * t) - Mathf.Cos(4 * t);
        return new Vector2(x / 29f, (y + 2.5f) / 29f);
    }
    public static readonly Vector2 HeartC = new Vector2(0f, 2.5f / 29f);

    static void Tri(List<Vector3> v, List<int> t, int a, int b, int c, Vector3 expect)
    {
        var n = Vector3.Cross(v[b] - v[a], v[c] - v[a]); if (Vector3.Dot(n, expect) < 0) { int k = b; b = c; c = k; }
        t.Add(a); t.Add(b); t.Add(c);
    }

    /// <summary>Corazón extruido y biselado (frente hacia -Z). Altura 1, ancho 1.1, profundidad 'depth'.</summary>
    public static Mesh Heart(string key, float depth, float bev)
    {
        if (cache.TryGetValue(key, out var m) && m != null) return m;
        const int N = 72; float hd = depth * 0.5f; var v = new List<Vector3>(); var uv = new List<Vector2>(); var tr = new List<int>();
        var ring = new Vector2[N]; for (int i = 0; i < N; i++) ring[i] = HeartPt(i * Mathf.PI * 2f / N);
        float[] sc = { 0.94f, 1f, 1f, 0.94f }; float[] zz = { -hd, -hd + bev, hd - bev, hd };
        System.Action<Vector2, float> add = (p, z) => { v.Add(new Vector3(p.x, p.y, z)); uv.Add(new Vector2((p.x + 0.55f) / 1.1f, p.y + 0.5f)); };
        // tapas
        int fc = v.Count; add(HeartC, -hd); for (int i = 0; i < N; i++) add(HeartC + (ring[i] - HeartC) * sc[0], -hd);
        for (int i = 0; i < N; i++) Tri(v, tr, fc, fc + 1 + i, fc + 1 + (i + 1) % N, Vector3.back);
        int bc = v.Count; add(HeartC, hd); for (int i = 0; i < N; i++) add(HeartC + (ring[i] - HeartC) * sc[3], hd);
        for (int i = 0; i < N; i++) Tri(v, tr, bc, bc + 1 + i, bc + 1 + (i + 1) % N, Vector3.forward);
        // anillos laterales
        int[] rs = new int[4]; for (int r = 0; r < 4; r++) { rs[r] = v.Count; for (int i = 0; i < N; i++) add(HeartC + (ring[i] - HeartC) * sc[r], zz[r]); }
        float[] zb = { -0.7f, 0f, 0.7f };
        for (int s = 0; s < 3; s++) for (int i = 0; i < N; i++)
        {
            int j = (i + 1) % N; var d = ((ring[i] + ring[j]) * 0.5f - HeartC).normalized;
            Tri(v, tr, rs[s] + i, rs[s] + j, rs[s + 1] + j, new Vector3(d.x, d.y, zb[s])); Tri(v, tr, rs[s] + i, rs[s + 1] + j, rs[s + 1] + i, new Vector3(d.x, d.y, zb[s]));
        }
        m = new Mesh { name = key }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds(); cache[key] = m; return m;
    }

    public static Mesh Ribbon(IList<Vector2> pts, float w, float z)
    {
        var v = new List<Vector3>(); var tr = new List<int>();
        for (int i = 0; i < pts.Count - 1; i++)
        {
            var d = (pts[i + 1] - pts[i]); if (d.sqrMagnitude < 1e-8f) continue; d.Normalize(); var n = new Vector2(-d.y, d.x) * w * 0.5f; int b = v.Count;
            v.Add(new Vector3(pts[i].x + n.x, pts[i].y + n.y, z)); v.Add(new Vector3(pts[i].x - n.x, pts[i].y - n.y, z)); v.Add(new Vector3(pts[i + 1].x - n.x, pts[i + 1].y - n.y, z)); v.Add(new Vector3(pts[i + 1].x + n.x, pts[i + 1].y + n.y, z));
            Tri(v, tr, b, b + 1, b + 2, Vector3.back); Tri(v, tr, b, b + 2, b + 3, Vector3.back);
        }
        var m = new Mesh(); m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
    public static Mesh Fan(IList<Vector2> poly, float z)
    {
        var v = new List<Vector3>(); var tr = new List<int>(); Vector2 c = Vector2.zero; foreach (var p in poly) c += p; c /= poly.Count;
        v.Add(new Vector3(c.x, c.y, z)); foreach (var p in poly) v.Add(new Vector3(p.x, p.y, z));
        for (int i = 0; i < poly.Count; i++) Tri(v, tr, 0, 1 + i, 1 + (i + 1) % poly.Count, Vector3.back);
        var m = new Mesh(); m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }

    /// <summary>Cinta gris rota atravesando el vinilo (extremos en diente de sierra).</summary>
    public static Mesh VinylTape(float z)
    {
        string key = "tape"; if (cache.TryGetValue(key, out var m) && m != null) return m;
        Vector2 p0 = new Vector2(-0.24f, -0.22f), p1 = new Vector2(0.36f, 0.22f); var dir = (p1 - p0).normalized; var nrm = new Vector2(-dir.y, dir.x); float hw = 0.07f; const int K = 6; var poly = new List<Vector2>();
        for (int k = 0; k <= K; k++) { float vv = -hw + 2 * hw * k / K; poly.Add(p0 + nrm * vv + dir * (k % 2 == 0 ? -0.045f : 0.012f)); }
        for (int k = K; k >= 0; k--) { float vv = -hw + 2 * hw * k / K; poly.Add(p1 + nrm * vv + dir * (k % 2 == 0 ? 0.045f : -0.012f)); }
        m = Fan(poly, z); cache[key] = m; return m;
    }
    /// <summary>Destellos blancos curvos del borde del vinilo.</summary>
    public static Mesh VinylArcs(float z)
    {
        string key = "arcs"; if (cache.TryGetValue(key, out var m) && m != null) return m;
        float[,] sp = { { 5.15f, 5.85f }, { -0.28f, 0.28f }, { 1.5f, 1.95f }, { 2.55f, 2.78f }, { 2.98f, 3.3f }, { 3.75f, 3.95f }, { 4.15f, 4.5f }, { 4.7f, 4.88f } };
        var list = new List<Mesh>();
        for (int a = 0; a < sp.GetLength(0); a++)
        {
            var pts = new List<Vector2>(); for (int i = 0; i <= 8; i++) { float t = Mathf.Lerp(sp[a, 0], sp[a, 1], i / 8f); pts.Add(HeartC + (HeartPt(t) - HeartC) * 0.86f); }
            list.Add(Ribbon(pts, 0.014f, z));
        }
        m = Merge(list); cache[key] = m; return m;
    }
    public static Mesh Merge(List<Mesh> list)
    {
        var ci = new CombineInstance[list.Count]; for (int i = 0; i < list.Count; i++) { ci[i].mesh = list[i]; ci[i].transform = Matrix4x4.identity; }
        var m = new Mesh(); m.CombineMeshes(ci, true, false); m.RecalculateBounds(); return m;
    }

    public static GameObject MeshObj(Transform p, string n, Mesh mesh, Material mat, Vector3 pos, Vector3 scale)
    {
        var g = new GameObject(n); g.transform.SetParent(p, false); g.transform.localPosition = pos; g.transform.localScale = scale;
        g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g;
    }
    /// <summary>Cilindro entre dos puntos (ramas, cintas).</summary>
    public static GameObject Limb(Transform p, Vector3 a, Vector3 b, float r, Material m)
    {
        var d = b - a; var g = U.Cyl(p, (a + b) * 0.5f, r, d.magnitude, m, false); g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, d.normalized); return g;
    }
    public static GameObject Ell(Transform p, Vector3 pos, Vector3 size, Material m, Quaternion? rot = null)
    {
        var g = U.Sph(p, pos, 0.5f, m, false); g.transform.localScale = size; if (rot.HasValue) g.transform.localRotation = rot.Value; return g;
    }
}

// ─────────────── comportamientos pequeños ───────────────
public class RNSwing : MonoBehaviour
{
    public Vector3 axis = Vector3.forward; public float amp = 6f, speed = 1.5f, phase; Quaternion q0;
    void Awake() { q0 = transform.localRotation; }
    void Update() { transform.localRotation = q0 * Quaternion.AngleAxis(Mathf.Sin(Time.time * speed + phase) * amp, axis); }
}
public class RNBob : MonoBehaviour
{
    public float amp = 0.12f, speed = 2f, phase, yaw = 0f; Vector3 p0;
    void Awake() { p0 = transform.localPosition; }
    void Update() { transform.localPosition = p0 + Vector3.up * Mathf.Sin(Time.time * speed + phase) * amp; if (yaw != 0) transform.Rotate(0, yaw * Time.deltaTime, 0, Space.Self); }
}
/// <summary>Pantalla gigante que cambia de imagen cada pocos segundos (con un pequeño parpadeo).</summary>
public class RNScreen : MonoBehaviour
{
    public Renderer rend; public List<Texture2D> texs; public float period = 3.4f; float t; int idx; Material mat;
    void Start() { if (rend == null || texs == null || texs.Count == 0) { enabled = false; return; } idx = Random.Range(0, texs.Count); t = Random.value * period; mat = rend.material; Apply(); }
    void Apply() { var tx = texs[idx]; mat.mainTexture = tx; if (mat.HasProperty("_EmissionMap")) mat.SetTexture("_EmissionMap", tx); }
    void Update()
    {
        t += Time.deltaTime; if (t >= period) { t = 0; idx = (idx + 1) % texs.Count; Apply(); }
        if (mat != null && mat.HasProperty("_EmissionColor")) { float f = t < 0.18f ? (Mathf.FloorToInt(t * 40f) % 2 == 0 ? 0.35f : 1.4f) : 0.95f; mat.SetColor("_EmissionColor", Color.white * f); }
    }
}
/// <summary>Lluvia nocturna que sigue a la cámara.</summary>
public class RNRain : MonoBehaviour
{
    ParticleSystem ps; Transform cam;
    void Start()
    {
        ps = gameObject.AddComponent<ParticleSystem>(); var main = ps.main; main.loop = true; main.startLifetime = 0.8f; main.startSpeed = 0f; main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f); main.maxParticles = 900; main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startColor = new Color(0.82f, 0.86f, 1f, 0.32f); var em = ps.emission; em.rateOverTime = 1000;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(40, 1, 44); sh.position = new Vector3(0, 20, 6);
        var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World; vel.y = new ParticleSystem.MinMaxCurve(-40f); vel.x = new ParticleSystem.MinMaxCurve(-1.5f);
        var rd = ps.GetComponent<ParticleSystemRenderer>(); rd.renderMode = ParticleSystemRenderMode.Stretch; rd.lengthScale = 5f; rd.velocityScale = 0.02f; rd.sharedMaterial = Pal.Sprite(RNTex.Dot(), Color.white);
    }
    void LateUpdate() { if (cam == null) { var c = Camera.main; if (c != null) cam = c.transform; } if (cam != null) transform.position = new Vector3(cam.position.x, 0, cam.position.z); }
}
