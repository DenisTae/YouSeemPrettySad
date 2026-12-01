using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ═══════════════════════════════════════════════════════════════════════════
//  NIVEL 4 · la pista: circuito cerrado en forma de corazón hecho de ramas sobre islas flotantes.
//  Cada tramo (9 m) son dos mitades (izq./der.) independientes para poder romperlas.
// ═══════════════════════════════════════════════════════════════════════════
public class HeartTrack
{
    public const float Width = 17f; public HRSpline sp; public Transform root;
    public class Chunk { public Transform t; public MeshCollider mc; public Renderer rend; public Vector3 home; public Quaternion homeRot; public int state; public List<Renderer> extra = new List<Renderer>(); }
    public Chunk[,] chunks; bool[,] noRail;
    public List<Vector3> lamps = new List<Vector3>(); public HRClock clock; public Renderer[] lightA, lightB; public GameObject lightRootA, lightRootB; public Transform gateT; public Vector3[] keyPos = new Vector3[5]; public HRStone stone;
    public float minY; public Transform sky, moon; public Vector3 moonDir = new Vector3(-0.35f, 0.32f, 0.88f).normalized;
    readonly MB trees = new MB(1), crystals = new MB(1), posts = new MB(1); readonly System.Random rnd = new System.Random(2026);

    class PD { public Vector3[] P, F, R; public int N; public float step; public bool loop; public int I(int i) { return loop ? ((i % N) + N) % N : Mathf.Clamp(i, 0, N - 1); } }
    static float Rf(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

    public HeartTrack(Transform parent)
    {
        HRMats.Init(); root = new GameObject("Track").transform; root.SetParent(parent, false);
        sp = new HRSpline(1000f); var pd = new PD { P = sp.P, F = sp.F, R = sp.R, N = sp.N, step = sp.step, loop = true };
        minY = 1e9f; for (int i = 0; i < sp.N; i++) minY = Mathf.Min(minY, sp.P[i].y);
        noRail = new bool[sp.M, 2]; int cl = sp.idxLeft / HRSpline.CK, cr = sp.idxRight / HRSpline.CK;
        for (int d = -2; d <= 2; d++) { noRail[(cl + d + sp.M) % sp.M, 0] = true; noRail[(cr + d + sp.M) % sp.M, 0] = true; }   // la desviación sale por el borde izquierdo
        chunks = new Chunk[sp.M, 2];
        for (int c = 0; c < sp.M; c++) for (int s = 0; s < 2; s++) chunks[c, s] = BuildHalf(pd, c * HRSpline.CK, HRSpline.CK, s == 0 ? -1 : 1, 0, noRail[c, s] ? 0 : HRSpline.CK, Width, "tramo" + c + (s == 0 ? "L" : "R"), c * 2 + s);
        BuildSpur(sp.idxLeft, 1); BuildSpur(sp.idxRight, 4);
        // llaves en puntos difíciles
        keyPos[0] = At(0.10f * sp.L, 6.4f, 1.9f); keyPos[2] = At(0.40f * sp.L, 0f, 1.9f); keyPos[3] = At(sp.idxCusp * sp.step, -6.4f, 1.9f);
        Scenery(); Gate(); SkyAndClouds(); CentralHeart(); Flush();
    }
    public Vector3 At(float s, float lat, float up) { sp.At(s, out var p, out var f, out var r); return p + r * lat + Vector3.up * up; }

    // ───────── mitad de tramo: cubierta de ramas, faldones, troncos laterales con espinas, vigas y raíces colgantes ─────────
    static float Bump(int i, float x) { return (Mathf.PerlinNoise(x * 0.35f + 10f, i * 0.5f) - 0.5f) * 0.06f; }
    Chunk BuildHalf(PD pd, int i0, int count, int side, int railFrom, int railTo, float width, string name, int seed)
    {
        float hw = width * 0.5f; int cols = 4; var mb = new MB(3); var cm = new MB(1); int midI = pd.I(i0 + count / 2); Vector3 pivot = pd.P[midI]; Vector3 up = Vector3.up, down = Vector3.down;
        System.Func<int, float, float, Vector3> V = (i, x, dy) => { int k = pd.I(i); return pd.P[k] + pd.R[k] * x + up * dy - pivot; };
        for (int r = 0; r < count; r++)
        {
            int a = i0 + r, b = i0 + r + 1; float va = a * pd.step / 8f, vb = b * pd.step / 8f; Vector3 rA = pd.R[pd.I(a)] * side;
            for (int k = 0; k < cols; k++)
            {
                float x0 = side * hw * k / cols, x1 = side * hw * (k + 1) / cols, u0 = 0.5f + x0 / width, u1 = 0.5f + x1 / width;
                mb.Quad(0, V(a, x0, Bump(a, x0)), V(a, x1, Bump(a, x1)), V(b, x1, Bump(b, x1)), V(b, x0, Bump(b, x0)), up, new Vector2(u0, va), new Vector2(u1, va), new Vector2(u1, vb), new Vector2(u0, vb));
            }
            float sa = a * pd.step / 5f, sb = b * pd.step / 5f;
            mb.Quad(1, V(a, side * hw, 0), V(b, side * hw, 0), V(b, side * hw, -0.9f), V(a, side * hw, -0.9f), rA, new Vector2(sa, 0.3f), new Vector2(sb, 0.3f), new Vector2(sb, 0), new Vector2(sa, 0));
            mb.Quad(1, V(a, 0, 0), V(b, 0, 0), V(b, 0, -0.9f), V(a, 0, -0.9f), -rA, new Vector2(sa, 0.3f), new Vector2(sb, 0.3f), new Vector2(sb, 0), new Vector2(sa, 0));
            mb.Quad(1, V(a, 0, -0.9f), V(a, side * hw, -0.9f), V(b, side * hw, -0.9f), V(b, 0, -0.9f), down, new Vector2(0, sa), new Vector2(1, sa), new Vector2(1, sb), new Vector2(0, sb));
            // franja de neón del borde
            mb.Quad(2, V(a, side * (hw - 0.62f), 0.05f), V(a, side * (hw - 0.36f), 0.05f), V(b, side * (hw - 0.36f), 0.05f), V(b, side * (hw - 0.62f), 0.05f), up, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
            // colisión: suelo y barandilla (doble cara para golpearla desde dentro)
            cm.Quad(0, V(a, 0, 0), V(a, side * hw, 0), V(b, side * hw, 0), V(b, 0, 0), up, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
            if (r >= railFrom && r < railTo)
            {
                cm.Quad(0, V(a, side * hw, -0.3f), V(b, side * hw, -0.3f), V(b, side * hw, 1.9f), V(a, side * hw, 1.9f), -rA, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
                cm.Quad(0, V(a, side * hw, -0.3f), V(b, side * hw, -0.3f), V(b, side * hw, 1.9f), V(a, side * hw, 1.9f), rA, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
            }
        }
        // tronco lateral y rama enroscada
        var pts = new List<Vector3>(); var rad = new List<float>(); var pts2 = new List<Vector3>(); var rad2 = new List<float>();
        for (int r = 0; r <= count; r++)
        {
            int a = i0 + r; float wob = Mathf.Sin(a * 0.7f + side) * 0.12f; pts.Add(V(a, side * (hw + 0.22f + wob), 0.2f + Mathf.Sin(a * 1.3f) * 0.08f)); rad.Add(0.52f + 0.14f * Mathf.PerlinNoise(a * 0.6f, side * 3.1f));
            float ph = a * 0.9f + side * 2f; pts2.Add(V(a, side * (hw + 0.22f) + Mathf.Cos(ph) * 0.42f, 0.2f + Mathf.Sin(ph) * 0.42f)); rad2.Add(0.22f);
            if (Mathf.PerlinNoise(a * 1.7f, side * 5.3f) > 0.45f && r < count) { Vector3 outw = pd.R[pd.I(a)] * side; mb.Cone(pts[r] + outw * 0.4f, outw * 0.8f + up * 0.7f, 0.65f, 0.1f, 5, 1); }
        }
        mb.Tube(pts, rad, 9, 1, 4f, 1f); mb.Tube(pts2, rad2, 6, 1, 3f, 1f);
        // vigas transversales bajo la cubierta y raíces colgantes
        for (int r = 0; r < count; r += 2)
        {
            int a = i0 + r; var bp = new Vector3[5]; var br = new float[5]; for (int q = 0; q < 5; q++) { float t = q / 4f; bp[q] = V(a, side * (hw + 0.7f) * t, -0.5f - 0.35f * Mathf.Sin(t * Mathf.PI)); br[q] = Mathf.Lerp(0.38f, 0.26f, t); }
            mb.Tube(bp, br, 7, 1, 2f);
        }
        var rr = new System.Random(seed * 131 + 7);
        for (int r = 0; r < count; r += 3) if (rr.NextDouble() < 0.8)
            {
                int a = i0 + r; var rp = new Vector3[6]; var rd = new float[6]; Vector3 st = V(a, side * (hw + 0.35f), -0.55f); float dl = Rf(rr, 2.5f, 7f);
                for (int q = 0; q < 6; q++) { float t = q / 5f; rp[q] = st + new Vector3(Mathf.Sin(t * 4 + seed) * 0.5f, -dl * t, Mathf.Cos(t * 3 + seed) * 0.5f); rd[q] = Mathf.Lerp(0.3f, 0.03f, t); }
                mb.Tube(rp, rd, 6, 1, 2f);
            }
        var g = new GameObject(name); g.transform.SetParent(root, false); g.transform.position = pivot;
        g.AddComponent<MeshFilter>().sharedMesh = mb.Build(name); var rend = g.AddComponent<MeshRenderer>(); rend.sharedMaterials = new[] { HRMats.deck, HRMats.bark, HRMats.glow };
        var mc = g.AddComponent<MeshCollider>(); mc.sharedMesh = cm.Build(name + "_col");
        return new Chunk { t = g.transform, mc = mc, rend = rend, home = pivot, homeRot = Quaternion.identity };
    }

    // ───────── desvío con plataforma: llave difícil ─────────
    void BuildSpur(int i, int keyIdx)
    {
        Vector3 P0 = sp.P[i], F0 = sp.F[i], R0 = sp.R[i]; Vector3 outD = -R0; Vector3 p0 = P0 + outD * (Width * 0.5f - 1.5f); p0.y += 0.05f;
        Vector3 p3 = P0 + outD * 84f + new Vector3(F0.x, 0, F0.z) * 10f; p3.y = P0.y + 1.5f; Vector3 p1 = p0 + outD * 28f, p2 = p3 - outD * 30f + new Vector3(F0.x, 0, F0.z) * 18f; p1.y = p0.y; p2.y = p3.y;
        float len = (p1 - p0).magnitude + (p2 - p1).magnitude + (p3 - p2).magnitude; int n = Mathf.Max(12, Mathf.RoundToInt(len / 3f)) + 1;
        var pd = new PD { N = n, P = new Vector3[n], F = new Vector3[n], R = new Vector3[n], loop = false }; float total = 0; Vector3 prev = p0;
        for (int k = 0; k < n; k++) { pd.P[k] = HRMath.Bezier(p0, p1, p2, p3, k / (float)(n - 1)); total += k > 0 ? Vector3.Distance(pd.P[k], prev) : 0; prev = pd.P[k]; }
        pd.step = total / (n - 1);
        for (int k = 0; k < n; k++) { Vector3 d = (pd.P[Mathf.Min(k + 1, n - 1)] - pd.P[Mathf.Max(k - 1, 0)]).normalized; pd.F[k] = d; pd.R[k] = Vector3.Cross(Vector3.up, new Vector3(d.x, 0, d.z)).normalized; }
        for (int s = 0; s < 2; s++) BuildHalf(pd, 0, n - 1, s == 0 ? -1 : 1, 9, n - 2, 10f, "desvio" + keyIdx + (s == 0 ? "L" : "R"), 900 + keyIdx * 3 + s);
        Vector3 dirEnd = (p3 - p2); dirEnd.y = 0; dirEnd.Normalize(); Vector3 pc = p3 + dirEnd * 11f;
        var pm = new Material(HRMats.deck); pm.mainTextureScale = new Vector2(5, 5);
        var plat = U.Cyl(root, pc + Vector3.down * 0.45f, 12.5f, 0.9f, pm, false); plat.AddComponent<MeshCollider>(); plat.name = "plataforma" + keyIdx;
        var ring = new List<Vector3>(); var rr = new List<float>(); for (int k = 0; k <= 48; k++) { float a = k / 48f * Mathf.PI * 2; ring.Add(pc + new Vector3(Mathf.Cos(a) * 12.6f, 0.05f + Mathf.Sin(a * 5) * 0.08f, Mathf.Sin(a) * 12.6f)); rr.Add(0.55f); }
        posts.Tube(ring, rr, 8, 0, 4f); for (int k = 0; k < 6; k++) { float a = k / 6f * Mathf.PI * 2; HRProps.Bow(root, pc + new Vector3(Mathf.Cos(a) * 12.6f, 0.9f, Mathf.Sin(a) * 12.6f), Quaternion.Euler(0, -a * Mathf.Rad2Deg + 90, 0), 1.2f); }
        HRProps.Island(root, new Vector3(pc.x, 0, pc.z), pc.y - 1.2f, 21f, 3000 + keyIdx, 1.5f, trees, crystals);
        keyPos[keyIdx] = pc + Vector3.up * 2.6f;
    }

    // ───────── islas, árboles, farolas, cadenas ─────────
    void Scenery()
    {
        var rn = new System.Random(5); int n = sp.N; float hw = Width * 0.5f; var dummyT = new MB(1); var dummyC = new MB(1);
        for (int i = 6; i < n; i += 28) { var P = sp.P[i]; HRProps.Island(root, new Vector3(P.x, 0, P.z), P.y - 2.3f, 25f + Rf(rn, 0, 8), 100 + i, 1.5f, trees, crystals); }
        for (int i = 10; i < n; i += 17)
        {
            int side = (i / 17) % 2 == 0 ? -1 : 1; Vector3 P = sp.P[i] + sp.R[i] * side * (hw + 7.5f); float topY = sp.P[i].y - 0.95f;
            HRProps.Island(root, new Vector3(P.x, 0, P.z), topY, 11f + Rf(rn, 0, 6), 500 + i, 1.4f, trees, crystals);
            HRProps.Tree(trees, new Vector3(P.x + Rf(rn, -3, 3), topY, P.z + Rf(rn, -3, 3)), 8f + Rf(rn, 0, 7), rnd);
        }
        // lamparas con orbe y moño
        for (int i = 8, k = 0; i < n; i += 14, k++) { int side = k % 2 == 0 ? 1 : -1; Vector3 b = sp.P[i] + sp.R[i] * side * (hw + 1.3f) + Vector3.down * 0.1f; HRProps.LampPost(posts, root, b, -sp.R[i] * side * 0.6f, 7.4f, rnd, lamps); }
        // moños en los troncos laterales y cadenas colgantes
        for (int i = 5; i < n; i += 11) { int side = (i / 11) % 2 == 0 ? -1 : 1; Vector3 p = sp.P[i] + sp.R[i] * side * (hw + 0.3f) + Vector3.up * 0.75f; HRProps.Bow(root, p, Quaternion.LookRotation(sp.F[i], Vector3.up), 1.1f); }
        for (int i = 4; i < n; i += 19) { int side = rn.NextDouble() < 0.5 ? -1 : 1; Vector3 top = sp.P[i] + sp.R[i] * side * (hw + 0.5f) + Vector3.down * 0.9f; HRProps.ChainHang(root, top, 6f + Rf(rn, 0, 9)); }
        // islas lejanas (siluetas entre la neblina)
        for (int k = 0; k < 18; k++)
        {
            float a = Rf(rn, 0, 6.28f), d = Rf(rn, 330, 720); Vector3 c = sp.center + new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d); HRProps.Island(root, c, Rf(rn, -70, 45), Rf(rn, 45, 120), 900 + k, 1.9f, dummyT, dummyC);
            HRProps.Tree(dummyT, new Vector3(c.x, 0, c.z), 4f, rn);
        }
    }

    // ───────── portal de salida / llegada con reloj ─────────
    void Gate()
    {
        Vector3 F0 = new Vector3(sp.F[0].x, 0, sp.F[0].z).normalized; float hwG = Width * 0.5f + 1.8f, H = 9f;
        var gate = new GameObject("Portal de salida"); gate.transform.SetParent(root, false); gate.transform.position = sp.P[0]; gate.transform.rotation = Quaternion.LookRotation(F0); gateT = gate.transform;
        var mb = new MB(1);
        for (int sd = -1; sd <= 1; sd += 2) for (int k = 0; k < 2; k++)
            {
                var pts = new List<Vector3>(); var rad = new List<float>(); for (int q = 0; q <= 14; q++) { float t = q / 14f; float ph = t * Mathf.PI * 4 + k * Mathf.PI + sd; pts.Add(new Vector3(sd * hwG + Mathf.Cos(ph) * 0.55f, t * H, Mathf.Sin(ph) * 0.55f)); rad.Add(Mathf.Lerp(0.58f, 0.38f, t)); }
                mb.Tube(pts, rad, 8, 0, 3f); for (int q = 2; q < 14; q += 2) mb.Cone(pts[q], new Vector3(Mathf.Cos(q + k), 0.5f, Mathf.Sin(q + k)), 0.7f, 0.1f, 5, 0);
            }
        for (int k = 0; k < 2; k++)
        {
            var pts = new List<Vector3>(); var rad = new List<float>(); Vector3 a = new Vector3(-hwG, H, 0), c = new Vector3(0, H + 4.2f, 0), b = new Vector3(hwG, H, 0);
            for (int q = 0; q <= 18; q++) { float t = q / 18f; Vector3 p = (1 - t) * (1 - t) * a + 2 * (1 - t) * t * c + t * t * b + new Vector3(0, Mathf.Sin(t * Mathf.PI * 6 + k * 3) * 0.3f, Mathf.Cos(t * Mathf.PI * 6 + k * 3) * 0.3f); pts.Add(p); rad.Add(0.42f); }
            mb.Tube(pts, rad, 8, 0, 3f);
        }
        for (int k = 0; k < 2; k++) { var pts = new List<Vector3>(); var rad = new List<float>(); for (int q = 0; q <= 8; q++) { float t = q / 8f; pts.Add(new Vector3(Mathf.Sin(t * 9 + k * 3) * 0.3f, H + 3.3f + t * 3.6f, Mathf.Cos(t * 9 + k * 3) * 0.3f)); rad.Add(0.3f); } mb.Tube(pts, rad, 6, 0, 3f); }
        HRGO.Make("ramas del portal", gate.transform, mb.Build("gate"), HRMats.bark);
        for (int sd = -1; sd <= 1; sd += 2) { var col = new GameObject("columna"); col.transform.SetParent(gate.transform, false); col.transform.localPosition = new Vector3(sd * hwG, H * 0.5f, 0); var bc = col.AddComponent<BoxCollider>(); bc.size = new Vector3(1.8f, H, 1.8f); }
        var sign = U.Box(gate.transform, new Vector3(0, H - 1.0f, 0.0f), new Vector3(2 * hwG - 2f, 1.8f, 0.4f), HRMats.plum, false); U.Box(gate.transform, new Vector3(0, H - 1.0f, -0.22f), new Vector3(2 * hwG - 2.3f, 1.45f, 0.05f), Pal.Lit(Pal.H("#2A1840"), 0.4f), false);
        U.Box(gate.transform, new Vector3(0, H - 0.1f, -0.22f), new Vector3(2 * hwG - 2f, 0.1f, 0.1f), HRMats.glow, false); U.Box(gate.transform, new Vector3(0, H - 1.9f, -0.22f), new Vector3(2 * hwG - 2f, 0.1f, 0.1f), HRMats.glow, false);
        U.Label(gate.transform, "SALIDA", new Vector3(0, H - 1.0f, -0.3f), 0.66f, Pal.H("#FFD0E8")); var lb = U.Label(gate.transform, "SALIDA", new Vector3(0, H - 1.0f, 0.3f), 0.66f, Pal.H("#FFD0E8")); lb.transform.localRotation = Quaternion.Euler(0, 180, 0);
        U.Quad(gate.transform, new Vector3(0, H - 3.0f, -0.05f), new Vector2(2 * hwG - 3f, 1.4f), HRMats.checker); U.Quad(gate.transform, new Vector3(0, H - 3.0f, 0.05f), new Vector2(2 * hwG - 3f, 1.4f), HRMats.checker, Quaternion.Euler(0, 180, 0));
        clock = HRProps.Clock(gate.transform, new Vector3(0, H + 8.6f, 0), 4.2f);
        for (int sd = -1; sd <= 1; sd += 2) HRProps.Bow(root, gate.transform.TransformPoint(new Vector3(sd * hwG, 3.2f, -0.9f)), gate.transform.rotation, 1.7f);
        U.Lamp(gate.transform, new Vector3(0, H - 2f, -5f), Pal.H("#FF5FB8"), 3.2f, 26f);
        // semáforos de corazones a ambos lados, mirando hacia los coches
        Vector3 pre = sp.P[sp.Wrap(-1)]; Vector3 Rr = sp.R[sp.Wrap(-1)];
        lightRootA = HRProps.TrafficLight(root, pre - Rr * (Width * 0.5f + 2.7f), gate.transform.rotation, out lightA); lightRootB = HRProps.TrafficLight(root, pre + Rr * (Width * 0.5f + 2.7f), gate.transform.rotation, out lightB);
    }

    // ───────── cielo, luna y nubes ─────────
    void SkyAndClouds()
    {
        var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere); dome.name = "Cielo"; Object.Destroy(dome.GetComponent<Collider>()); dome.transform.SetParent(root, false); dome.transform.localScale = Vector3.one * 2800f;
        var sm = Pal.Sprite(HRTex.Sky()); sm.renderQueue = 1000; dome.GetComponent<Renderer>().sharedMaterial = sm; dome.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; sky = dome.transform;
        var moonQ = GameObject.CreatePrimitive(PrimitiveType.Quad); moonQ.name = "Luna"; Object.Destroy(moonQ.GetComponent<Collider>()); moonQ.transform.SetParent(root, false); moonQ.transform.localScale = new Vector3(330, 330, 1);
        var mm = Pal.Sprite(HRTex.Moon()); mm.renderQueue = 1001; moonQ.GetComponent<Renderer>().sharedMaterial = mm; moonQ.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; moon = moonQ.transform;
        var halo = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.Destroy(halo.GetComponent<Collider>()); halo.transform.SetParent(moon, false); halo.transform.localPosition = new Vector3(0, 0, 0.5f); halo.transform.localScale = new Vector3(2.6f, 2.6f, 1);
        var hm = Pal.Sprite(Tex.SoftDot(), new Color(1f, 0.55f, 0.85f, 0.55f)); hm.renderQueue = 1000; halo.GetComponent<Renderer>().sharedMaterial = hm; halo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var ct = HRTex.Cloud(); var rn = new System.Random(31);
        float[] ys = { -16f, -38f, -70f }; int[] cnt = { 60, 70, 80 }; Color[] tn = { new Color(0.78f, 0.45f, 0.9f, 0.5f), new Color(0.6f, 0.3f, 0.82f, 0.58f), new Color(0.44f, 0.2f, 0.68f, 0.65f) };
        for (int L = 0; L < 3; L++)
        {
            var mb = new MB(1); for (int q = 0; q < cnt[L]; q++)
            {
                float a = Rf(rn, 0, 6.28f), d = Mathf.Sqrt((float)rn.NextDouble()) * 760f; Vector3 c = sp.center + new Vector3(Mathf.Cos(a) * d, ys[L] + Rf(rn, -5, 5), Mathf.Sin(a) * d); float w = Rf(rn, 130, 320), h = w * 0.55f; float yaw = Rf(rn, 0, 6.28f);
                Vector3 ex = new Vector3(Mathf.Cos(yaw), 0, Mathf.Sin(yaw)) * w * 0.5f, ez = new Vector3(-Mathf.Sin(yaw), 0, Mathf.Cos(yaw)) * h * 0.5f;
                mb.Quad(0, c - ex - ez, c + ex - ez, c + ex + ez, c - ex + ez, Vector3.up, Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
            }
            var cmat = Pal.Sprite(ct, tn[L]); cmat.renderQueue = 2996 + L * 2; var g = HRGO.Make("Nubes" + L, root, mb.Build("nubes"), cmat); g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            g.transform.position = sp.center; g.transform.SetParent(root, true); var sp2 = new GameObject("giro" + L).transform; sp2.SetParent(root, false); sp2.position = sp.center; g.transform.SetParent(sp2, true); var spn = sp2.gameObject.AddComponent<Spin>(); spn.axis = Vector3.up; spn.speed = 0.25f + L * 0.1f; spn.axis = Vector3.up;
        }
        // muro de nubes en el horizonte
        var wm = new MB(1); for (int q = 0; q < 40; q++)
        {
            float a = q / 40f * Mathf.PI * 2 + Rf(rn, -0.05f, 0.05f); Vector3 c = sp.center + new Vector3(Mathf.Cos(a) * 690f, Rf(rn, -30, 50), Mathf.Sin(a) * 690f); Vector3 tg = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)); float w = Rf(rn, 260, 420), h = w * 0.4f;
            wm.Quad(0, c - tg * w / 2 - Vector3.up * h / 2, c + tg * w / 2 - Vector3.up * h / 2, c + tg * w / 2 + Vector3.up * h / 2, c - tg * w / 2 + Vector3.up * h / 2, -(c - sp.center), Vector2.zero, Vector2.right, Vector2.one, Vector2.up);
        }
        var wmat = Pal.Sprite(ct, new Color(0.85f, 0.4f, 0.75f, 0.45f)); wmat.renderQueue = 2994; HRGO.Make("Muro de nubes", root, wm.Build("muro"), wmat).GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // ───────── corazón de piedra central ─────────
    void CentralHeart()
    {
        float R = Mathf.Min(sp.minDistCenter * 0.62f, 46f); Vector3 c = new Vector3(sp.center.x, 14f + R * 0.55f, sp.center.z);
        stone = HRProps.Stone(root, c, R); stone.transform.rotation = Quaternion.Euler(0, 0, 0);
        HRProps.Island(root, new Vector3(sp.center.x, 0, sp.center.z), -17f, sp.minDistCenter * 0.85f, 777, 1.7f, trees, crystals);
        var rn = new System.Random(9); for (int i = 0; i < 9; i++) { float a = Rf(rn, 0, 6.28f), d = Rf(rn, 0.2f, 0.7f) * sp.minDistCenter; HRProps.Tree(trees, new Vector3(sp.center.x + Mathf.Cos(a) * d, -17f, sp.center.z + Mathf.Sin(a) * d), Rf(rn, 9, 16), rnd); }
        // cadenas desde la roca hasta el suelo de la isla
        for (int i = 0; i < 6; i++) { float a = i / 6f * Mathf.PI * 2; HRProps.ChainHang(root, new Vector3(c.x + Mathf.Cos(a) * R * 0.55f, c.y - R * 0.55f, c.z + Mathf.Sin(a) * 4f), c.y - R * 0.55f + 17f); }
    }

    void Flush()
    {
        HRGO.Make("Árboles secos", root, trees.Build("arboles"), HRMats.bark); HRGO.Make("Cuarzos", root, crystals.Build("cuarzos"), HRMats.crystal); HRGO.Make("Troncos de farola", root, posts.Build("posts"), HRMats.bark);
    }

    // posición de la pista en un chunk (para el gestor)
    public bool ChunkOK(int c) { c = ((c % sp.M) + sp.M) % sp.M; return chunks[c, 0].state == 0 && chunks[c, 1].state == 0; }
}
