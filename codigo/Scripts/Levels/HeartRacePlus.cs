using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ═══════════════════════════════════════════════════════════════════════════
//  NIVEL 4 · extras: auto clásico crema (descapotable de los años 60), corazones de LED que se
//  rompen, estrella de inmunidad.  Todo procedural, sin marcas ni emblemas.
// ═══════════════════════════════════════════════════════════════════════════
public static class HRCar
{
    static GameObject Bx(Transform p, Vector3 pos, Vector3 sz, Material m, Vector3 euler = default(Vector3))
    { var g = U.Box(p, pos, sz, m, false); g.transform.localRotation = Quaternion.Euler(euler); return g; }
    static GameObject Ell(Transform p, Vector3 pos, Vector3 scale, Material m)
    { var g = U.Sph(p, pos, 0.5f, m, false); g.transform.localScale = scale; return g; }

    /// <summary>Descapotable clásico crema con parachoques cromados, llantas de cara blanca y parabrisas bajo. Frente = +Z.</summary>
    public static Transform Roadster(Transform parent)
    {
        var root = U.Empty(parent, "ArivelleCar", Vector3.zero).transform;
        var cream = Pal.NewLit(Pal.H("#F1E8CE"), 0.88f, 0.22f); var creamD = Pal.NewLit(Pal.H("#D9CDAE"), 0.8f); var chrome = Pal.NewLit(Pal.H("#E6E9F0"), 0.97f);
        var leather = Pal.NewLit(Pal.H("#7A4C34"), 0.45f); var leatherD = Pal.NewLit(Pal.H("#5E3926"), 0.4f); var dark = Pal.NewLit(Pal.H("#14101A"), 0.35f);
        var white = Pal.NewLit(Pal.H("#F7F4EA"), 0.5f); var lens = Pal.Glow(Pal.H("#FFF4D6"), 3f); var tail = Pal.Glow(Pal.H("#FF2A3C"), 2.4f);
        var glass = Pal.Glass(new Color(0.82f, 0.9f, 1f, 0.26f)); var pink = Pal.NewLit(Pal.H("#FF7FB6"), 0.6f);

        // carrocería: bajos, cuerpo, capó largo, cajuela y cabina abierta
        Bx(root, new Vector3(0, 0.3f, 0), new Vector3(1.66f, 0.2f, 4.3f), dark);
        Bx(root, new Vector3(0, 0.62f, 0), new Vector3(1.84f, 0.4f, 4.5f), cream);
        Bx(root, new Vector3(0, 0.86f, 1.45f), new Vector3(1.7f, 0.14f, 1.6f), cream); Ell(root, new Vector3(0, 0.9f, 1.45f), new Vector3(1.0f, 0.12f, 1.5f), cream);
        Bx(root, new Vector3(0, 0.88f, -1.55f), new Vector3(1.7f, 0.16f, 1.2f), cream); Ell(root, new Vector3(0, 0.93f, -1.55f), new Vector3(1.2f, 0.12f, 1.1f), cream);
        Bx(root, new Vector3(0, 0.9f, -0.82f), new Vector3(1.7f, 0.12f, 0.45f), creamD);                       // cubierta del asiento trasero
        for (int s = -1; s <= 1; s += 2)
        {
            Bx(root, new Vector3(s * 0.86f, 0.93f, -0.1f), new Vector3(0.1f, 0.3f, 1.7f), cream);                  // puertas
            Bx(root, new Vector3(s * 0.87f, 1.095f, -0.1f), new Vector3(0.12f, 0.03f, 1.74f), chrome);
            Bx(root, new Vector3(s * 0.935f, 0.64f, 0f), new Vector3(0.02f, 0.03f, 3.3f), chrome);                 // moldura lateral
            Bx(root, new Vector3(s * 0.915f, 0.96f, -0.5f), new Vector3(0.03f, 0.04f, 0.2f), chrome);              // manija
            for (int w = 0; w < 2; w++)                                                                              // salientes de guardabarros
            { float z = w == 0 ? 1.3f : -1.3f; Ell(root, new Vector3(s * 0.8f, 0.66f, z), new Vector3(0.5f, 0.78f, 1.85f), cream); }
        }
        // frente: parrilla, faros, parachoques con topes, moño rosa
        Bx(root, new Vector3(0, 0.62f, 2.27f), new Vector3(0.9f, 0.22f, 0.05f), dark);
        Bx(root, new Vector3(0, 0.73f, 2.275f), new Vector3(0.98f, 0.035f, 0.05f), chrome); Bx(root, new Vector3(0, 0.51f, 2.275f), new Vector3(0.98f, 0.035f, 0.05f), chrome);
        for (int i = -3; i <= 3; i++) Bx(root, new Vector3(i * 0.12f, 0.62f, 2.29f), new Vector3(0.02f, 0.18f, 0.03f), chrome);
        for (int s = -1; s <= 1; s += 2)
        {
            U.Sph(root, new Vector3(s * 0.62f, 0.8f, 2.05f), 0.19f, chrome, false); U.Sph(root, new Vector3(s * 0.62f, 0.8f, 2.12f), 0.145f, lens, false);
            U.Sph(root, new Vector3(s * 0.58f, 0.37f, 2.36f), 0.085f, chrome, false); U.Sph(root, new Vector3(s * 0.58f, 0.37f, -2.36f), 0.085f, chrome, false);
            Bx(root, new Vector3(s * 0.7f, 0.82f, -2.27f), new Vector3(0.24f, 0.1f, 0.05f), tail); Bx(root, new Vector3(s * 0.7f, 0.72f, -2.27f), new Vector3(0.24f, 0.03f, 0.06f), chrome);
            Cy(root, new Vector3(s * 0.55f, 0.28f, -2.3f), 0.05f, 0.3f, chrome).transform.localRotation = Quaternion.Euler(90, 0, 0);     // escapes
        }
        Bx(root, new Vector3(0, 0.38f, 2.3f), new Vector3(1.9f, 0.11f, 0.15f), chrome); Bx(root, new Vector3(0, 0.38f, -2.3f), new Vector3(1.9f, 0.11f, 0.15f), chrome);
        Bx(root, new Vector3(-0.05f, 0.97f, 2.0f), new Vector3(0.12f, 0.05f, 0.1f), pink, new Vector3(0, 0, 18)); Bx(root, new Vector3(0.09f, 0.97f, 2.0f), new Vector3(0.12f, 0.05f, 0.1f), pink, new Vector3(0, 0, -18));
        U.Sph(root, new Vector3(0.02f, 0.97f, 2.0f), 0.045f, pink, false);                                                                  // moño sobre el capó

        // parabrisas bajo con marco cromado
        Bx(root, new Vector3(0, 1.2f, 0.78f), new Vector3(1.55f, 0.46f, 0.014f), glass, new Vector3(-24, 0, 0));
        for (int s = -1; s <= 1; s += 2) Bx(root, new Vector3(s * 0.79f, 1.2f, 0.78f), new Vector3(0.045f, 0.52f, 0.045f), chrome, new Vector3(-24, 0, 0));
        Bx(root, new Vector3(0, 1.43f, 0.68f), new Vector3(1.6f, 0.04f, 0.05f), chrome, new Vector3(-24, 0, 0)); Bx(root, new Vector3(0, 0.99f, 0.88f), new Vector3(1.7f, 0.1f, 0.22f), cream);
        Bx(root, new Vector3(0, 0.99f, 0.76f), new Vector3(1.62f, 0.035f, 0.03f), chrome);
        // retrovisor
        Bx(root, new Vector3(-0.92f, 1.08f, 0.8f), new Vector3(0.12f, 0.08f, 0.04f), chrome);

        // interior: asientos de cuero, tablero, volante
        Bx(root, new Vector3(0, 0.84f, -0.3f), new Vector3(1.38f, 0.12f, 0.55f), leather); Bx(root, new Vector3(0, 1.08f, -0.64f), new Vector3(1.38f, 0.46f, 0.12f), leather, new Vector3(-8, 0, 0));
        Bx(root, new Vector3(0, 1.08f, -0.64f), new Vector3(1.3f, 0.02f, 0.13f), leatherD); Bx(root, new Vector3(0, 0.88f, -1.15f), new Vector3(1.34f, 0.1f, 0.4f), leatherD);
        Bx(root, new Vector3(0, 0.92f, 0.62f), new Vector3(1.64f, 0.16f, 0.24f), leatherD);
        for (int i = -1; i <= 1; i += 2) { var d = Cy(root, new Vector3(i * 0.3f, 1.02f, 0.56f), 0.07f, 0.02f, chrome); d.transform.localRotation = Quaternion.Euler(-70, 0, 0); }
        var col = Cy(root, new Vector3(0, 0.98f, 0.45f), 0.025f, 0.4f, dark); col.transform.localRotation = Quaternion.Euler(-60, 0, 0);
        var wheel = Cy(root, new Vector3(0, 1.08f, 0.5f), 0.2f, 0.04f, Pal.NewLit(Pal.H("#E8D9B4"), 0.7f)); wheel.name = "steer"; wheel.transform.localRotation = Quaternion.Euler(-60, 0, 0);
        U.Cyl(wheel.transform, Vector3.zero, 0.05f, 0.06f, chrome, false);

        // ruedas con llanta de cara blanca y tapacubos cromado
        for (int i = 0; i < 4; i++)
        {
            float sx = i % 2 == 0 ? -0.93f : 0.93f, z = i < 2 ? 1.3f : -1.3f; int sg = i % 2 == 0 ? -1 : 1;
            var w = Cy(root, new Vector3(sx, 0.38f, z), 0.38f, 0.28f, Pal.NewLit(Pal.H("#0D0912"), 0.3f)); w.name = "wheel" + i; w.transform.localRotation = Quaternion.Euler(0, 0, 90);
            U.Cyl(w.transform, new Vector3(0, 0, 0), 0.3f, 0.292f, white, false);
            U.Cyl(w.transform, new Vector3(0, 0, 0), 0.25f, 0.3f, Pal.NewLit(Pal.H("#0D0912"), 0.3f), false);
            U.Cyl(w.transform, new Vector3(0, sg > 0 ? -0.146f : 0.146f, 0), 0.19f, 0.03f, chrome, false);
            U.Cyl(w.transform, new Vector3(0, sg > 0 ? -0.162f : 0.162f, 0), 0.055f, 0.03f, Pal.NewLit(Pal.H("#C23A5E"), 0.6f), false);
        }
        // colisión + faros
        var bc = root.gameObject.AddComponent<CapsuleCollider>(); bc.direction = 2; bc.radius = 0.6f; bc.height = 4.2f; bc.center = new Vector3(0, 0.62f, 0);   // cápsula: resbala por paredes y juntas sin trabarse
        for (int s = -1; s <= 1; s += 2) { var l = U.Lamp(root, new Vector3(s * 0.62f, 0.85f, 2.2f), Pal.H("#FFF1D8"), 5f, 45f, LightType.Spot); l.spotAngle = 55; l.transform.localRotation = Quaternion.Euler(6, 0, 0); }
        return root;
    }
    static GameObject Cy(Transform p, Vector3 pos, float r, float h, Material m) => U.Cyl(p, pos, r, h, m, false);
}

