using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ═══════════════════════════════════════════════════════════════════════════
//  NIVEL 4 · utilería: materiales, rocas flotantes, árboles secos, moños, obstáculos
//  (cigarros, relojes de arena, encendedores), llaves, corazón de piedra, reloj, portal.
// ═══════════════════════════════════════════════════════════════════════════
public static class HRMats
{
    public static Material bark, deck, glow, dash, rock, crystal, glass, satin, satinDeep, gold, chain, cigPaper, ember, ash, crack, plum, ledOff, ledRed, ledGreen, lighter, clockFace, checker, sand, wire;
    public static void Init()
    {
        if (bark != null && deck != null && crystal != null) return;
        bark = Pal.Textured(HRTex.Bark(), 0.18f); Pal.TwoSided(bark);
        deck = Pal.Textured(HRTex.Deck(), 0.32f); Pal.TwoSided(deck);
        glow = Pal.Glow(Pal.PinkHot, 2.6f); dash = Pal.Glow(Pal.H("#FFE0F0"), 2.0f);
        rock = Pal.Textured(HRTex.Rock(), 0.12f); Pal.TwoSided(rock);
        crystal = Pal.Textured(HRTex.Crystal(), 0.85f); Pal.TwoSided(crystal);
        glass = Pal.Glass(new Color(0.9f, 0.75f, 1f, 0.22f));
        satin = Pal.NewLit(Pal.PinkHot, 0.8f); satinDeep = Pal.NewLit(Pal.H("#C82A7A"), 0.7f);
        gold = Pal.NewLit(Pal.Gold, 0.92f);
        chain = Pal.Textured(HRTex.Chain(), 0.5f);
        cigPaper = Pal.Textured(HRTex.CigPaper(), 0.35f); Pal.TwoSided(cigPaper);
        ember = Pal.Glow(Pal.H("#FF6A3D"), 3.6f); ash = Pal.NewLit(Pal.H("#4A4350"), 0.1f);
        crack = Pal.NewLit(Pal.H("#FF3A8A"), 0.3f, 1.9f); plum = Pal.NewLit(Pal.H("#1D1128"), 0.55f);
        ledOff = Pal.Textured(HRTex.HeartLed(Pal.H("#FF2A55"), 0.12f), 0.3f);
        ledRed = Pal.Textured(HRTex.HeartLed(Pal.H("#FF2A55"), 1f), 0.3f, null, 1.5f);
        ledGreen = Pal.Textured(HRTex.HeartLed(Pal.H("#5CFF9A"), 1f), 0.3f, null, 1.5f);
        lighter = Pal.Textured(HRTex.LighterBody(), 0.6f);
        clockFace = Pal.Textured(HRTex.ClockFace(), 0.3f); Pal.TwoSided(clockFace);
        var ck = HRTex.Checker(); checker = Pal.Textured(ck, 0.3f, new Vector2(2, 1));
        sand = Pal.NewLit(Pal.H("#FF8FCB"), 0.9f, 0.9f); wire = Pal.NewLit(Pal.H("#2B2036"), 0.5f);
    }
}

public class HRHazard : MonoBehaviour
{
    public RaceManager rm; public int kind; public float cooldown; public GameObject visual;
    void OnTriggerEnter(Collider c) { if (cooldown > 0 || rm == null || c.GetComponentInParent<VehicleController>() == null) return; rm.Hit(this); }
}
public class HRKey : MonoBehaviour
{
    public RaceManager rm; public int index; bool taken; float t;
    void OnTriggerEnter(Collider c) { if (!taken && rm != null && c.GetComponentInParent<VehicleController>() != null) { taken = true; rm.Collect(this); gameObject.SetActive(false); } }
    void Update() { t -= Time.deltaTime; if (t <= 0 && !taken && Time.timeScale > 0 && rm != null) { t = 2.4f; AudioManager.I.Sfx("ping", 0.7f, 1f, transform.position); if (rm.CarNear(transform.position, 55f)) UIManager.I.Cue("ping de llave cercana", 1.2f); } }
}
public class HRHeartPickup : MonoBehaviour
{
    public RaceManager rm; bool taken;
    void OnTriggerEnter(Collider c) { if (!taken && rm != null && c.GetComponentInParent<VehicleController>() != null) { taken = true; rm.Heal(); gameObject.SetActive(false); } }
}
public class HRFlicker : MonoBehaviour
{
    Vector3 s0; float ph; void Start() { s0 = transform.localScale; ph = Random.value * 10f; }
    void Update() { float k = 1f + 0.12f * Mathf.Sin(Time.time * 17f + ph) + 0.08f * Mathf.Sin(Time.time * 29f + ph * 2); transform.localScale = new Vector3(s0.x * (2 - k), s0.y * k, s0.z * (2 - k)); }
}
public class HRClock : MonoBehaviour
{
    public Transform minute, second, hour;
    public void Set(float elapsed, float limit)
    {
        if (second) second.localRotation = Quaternion.Euler(0, 0, -Mathf.Floor(elapsed) * 6f);
        if (minute) minute.localRotation = Quaternion.Euler(0, 0, -elapsed / limit * 360f);
        if (hour) hour.localRotation = Quaternion.Euler(0, 0, -elapsed / limit * 30f - 40f);
    }
}
public class HRBob : MonoBehaviour { public float amp = 0.5f, speed = 0.6f, spin = 0f; Vector3 p0; float ph; void Start() { p0 = transform.localPosition; ph = Random.value * 6.28f; } void Update() { transform.localPosition = p0 + Vector3.up * Mathf.Sin(Time.time * speed + ph) * amp; if (spin != 0) transform.Rotate(0, spin * Time.deltaTime, 0, Space.Self); } }