public static class HRTex2
{
    static float Hs(int x, int y, int s) { unchecked { int h = x * 374761393 + y * 668265263 + s * 1274126177; h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; return (h & 0xffff) / 65535f; } }
    static float Zig(float v) { return Mathf.Sin(v * 17f) * 0.045f + Mathf.Sin(v * 41f) * 0.02f; }
    /// <summary>Corazón de LED partido: grieta oscura y la mitad derecha apagándose. dead = ya sin luz.</summary>
    public static Texture2D HeartLedBroken(bool dead)
    {
        return HRTex.Make(128, 128, (u, v) =>
        {
            float X = (u - 0.5f) * 2.5f, Y = (v - 0.5f) * 2.5f; float f = Mathf.Pow(X * X + Y * Y - 1, 3) - X * X * Y * Y * Y; bool inside = f <= 0;
            float cx = 0.5f + Zig(v); float dc = u - cx; bool crack = Mathf.Abs(dc) < 0.014f;
            float dot = (Mathf.Abs(Mathf.Repeat(u * 34, 1) - 0.5f) < 0.36f && Mathf.Abs(Mathf.Repeat(v * 34, 1) - 0.5f) < 0.36f) ? 1f : 0.35f;
            float k = dead ? 0.1f : (dc > 0 ? 0.35f : 0.9f); Color on = Pal.H("#FF2A55");
            Color bg = Color.Lerp(Pal.H("#2B0912"), on, 0.08f * k); Color c = inside ? Color.Lerp(bg, on, dot * k) : bg * 0.8f; if (inside && crack) c = Pal.H("#0B0307"); c.a = 1; return c;
        }, false, true);
    }
    /// <summary>Purpurina azul-lila con destellos de cuatro puntas (estrella de inmunidad).</summary>
    public static Texture2D StarGlitter()
    {
        return HRTex.Make(128, 128, (u, v) =>
        {
            Color a = Pal.H("#8FB6FF"), b = Pal.H("#C9A4FF"), c = Pal.H("#FFB8E6"); float g = Mathf.Clamp01(u * 0.6f + v * 0.4f + (Hs((int)(u * 9), (int)(v * 9), 3) - 0.5f) * 0.25f);
            Color col = g < 0.5f ? Color.Lerp(a, b, g * 2f) : Color.Lerp(b, c, (g - 0.5f) * 2f);
            int px = Mathf.FloorToInt(u * 32), py = Mathf.FloorToInt(v * 32); float h = Hs(px, py, 9); if (h > 0.86f) { float du = Mathf.Abs(Mathf.Repeat(u * 32, 1) - 0.5f), dv = Mathf.Abs(Mathf.Repeat(v * 32, 1) - 0.5f); float sp = Mathf.Max(0, 1 - Mathf.Min(du, dv) * 10f) * Mathf.Max(0, 1 - Mathf.Max(du, dv) * 2.4f); col = Color.Lerp(col, Color.white, Mathf.Clamp01(sp + 0.35f)); }
            col.a = 1; return col;
        }, true, true);
    }
}