/// <summary>Corazón gigante de roca rosa: late, se agrieta con el tiempo y se parte en dos a los 30 s.</summary>
public class HRStone : MonoBehaviour
{
    public Transform left, right; public Light glow; public Material crackMat; public float R; public float split, charge; float shakeT;
    void Update()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * (1.5f + charge * 5f));
        if (crackMat != null) crackMat.SetColor("_EmissionColor", Pal.H("#FF3A8A") * (1.2f + charge * 3.5f + pulse * 1.2f));
        if (glow != null) glow.intensity = 1.5f + charge * 6f + pulse * 1.5f * (0.3f + charge);
        Vector3 sh = charge > 0.8f && split < 0.01f ? Random.insideUnitSphere * 0.04f * R * 0.05f * U.Shake : Vector3.zero; shakeT += Time.deltaTime;
        if (left) { left.localPosition = new Vector3(-split * R * 0.05f, split * R * 0.01f * Mathf.Sin(Time.time * 0.8f), 0) + sh; left.localRotation = Quaternion.Euler(0, 0, split * 3.5f); }
        if (right) { right.localPosition = new Vector3(split * R * 0.05f, -split * R * 0.01f * Mathf.Sin(Time.time * 0.8f), 0) - sh; right.localRotation = Quaternion.Euler(0, 0, -split * 3.5f); }
    }
}

public static class HRProps
{
    static float Rf(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

    // ───────── Ramas y árboles secos con espinas ─────────
    public static void Branch(MB mb, Vector3 p0, Vector3 dir, float len, float r0, int depth, System.Random rnd, int sides)
    {
        int n = 7 + depth; var pts = new Vector3[n]; var rad = new float[n]; Vector3 d = dir.normalized, p = p0;
        for (int i = 0; i < n; i++)
        {
            pts[i] = p; float t = i / (float)(n - 1); rad[i] = Mathf.Lerp(r0, r0 * 0.1f, t);
            d = (d + new Vector3(Rf(rnd, -1, 1), Rf(rnd, -0.5f, 0.6f), Rf(rnd, -1, 1)) * 0.28f).normalized; p += d * len / (n - 1);
        }
        mb.Tube(pts, rad, sides, 0, 3f, 1f);
        if (depth >= 2) for (int i = 2; i < n - 1; i++) if (rnd.NextDouble() < 0.55) mb.Cone(pts[i], new Vector3(Rf(rnd, -1, 1), Rf(rnd, -0.2f, 1), Rf(rnd, -1, 1)), Rf(rnd, 0.35f, 0.8f) * Mathf.Min(1.4f, r0 * 3f), rad[i] * 0.45f, 4, 0);
        if (depth <= 0) return;
        int kids = 2 + rnd.Next(2);
        for (int k = 0; k < kids; k++)
        {
            int at = 2 + rnd.Next(n - 3); Vector3 tan = (pts[Mathf.Min(at + 1, n - 1)] - pts[at]).normalized; Vector3 side = Vector3.Cross(tan, new Vector3(Rf(rnd, -1, 1), Rf(rnd, -0.3f, 0.6f), Rf(rnd, -1, 1))).normalized;
            Vector3 nd = (tan * 0.8f + side * 0.9f + Vector3.up * 0.25f).normalized; Branch(mb, pts[at], nd, len * Rf(rnd, 0.45f, 0.7f), rad[at] * 0.72f, depth - 1, rnd, 5);
        }
    }
    public static void Tree(MB mb, Vector3 root, float h, System.Random rnd)
    {
        Branch(mb, root + Vector3.down * 0.6f, new Vector3(Rf(rnd, -0.25f, 0.25f), 1f, Rf(rnd, -0.25f, 0.25f)), h, h * 0.045f, 3, rnd, 8);
        for (int i = 0; i < 3; i++) Branch(mb, root + Vector3.down * 0.4f, new Vector3(Rf(rnd, -1, 1), 0.15f, Rf(rnd, -1, 1)), h * 0.32f, h * 0.025f, 1, rnd, 5);   // raíces vistas
    }
    public static void Shrub(MB mb, Vector3 root, float h, System.Random rnd)
    {
        for (int i = 0; i < 4; i++) Branch(mb, root, new Vector3(Rf(rnd, -0.8f, 0.8f), 1f, Rf(rnd, -0.8f, 0.8f)), h, h * 0.03f, 1, rnd, 5);
    }

    // ───────── Islas de roca flotante ─────────
    public static GameObject Island(Transform parent, Vector3 c, float topY, float R, int seed, float depthK, MB trees, MB crystals)
    {
        var rnd = new System.Random(seed); int seg = 30; float[] pr = { 0f, 0.42f, 0.8f, 1.0f, 0.97f, 0.86f, 0.68f, 0.5f, 0.34f, 0.2f, 0.1f, 0f }; float[] py = { 0f, 0.0f, 0.0f, -0.04f, -0.18f, -0.34f, -0.6f, -0.88f, -1.2f, -1.5f, -1.8f, -2.1f };
        int nr = pr.Length; var ring = new Vector3[nr, seg + 1]; var uv = new Vector2[nr, seg + 1]; int sd = seed & 255; float depth = R * 0.55f * depthK;
        for (int k = 0; k < nr; k++) for (int j = 0; j <= seg; j++)
            {
                float u = (j % seg) / (float)seg, a = u * Mathf.PI * 2; float nz = HRTex.Fbm(u, k / (float)nr, 7, 4, sd, 3); float rr = R * pr[k] * (1 + 0.28f * (nz - 0.5f) * (k > 0 ? 1 : 0)); float yy = py[k] * depth + (k < 4 ? (nz - 0.5f) * R * 0.12f : (nz - 0.5f) * R * 0.25f);
                ring[k, j] = new Vector3(c.x + Mathf.Cos(a) * rr, topY + yy, c.z + Mathf.Sin(a) * rr); uv[k, j] = new Vector2(u * 3f, k / (float)(nr - 1) * 2f);
            }
        var mb = new MB(1); Vector3 axis = new Vector3(c.x, topY - depth * 0.35f, c.z);
        for (int k = 0; k < nr - 1; k++) for (int j = 0; j < seg; j++)
            {
                Vector3 a = ring[k, j], b = ring[k, j + 1], cc = ring[k + 1, j + 1], d = ring[k + 1, j]; Vector3 mid = (a + b + cc + d) * 0.25f; Vector3 want = mid - axis;
                if (k == 0) { want = Vector3.up; }
                mb.Quad(0, a, b, cc, d, want, uv[k, j], uv[k, j + 1], uv[k + 1, j + 1], uv[k + 1, j]);
            }
        var g = HRGO.Make("Isla", parent, mb.Build("isla"), HRMats.rock);
        // cuarzos rosas en el borde y arbustos / árbol seco en la meseta
        int nc = 3 + rnd.Next(4);
        for (int i = 0; i < nc; i++)
        {
            float a = Rf(rnd, 0, 6.28f), rr = R * Rf(rnd, 0.55f, 0.9f); Vector3 b = new Vector3(c.x + Mathf.Cos(a) * rr, topY + 0.1f, c.z + Mathf.Sin(a) * rr); float hh = Rf(rnd, 1.2f, 3.4f);
            for (int q = 0; q < 3; q++) crystals.Cone(b + new Vector3(Rf(rnd, -0.5f, 0.5f), 0, Rf(rnd, -0.5f, 0.5f)), new Vector3(Rf(rnd, -0.35f, 0.35f), 1, Rf(rnd, -0.35f, 0.35f)), hh * Rf(rnd, 0.5f, 1f), 0.28f * hh * 0.4f, 5, 0);
        }
        int ns = 2 + rnd.Next(4); for (int i = 0; i < ns; i++) { float a = Rf(rnd, 0, 6.28f), rr = R * Rf(rnd, 0.35f, 0.85f); Shrub(trees, new Vector3(c.x + Mathf.Cos(a) * rr, topY, c.z + Mathf.Sin(a) * rr), Rf(rnd, 1.6f, 3.4f), rnd); }
        return g;
    }

    // ───────── Moño de satén ─────────
    public static void Bow(Transform parent, Vector3 pos, Quaternion rot, float s)
    {
        var g = new GameObject("moño"); g.transform.SetParent(parent, false); g.transform.SetPositionAndRotation(pos, rot);
        for (int sd = -1; sd <= 1; sd += 2)
        {
            var loop = U.Sph(g.transform, new Vector3(sd * 0.55f * s, 0, 0), 0.5f, HRMats.satin); loop.transform.localScale = new Vector3(1.25f * s, 0.8f * s, 0.38f * s); loop.transform.localRotation = Quaternion.Euler(0, 0, sd * 18);
            var tail = U.Box(g.transform, new Vector3(sd * 0.28f * s, -0.62f * s, 0.02f * s), new Vector3(0.28f * s, 0.95f * s, 0.06f * s), HRMats.satinDeep, false); tail.transform.localRotation = Quaternion.Euler(0, 0, sd * 16);
        }
        var knot = U.Sph(g.transform, Vector3.zero, 0.5f, HRMats.satinDeep); knot.transform.localScale = new Vector3(0.42f * s, 0.5f * s, 0.4f * s);
    }

    // ───────── Cigarro ─────────
    public static GameObject Cigarette(Transform parent, Vector3 pos, Quaternion rot, RaceManager rm)
    {
        var g = new GameObject("Cigarro"); g.transform.SetParent(parent, false); g.transform.SetPositionAndRotation(pos, rot); float len = 7.6f, r = 0.55f;
        var mb = new MB(1); var pts = new List<Vector3>(); var rad = new List<float>(); for (int i = 0; i <= 8; i++) { pts.Add(new Vector3(0, r, -len / 2 + len * i / 8f)); rad.Add(r); }
        mb.Tube(pts, rad, 16, 0, len, 1f); mb.Cone(new Vector3(0, r, -len / 2), Vector3.back, 0.001f, r, 16, 0); mb.Cone(new Vector3(0, r, len / 2), Vector3.forward, 0.001f, r, 16, 0);
        HRGO.Make("cuerpo", g.transform, mb.Build("cigarro"), HRMats.cigPaper);
        var em = U.Sph(g.transform, new Vector3(0, r, len / 2 + 0.02f), 0.5f, HRMats.ember); em.transform.localScale = new Vector3(r * 1.9f, r * 1.9f, 0.34f);
        var ash = U.Sph(g.transform, new Vector3(0, r, len / 2 - 0.2f), 0.5f, HRMats.ash); ash.transform.localScale = new Vector3(r * 2.05f, r * 2.05f, 0.5f);
        // ceniza suelta y humo
        var sm = new GameObject("humo"); sm.transform.SetParent(g.transform, false); sm.transform.localPosition = new Vector3(0, r + 0.2f, len / 2 + 0.1f); var ps = sm.AddComponent<ParticleSystem>(); var main = ps.main; main.startSize = 2.2f; main.startLifetime = 4f; main.startSpeed = 0.9f; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 30; main.startColor = new Color(0.8f, 0.6f, 0.9f, 0.14f);
        var emi = ps.emission; emi.rateOverTime = 7; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 14; sh.radius = 0.15f; sm.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        var col = ps.colorOverLifetime; col.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.2f), new GradientAlphaKey(0, 1) }); col.color = gr;
        var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 0.3f), new Keyframe(1, 1.6f)));
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Pal.Sprite(Tex.SoftDot());
        var bc = g.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.center = new Vector3(0, r, 0); bc.size = new Vector3(1.4f, 1.4f, len);
        var h = g.AddComponent<HRHazard>(); h.rm = rm; h.kind = 0; h.visual = g; return g;
    }

    // ───────── Reloj de arena "DEADLINE" ─────────
    static void Frustum(MB mb, float y0, float y1, float h0, float h1, Vector3 c)
    {
        Vector3[] b = new Vector3[4], t = new Vector3[4]; float[] sx = { -1, 1, 1, -1 }, sz = { -1, -1, 1, 1 };
        for (int i = 0; i < 4; i++) { b[i] = c + new Vector3(sx[i] * h0, y0, sz[i] * h0); t[i] = c + new Vector3(sx[i] * h1, y1, sz[i] * h1); }
        for (int i = 0; i < 4; i++) { int j = (i + 1) % 4; Vector3 mid = (b[i] + b[j] + t[i] + t[j]) * 0.25f; Vector3 want = new Vector3(mid.x - c.x, 0, mid.z - c.z); mb.Quad(0, b[i], b[j], t[j], t[i], want, new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1)); }
    }
    static void Slab(MB mb, float y0, float y1, float h, Vector3 c)
    {
        Frustum(mb, y0, y1, h, h, c); Vector3[] tp = new Vector3[4]; float[] sx = { -1, 1, 1, -1 }, sz = { -1, -1, 1, 1 };
        for (int i = 0; i < 4; i++) tp[i] = c + new Vector3(sx[i] * h, y1, sz[i] * h); mb.Quad(0, tp[0], tp[1], tp[2], tp[3], Vector3.up, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
        for (int i = 0; i < 4; i++) tp[i] = c + new Vector3(sx[i] * h, y0, sz[i] * h); mb.Quad(0, tp[0], tp[1], tp[2], tp[3], Vector3.down, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
    }
    public static GameObject Hourglass(Transform parent, Vector3 pos, Quaternion rot, RaceManager rm)
    {
        var g = new GameObject("Reloj de arena"); g.transform.SetParent(parent, false); g.transform.SetPositionAndRotation(pos, rot); Vector3 o = Vector3.zero;
        var bs = new MB(1); Frustum(bs, 0, 1.0f, 1.7f, 1.25f, o); Slab(bs, 1.0f, 1.12f, 1.3f, o); Slab(bs, 3.55f, 3.7f, 1.3f, o);   // base oscura y tapa
        HRGO.Make("base", g.transform, bs.Build("base"), HRMats.plum);
        var gl = new MB(1); Frustum(gl, 1.12f, 2.35f, 1.15f, 0.1f, o); Frustum(gl, 2.35f, 3.55f, 0.1f, 1.15f, o); HRGO.Make("cristal", g.transform, gl.Build("cristal"), HRMats.glass);
        var s1 = U.Sph(g.transform, new Vector3(0, 1.15f, 0), 0.5f, HRMats.sand); s1.transform.localScale = new Vector3(1.7f, 0.9f, 1.7f);
        var s2 = U.Sph(g.transform, new Vector3(0, 2.7f, 0), 0.5f, HRMats.sand); s2.transform.localScale = new Vector3(0.9f, 0.4f, 0.9f);
        U.Cyl(g.transform, new Vector3(0, 1.95f, 0), 0.03f, 0.9f, HRMats.sand, false);
        U.Box(g.transform, new Vector3(0, 1.06f, 0), new Vector3(2.35f, 0.06f, 2.35f), HRMats.glow, false);
        U.Label(g.transform, "DEADLINE", new Vector3(0, 0.5f, -1.5f), 0.34f, Pal.H("#FFD6EC")).transform.localRotation = Quaternion.Euler(-10, 0, 0);
        var bc = g.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.center = new Vector3(0, 2f, 0); bc.size = new Vector3(2.8f, 4.2f, 2.8f);
        var h = g.AddComponent<HRHazard>(); h.rm = rm; h.kind = 1; h.visual = g; return g;
    }

    // ───────── Encendedor con llama en forma de corazón ─────────
    public static GameObject Lighter(Transform parent, Vector3 pos, Quaternion rot, RaceManager rm)
    {
        var g = new GameObject("Encendedor"); g.transform.SetParent(parent, false); g.transform.SetPositionAndRotation(pos, rot);
        var body = U.Box(g.transform, new Vector3(0, 1.5f, 0), new Vector3(1.7f, 3.0f, 0.95f), Pal.Lit(Pal.H("#FFD9E7"), 0.6f), false);
        var deco = U.Quad(g.transform, new Vector3(0, 1.5f, -0.485f), new Vector2(1.55f, 2.6f), HRMats.lighter);
        U.Box(g.transform, new Vector3(0, 3.25f, 0), new Vector3(1.45f, 0.75f, 0.85f), HRMats.satinDeep, false);
        var wheel = U.Cyl(g.transform, new Vector3(0.45f, 3.7f, 0), 0.32f, 0.22f, HRMats.gold, false); wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
        U.Box(g.transform, new Vector3(-0.4f, 3.75f, 0), new Vector3(0.5f, 0.25f, 0.7f), HRMats.satin, false);
        var f1 = U.Sph(g.transform, new Vector3(-0.1f, 4.35f, 0), 0.5f, Pal.Glow(Pal.H("#FF2E8A"), 2.8f)); f1.transform.localScale = new Vector3(0.9f, 1.8f, 0.5f); f1.AddComponent<HRFlicker>();
        var f2 = U.Sph(g.transform, new Vector3(-0.1f, 4.15f, -0.05f), 0.5f, Pal.Glow(Pal.H("#FFD0E6"), 3.2f)); f2.transform.localScale = new Vector3(0.5f, 1.1f, 0.3f); f2.AddComponent<HRFlicker>();
        var bc = g.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.center = new Vector3(0, 2.2f, 0); bc.size = new Vector3(1.9f, 4.4f, 1.3f);
        var h = g.AddComponent<HRHazard>(); h.rm = rm; h.kind = 2; h.visual = g; return g;
    }

    // ───────── Corazón 3D inflado (llave, vida y piedra central) ─────────
    public static void HeartMB(MB L, MB Rm, float R, float depth, int S, int K, float noise, bool split)
    {
        var o = new Vector2[S]; for (int j = 0; j < S; j++) { float t = j / (float)S * Mathf.PI * 2; float x = 16 * Mathf.Pow(Mathf.Sin(t), 3), y = 13 * Mathf.Cos(t) - 5 * Mathf.Cos(2 * t) - 2 * Mathf.Cos(3 * t) - Mathf.Cos(4 * t); o[j] = new Vector2(x / 16f, (y + 2.5f) / 16f); }
        System.Func<float, float, float> hz = (rho, nz) => depth * R * (0.12f + 0.88f * Mathf.Sqrt(Mathf.Max(0f, 1 - rho * rho))) * (1 + noise * (nz - 0.5f));
        var fr = new Vector3[K + 1, S + 1]; var bk = new Vector3[K + 1, S + 1]; var uv = new Vector2[K + 1, S + 1];
        for (int k = 0; k <= K; k++) for (int j = 0; j <= S; j++)
            {
                Vector2 q = o[j % S] * (1 - k / (float)K); float nz = noise > 0 ? HRTex.Fbm(q.x * 0.5f + 0.5f, q.y * 0.5f + 0.5f, 6, 6, 41, 3) : 0.5f; float z = hz(1 - k / (float)K, nz);
                fr[k, j] = new Vector3(q.x * R, q.y * R, -z); bk[k, j] = new Vector3(q.x * R, q.y * R, z); uv[k, j] = new Vector2(q.x * 0.5f + 0.5f, (q.y + 0.95f) / 1.6f);
            }
        System.Action<Vector3, Vector3, Vector3, Vector3, Vector3, Vector2, Vector2, Vector2, Vector2> add = (a, b, c, d, want, ua, ub, uc, ud) =>
        {
            Vector3 m = (a + b + c + d) * 0.25f; float cx = HRMath.CrackX((m.y / R + 0.95f) / 1.6f) * R; var tgt = (!split || m.x < cx) ? L : Rm; tgt.Quad(0, a, b, c, d, want, ua, ub, uc, ud);
        };
        for (int k = 0; k < K; k++) for (int j = 0; j < S; j++)
            {
                add(fr[k, j], fr[k, j + 1], fr[k + 1, j + 1], fr[k + 1, j], Vector3.back, uv[k, j], uv[k, j + 1], uv[k + 1, j + 1], uv[k + 1, j]);
                add(bk[k, j], bk[k, j + 1], bk[k + 1, j + 1], bk[k + 1, j], Vector3.forward, uv[k, j], uv[k, j + 1], uv[k + 1, j + 1], uv[k + 1, j]);
            }
        for (int j = 0; j < S; j++) { Vector3 outw = new Vector3(o[j].x, o[j].y, 0); add(fr[0, j], fr[0, j + 1], bk[0, j + 1], bk[0, j], outw, uv[0, j], uv[0, j + 1], uv[0, j + 1], uv[0, j]); }
    }

    public static GameObject HeartObject(Transform parent, string name, float R, float depth, Material m, bool noisy)
    {
        var mb = new MB(1); HeartMB(mb, mb, R, depth, 48, 8, noisy ? 0.25f : 0f, false); return HRGO.Make(name, parent, mb.Build(name), m);
    }

    // ───────── Llave con moño de corazón y dije "for me" ─────────
    public static GameObject Key(Transform parent, Vector3 pos, RaceManager rm, int index)
    {
        var g = new GameObject("Llave" + index); g.transform.SetParent(parent, false); g.transform.position = pos; var sc = g.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.radius = 3.4f; var kp = g.AddComponent<HRKey>(); kp.rm = rm; kp.index = index;
        var vis = U.Empty(g.transform, "vis", Vector3.zero); var spin = vis.AddComponent<Spin>(); spin.axis = Vector3.up; spin.speed = 80; vis.AddComponent<HRBob>().amp = 0.35f;
        var bowMat = Pal.NewLit(Pal.H("#FF6FB5"), 0.9f, 0.5f);
        var heart = HeartObject(vis.transform, "moño", 0.8f, 0.22f, bowMat, false); heart.transform.localPosition = new Vector3(0, 1.45f, 0);
        var hole = HeartObject(vis.transform, "hueco", 0.42f, 0.3f, Pal.NewLit(Pal.H("#3A0F2C"), 0.6f), false); hole.transform.localPosition = new Vector3(0, 1.38f, 0);
        var shaft = U.Cyl(vis.transform, new Vector3(0, 0.0f, 0), 0.14f, 2.4f, HRMats.gold); U.Cyl(vis.transform, new Vector3(0, 0.82f, 0), 0.24f, 0.2f, HRMats.gold); U.Cyl(vis.transform, new Vector3(0, 0.6f, 0), 0.2f, 0.12f, HRMats.gold);
        for (int i = 0; i < 3; i++) U.Box(vis.transform, new Vector3(0.28f, -0.9f + i * 0.34f, 0), new Vector3(0.5f, 0.2f, 0.18f), HRMats.gold, false);
        var ringPts = new List<Vector3>(); var ringR = new List<float>(); for (int i = 0; i <= 20; i++) { float a = i / 20f * Mathf.PI * 2; ringPts.Add(new Vector3(Mathf.Cos(a) * 0.38f, 0.1f + Mathf.Sin(a) * 0.38f, 0)); ringR.Add(0.05f); }
        var rm2 = new MB(1); rm2.Tube(ringPts, ringR, 6, 0, 1f); var ring = HRGO.Make("anilla", vis.transform, rm2.Build("anilla"), HRMats.gold); ring.transform.localPosition = new Vector3(0.45f, 0.3f, 0);
        var tag = HeartObject(vis.transform, "dije", 0.38f, 0.25f, HRMats.satin, false); tag.transform.localPosition = new Vector3(0.55f, -0.55f, 0.0f);
        var lb = U.Label(vis.transform, "for\nme", new Vector3(0.55f, -0.52f, -0.12f), 0.11f, Color.white);
        vis.transform.localScale = Vector3.one * 1.5f; U.Lamp(g.transform, Vector3.zero, Pal.H("#FF5FB8"), 3.2f, 16f);
        var ps = g.AddComponent<ParticleSystem>(); var main = ps.main; main.startSize = 0.32f; main.startLifetime = 1.6f; main.startSpeed = 0.6f; main.startColor = new Color(1f, 0.8f, 0.95f, 0.9f); main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 40;
        var emi = ps.emission; emi.rateOverTime = 14; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 1.8f; ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Pal.Sprite(Tex.SoftDot());
        return g;
    }
    public static GameObject HeartPickup(Transform parent, Vector3 pos, RaceManager rm)
    {
        var g = new GameObject("Corazón de vida"); g.transform.SetParent(parent, false); g.transform.position = pos; var sc = g.AddComponent<SphereCollider>(); sc.isTrigger = true; sc.radius = 3.2f; g.AddComponent<HRHeartPickup>().rm = rm;
        var vis = U.Empty(g.transform, "vis", Vector3.zero); vis.AddComponent<Spin>().axis = Vector3.up; vis.AddComponent<HRBob>().amp = 0.3f; var h = HeartObject(vis.transform, "corazon", 1.2f, 0.45f, Pal.NewLit(Pal.H("#FF4FA3"), 0.9f, 0.9f), false); U.Lamp(g.transform, Vector3.zero, Pal.H("#FF4FA3"), 2.6f, 14f); return g;
    }

    // ───────── Corazón de piedra central ─────────
    public static HRStone Stone(Transform parent, Vector3 center, float R)
    {
        var root = new GameObject("Corazón de piedra"); root.transform.SetParent(parent, false); root.transform.position = center; var st = root.AddComponent<HRStone>(); st.R = R;
        var L = new MB(1); var Rr = new MB(1); HeartMB(L, Rr, R, 0.42f, 110, 20, 0.22f, true);
        // gotas rosas que escurren de la parte baja
        var rnd = new System.Random(12); for (int i = 0; i < 16; i++)
        {
            float t = Rf(rnd, 0.62f, 1.38f) * Mathf.PI; float x = 16 * Mathf.Pow(Mathf.Sin(t), 3), y = 13 * Mathf.Cos(t) - 5 * Mathf.Cos(2 * t) - 2 * Mathf.Cos(3 * t) - Mathf.Cos(4 * t); Vector3 b = new Vector3(x / 16f * R, (y + 2.5f) / 16f * R, Rf(rnd, -0.2f, 0.2f) * R * 0.3f);
            float len = Rf(rnd, 0.12f, 0.5f) * R; int np = 7; var pts = new Vector3[np]; var rad = new float[np]; for (int k = 0; k < np; k++) { float tk = k / (float)(np - 1); pts[k] = b + new Vector3(0, -len * tk, 0); rad[k] = Mathf.Lerp(R * 0.022f, R * 0.012f, tk) * (k == np - 1 ? 1.9f : 1f); }
            (b.x < 0 ? L : Rr).Tube(pts, rad, 7, 0, R * 0.2f);
        }
        st.left = HRGO.Make("mitad izquierda", root.transform, L.Build("heartL"), HRMats.crystal).transform; st.right = HRGO.Make("mitad derecha", root.transform, Rr.Build("heartR"), HRMats.crystal).transform;
        // resplandor de la grieta: lámina en zig-zag que solo se ve al abrirse
        var cm = new MB(1); int ns = 44; for (int i = 0; i < ns; i++)
        {
            float v0 = i / (float)ns, v1 = (i + 1) / (float)ns; float y0 = (v0 * 1.6f - 0.95f) * R, y1 = (v1 * 1.6f - 0.95f) * R; float x0 = HRMath.CrackX(v0) * R, x1 = HRMath.CrackX(v1) * R; float d = 0.34f * R;
            cm.Quad(0, new Vector3(x0, y0, -d), new Vector3(x1, y1, -d), new Vector3(x1, y1, d), new Vector3(x0, y0, d), Vector3.right, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
        }
        st.crackMat = Pal.NewLit(Pal.H("#FF3A8A"), 0.3f, 2f); Pal.TwoSided(st.crackMat); HRGO.Make("brillo de la grieta", root.transform, cm.Build("crack"), st.crackMat);
        st.glow = U.Lamp(root.transform, new Vector3(0, 0, 0), Pal.H("#FF3A8A"), 2f, R * 3.2f);
        // destellos
        var ps = root.AddComponent<ParticleSystem>(); var main = ps.main; main.startSize = R * 0.025f; main.startLifetime = 5f; main.startSpeed = R * 0.03f; main.startColor = new Color(1f, 0.78f, 0.93f, 0.9f); main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 200;
        var em = ps.emission; em.rateOverTime = 30; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = R * 1.1f; ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Pal.Sprite(Tex.SoftDot());
        return st;
    }

    // ───────── Reloj vintage rosa ─────────
    public static HRClock Clock(Transform parent, Vector3 localPos, float radius)
    {
        var g = new GameObject("Reloj"); g.transform.SetParent(parent, false); g.transform.localPosition = localPos; var ck = g.AddComponent<HRClock>();
        for (int sd = -1; sd <= 1; sd += 2)
        {
            var face = U.Quad(g.transform, new Vector3(0, 0, sd * 0.1f), new Vector2(radius * 2, radius * 2), HRMats.clockFace, sd < 0 ? Quaternion.identity : Quaternion.Euler(0, 180, 0));
            string[] rn = { "XII", "I", "II", "III", "IIII", "V", "VI", "VII", "VIII", "IX", "X", "XI" };
            for (int i = 0; i < 12; i++) { float a = i * 30f * Mathf.Deg2Rad; Vector3 p = new Vector3(Mathf.Sin(a) * radius * 0.64f * (sd < 0 ? 1 : -1), Mathf.Cos(a) * radius * 0.64f, sd * 0.13f); var l = U.Label(g.transform, rn[i], p, radius * 0.17f, Pal.H("#B0457A")); if (sd > 0) l.transform.localRotation = Quaternion.Euler(0, 180, 0); }
        }
        U.Label(g.transform, "VINTAGE CLOCK", new Vector3(0, radius * 0.3f, -0.13f), radius * 0.06f, Pal.H("#C46A94")); U.Label(g.transform, "Design & Development", new Vector3(0, -radius * 0.28f, -0.13f), radius * 0.05f, Pal.H("#C46A94"));
        Func3 mk = (name, w, l, color) => { var piv = U.Empty(g.transform, name, new Vector3(0, 0, 0)); U.Box(piv.transform, new Vector3(0, l * 0.5f - l * 0.12f, 0), new Vector3(w, l, 0.12f), color, false); return piv.transform; };
        ck.hour = mk("hora", radius * 0.09f, radius * 0.45f, HRMats.satinDeep); ck.minute = mk("minuto", radius * 0.07f, radius * 0.72f, HRMats.satin); ck.second = mk("segundero", radius * 0.025f, radius * 0.8f, Pal.Lit(Pal.H("#FF2E8A"), 0.5f));
        U.Sph(g.transform, Vector3.zero, radius * 0.07f, HRMats.gold); return ck;
    }
    delegate Transform Func3(string name, float w, float l, Material color);

    // ───────── Semáforo de corazones ─────────
    public static GameObject TrafficLight(Transform parent, Vector3 pos, Quaternion rot, out Renderer[] rs)
    {
        var g = new GameObject("Semáforo de corazones"); g.transform.SetParent(parent, false); g.transform.SetPositionAndRotation(pos, rot); var pk = Pal.NewLit(Pal.H("#F8B5D1"), 0.75f);
        U.Cyl(g.transform, new Vector3(0, 3.2f, 0.3f), 0.26f, 6.4f, pk); U.Cyl(g.transform, new Vector3(0, 0.15f, 0.3f), 0.5f, 0.3f, pk);
        U.Box(g.transform, new Vector3(0, 7.8f, 0), new Vector3(1.7f, 4.9f, 1.15f), pk, false);
        rs = new Renderer[3];
        for (int i = 0; i < 3; i++)
        {
            float y = 9.2f - i * 1.5f; var q = U.Quad(g.transform, new Vector3(0, y, -0.585f), new Vector2(1.18f, 1.18f), HRMats.ledOff); rs[i] = q.GetComponent<Renderer>();
            U.Box(g.transform, new Vector3(0, y + 0.72f, -0.8f), new Vector3(1.5f, 0.1f, 0.6f), pk, false); U.Box(g.transform, new Vector3(-0.72f, y, -0.8f), new Vector3(0.1f, 1.3f, 0.6f), pk, false); U.Box(g.transform, new Vector3(0.72f, y, -0.8f), new Vector3(0.1f, 1.3f, 0.6f), pk, false);
        }
        for (int i = 0; i < 2; i++) { var w = U.Cyl(g.transform, new Vector3(0.6f + i * 0.2f, 5.3f - i * 0.4f, 0.55f), 0.05f, 2.6f, HRMats.wire); w.transform.localRotation = Quaternion.Euler(0, 0, 22 + i * 14); }
        return g;
    }

    // ───────── Farola de rama con orbe y moño ─────────
    public static void LampPost(MB mb, Transform glowParent, Vector3 baseP, Vector3 lean, float h, System.Random rnd, List<Vector3> lampPositions)
    {
        int n = 9; var pts = new Vector3[n]; var rad = new float[n]; Vector3 p = baseP;
        for (int i = 0; i < n; i++) { float t = i / (float)(n - 1); Vector3 d = Vector3.up + lean * (t * t * 1.4f) + new Vector3(Mathf.Sin(t * 7 + baseP.x) * 0.08f, 0, Mathf.Cos(t * 6 + baseP.z) * 0.08f); pts[i] = p; rad[i] = Mathf.Lerp(0.3f, 0.12f, t); p += d.normalized * h / (n - 1); }
        mb.Tube(pts, rad, 8, 0, 3f); Vector3 top = pts[n - 1];
        var orb = U.Sph(glowParent, top + Vector3.down * 0.45f, 0.5f, Pal.Glow(Pal.H("#FFB4DC"), 2.6f)); orb.transform.localScale = Vector3.one * 0.95f; lampPositions.Add(top + Vector3.down * 0.45f);
        var halo = U.Sph(glowParent, top + Vector3.down * 0.45f, 0.5f, Pal.Glow(Pal.H("#FF5FB8"), 0.8f)); halo.transform.localScale = Vector3.one * 1.3f; var hr = halo.GetComponent<Renderer>(); hr.sharedMaterial = Pal.Glass(new Color(1f, 0.4f, 0.75f, 0.22f));
        mb.Cone(top + Vector3.up * 0.05f, Vector3.up, 0.5f, 0.12f, 5, 0);
        for (int i = 3; i < n - 1; i++) if (rnd.NextDouble() < 0.6) mb.Cone(pts[i], new Vector3((float)rnd.NextDouble() * 2 - 1, 0.3f, (float)rnd.NextDouble() * 2 - 1), 0.45f, 0.06f, 4, 0);
        Bow(glowParent, pts[3] + new Vector3(0, 0, 0), Quaternion.Euler(0, (float)rnd.NextDouble() * 360, 0), 1.0f);
    }

    // ───────── Cadena colgante ─────────
    public static void ChainHang(Transform parent, Vector3 top, float len)
    {
        var m = new Material(HRMats.chain); m.mainTextureScale = new Vector2(1, len * 1.2f);
        var c = U.Cyl(parent, top + Vector3.down * len / 2, 0.14f, len, m, false); c.transform.rotation = Quaternion.identity;
    }
}