public static class HRStarGeo
{
    /// <summary>Estrella gordita de cinco puntas con borde biselado (cara delantera hacia -Z).</summary>
    public static Mesh Build(float R, float depth)
    {
        float r = R * 0.5f; var V = new List<Vector3>(); var UV = new List<Vector2>(); var T = new List<int>(); int n = 10;
        Vector3 P(int i, float rad, float z) { float a = Mathf.PI * 0.5f + i * Mathf.PI * 2f / n; return new Vector3(Mathf.Cos(a) * rad, Mathf.Sin(a) * rad, z); }
        // anillos: borde (z=0), hombro (z=-0.55d), cima (z=-d)
        var rim = new int[n]; var sh = new int[n]; var topC = V.Count; V.Add(new Vector3(0, 0, -depth)); UV.Add(new Vector2(0.5f, 0.5f));
        for (int i = 0; i < n; i++) { float rad = (i % 2 == 0) ? R : r; var p = P(i, rad, 0); rim[i] = V.Count; V.Add(p); UV.Add(new Vector2(p.x / (2 * R) + 0.5f, p.y / (2 * R) + 0.5f)); }
        for (int i = 0; i < n; i++) { float rad = ((i % 2 == 0) ? R : r) * 0.72f; var p = P(i, rad, -depth * 0.78f); sh[i] = V.Count; V.Add(p); UV.Add(new Vector2(p.x / (2 * R) + 0.5f, p.y / (2 * R) + 0.5f)); }
        int back = V.Count; V.Add(new Vector3(0, 0, depth)); UV.Add(new Vector2(0.5f, 0.5f)); var bsh = new int[n];
        for (int i = 0; i < n; i++) { float rad = ((i % 2 == 0) ? R : r) * 0.72f; var p = P(i, rad, depth * 0.78f); bsh[i] = V.Count; V.Add(p); UV.Add(new Vector2(p.x / (2 * R) + 0.5f, p.y / (2 * R) + 0.5f)); }
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            T.Add(topC); T.Add(sh[i]); T.Add(sh[j]);                         // cima -> hombro
            T.Add(sh[i]); T.Add(rim[i]); T.Add(rim[j]); T.Add(sh[i]); T.Add(rim[j]); T.Add(sh[j]);    // hombro -> borde
            T.Add(back); T.Add(bsh[j]); T.Add(bsh[i]);
            T.Add(bsh[i]); T.Add(rim[j]); T.Add(rim[i]); T.Add(bsh[i]); T.Add(bsh[j]); T.Add(rim[j]);
        }
        var m = new Mesh { name = "estrella" }; m.SetVertices(V); m.SetUVs(0, UV); m.SetTriangles(T, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
}

/// <summary>Estrella mágica: 10 s de inmunidad frente a obstáculos. Reaparece a los 25 s.</summary>
public class HRStarPickup : MonoBehaviour
{
    public RaceManager rm; GameObject vis; bool taken; float respawn;
    static Material mat;
    public static GameObject Make(Transform parent, Vector3 pos, RaceManager rm)
    {
        var g = new GameObject("Estrella de inmunidad"); g.transform.SetParent(parent, false); g.transform.position = pos; var sc = g.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.radius = 3.4f;
        var st = g.AddComponent<HRStarPickup>(); st.rm = rm;
        if (mat == null) { mat = Pal.Textured(HRTex2.StarGlitter(), 0.95f, null, 0.9f); }
        var v = U.Empty(g.transform, "vis", Vector3.zero); st.vis = v; v.AddComponent<Spin>().axis = Vector3.up; v.AddComponent<HRBob>().amp = 0.35f;
        var body = new GameObject("estrella"); body.transform.SetParent(v.transform, false); body.AddComponent<MeshFilter>().sharedMesh = HRStarGeo.Build(1.35f, 0.42f); body.AddComponent<MeshRenderer>().sharedMaterial = mat;
        var halo = U.Sph(v.transform, Vector3.zero, 1.7f, Pal.Glass(new Color(0.7f, 0.8f, 1f, 0.16f)), false);
        var lamp = U.Lamp(g.transform, Vector3.zero, Pal.H("#B8C8FF"), 2.4f, 18f); lamp.shadows = LightShadows.None;
        var ps = g.AddComponent<ParticleSystem>(); var main = ps.main; main.startSize = 0.22f; main.startLifetime = 1.8f; main.startSpeed = 0.6f; main.startColor = new Color(0.85f, 0.9f, 1f, 0.9f); main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = ps.emission; em.rateOverTime = 14; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 1.5f; ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Pal.Sprite(Tex.SoftDot());
        return g;
    }
    void OnTriggerEnter(Collider c)
    {
        if (taken || rm == null || c.GetComponentInParent<VehicleController>() == null) return;
        taken = true; vis.SetActive(false); respawn = 25f; rm.Star();
    }
    void Update() { if (taken) { respawn -= Time.deltaTime; if (respawn <= 0) { taken = false; vis.SetActive(true); } } }
}

// ═══════════════════════════════════════════════════════════════════════════
//  Pantalla de terror: negro total, inversión de colores, destello rojo
// ═══════════════════════════════════════════════════════════════════════════
public class HROverlay : MonoBehaviour
{
    UnityEngine.UI.Image black, red, inv; bool hasInv;
    static UnityEngine.UI.Image Layer(Transform p, string n)
    {
        var g = new GameObject(n, typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image)); g.transform.SetParent(p, false);
        var im = g.GetComponent<UnityEngine.UI.Image>(); im.raycastTarget = false; im.color = Color.clear; var rt = im.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; return im;
    }
    public static HROverlay Create()
    {
        var g = new GameObject("PantallaTerror"); var cv = g.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 900; var o = g.AddComponent<HROverlay>();
        o.inv = Layer(g.transform, "invertir"); o.red = Layer(g.transform, "rojo"); o.black = Layer(g.transform, "negro");
        var sh = Resources.Load<Shader>("YSPSInvert"); if (sh != null) { o.inv.material = new Material(sh); o.hasInv = true; }
        o.inv.color = Color.white; o.inv.enabled = false; return o;
    }
    public void Black(float a) { black.color = new Color(0, 0, 0, Mathf.Clamp01(a)); }
    public void Red(float a) { red.color = new Color(0.8f, 0.02f, 0.08f, Mathf.Clamp01(a)); }
    public void Invert(bool on) { if (hasInv) inv.enabled = on; else { inv.enabled = on; } }   // sin el shader se vería un destello blanco: solo se usa si existe
    public bool CanInvert { get { return hasInv; } }
}

// ═══════════════════════════════════════════════════════════════════════════
//  Detalles de pista estilo carrera arcade: pianos rojos y crema, flechas luminosas, arcos de luz que parpadean
// ═══════════════════════════════════════════════════════════════════════════
public class HRFlickerR : MonoBehaviour
{
    Renderer[] rs; float t, nextT; bool off;
    void Awake() { rs = GetComponentsInChildren<Renderer>(); nextT = Random.Range(0.5f, 4f); }
    void Update()
    {
        t += Time.deltaTime; if (t < nextT) return; t = 0; off = !off && Random.value < 0.5f; nextT = off ? Random.Range(0.05f, 0.18f) : Random.Range(1f, 5f);
        foreach (var r in rs) if (r) r.enabled = !off;
    }
}
public static class HRDetail
{
    public static void Build(Transform world, HeartTrack track, HRSpline sp)
    {
        var red = Pal.NewLit(Pal.H("#E8386A"), 0.5f, 0.25f); var cream = Pal.NewLit(Pal.H("#F6E6D8"), 0.5f, 0.2f); var arrow = Pal.Glow(Pal.H("#7FE3FF"), 2.2f); var pink = Pal.Glow(Pal.H("#FF5FB8"), 2.4f);
        var post = Pal.NewLit(Pal.H("#2A1840"), 0.6f); float hw = HeartTrack.Width * 0.5f; int M = sp.M;
        for (int c = 0; c < M; c++)
        {
            int dg = Mathf.Min(c, M - c); if (dg <= 3) continue;
            for (int s = 0; s < 2; s++)
            {
                var ch = track.chunks[c, s]; float sign = s == 0 ? -1f : 1f;
                for (int k = 0; k < 2; k++)
                {
                    sp.At((c * HRSpline.CK + 0.75f + 1.5f * k) * sp.step, out var p, out var f, out var r);
                    var g = U.Box(world, p + r * (sign * (hw - 0.62f)) + Vector3.up * 0.06f, new Vector3(0.95f, 0.06f, 4.2f), ((c + k + s) % 2 == 0) ? red : cream, false); g.transform.rotation = Quaternion.LookRotation(f, Vector3.up); g.transform.SetParent(ch.t, true); ch.extra.Add(g.GetComponent<Renderer>());
                }
                if (c % 4 == (s == 0 ? 1 : 3))   // flechas luminosas que marcan el camino
                {
                    sp.At((c * HRSpline.CK + 1.5f) * sp.step, out var p, out var f, out var r); var root = new GameObject("flecha").transform; root.SetParent(world, false); root.position = p + r * (sign * 3.3f) + Vector3.up * 0.07f; root.rotation = Quaternion.LookRotation(f, Vector3.up);
                    for (int w = -1; w <= 1; w += 2) { var bx = U.Box(root, new Vector3(w * 0.55f, 0, -0.35f), new Vector3(0.28f, 0.04f, 1.9f), arrow, false); bx.transform.localRotation = Quaternion.Euler(0, w * -32f, 0); ch.extra.Add(bx.GetComponent<Renderer>()); }
                    root.SetParent(ch.t, true);
                }
            }
        }
        // arcos de luz que parpadean a lo largo del circuito
        for (int a = 0; a < 9; a++)
        {
            float sS = (a + 0.5f) / 9f * sp.L; sp.At(sS, out var p, out var f, out var r); var arc = new GameObject("arco de luz").transform; arc.SetParent(world, false); arc.position = p; arc.rotation = Quaternion.LookRotation(new Vector3(f.x, 0, f.z).normalized, Vector3.up);
            float hh = 7.5f, wd = hw + 1.6f;
            for (int sd = -1; sd <= 1; sd += 2) { U.Box(arc, new Vector3(sd * wd, hh * 0.5f, 0), new Vector3(0.45f, hh, 0.45f), post, false); U.Box(arc, new Vector3(sd * (wd - 1.2f), hh * 0.5f, 0.0f), new Vector3(0.12f, hh, 0.12f), pink, false); }
            for (int q = 0; q <= 14; q++) { float t = q / 14f; float x = Mathf.Lerp(-wd, wd, t); float y = hh + Mathf.Sin(t * Mathf.PI) * 2.2f; U.Sph(arc, new Vector3(x, y, 0), 0.28f, (q % 2 == 0) ? pink : arrow, false); }
            var hrt = U.Sph(arc, new Vector3(0, hh + 3.1f, 0), 0.5f, pink, false); hrt.transform.localScale = new Vector3(1.4f, 1.2f, 0.4f);
            if (a % 2 == 0) arc.gameObject.AddComponent<HRFlickerR>();
        }
    }
}
