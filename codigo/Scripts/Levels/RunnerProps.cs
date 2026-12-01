using System.Collections.Generic;
using UnityEngine;

/// <summary>Obstáculos del nivel 3: piano rosa (se sube encima), rama con zapatillas colgando (hay que agacharse),
/// vinilo de corazón y bola de cristal con bailarina (se esquivan de lado).</summary>
public static class RNProps
{
    public const float PianoTop = 1.45f, KeyRest = 1.40f, KeyDown = 1.33f, LaneW = 2.6f;
    static bool init;
    static Material pink, pinkDark, pinkTop, gold, keyW, keyB, bark, leaf, leaf2, petalW, petalP, satin, satinLt, satinDk, ribbon, glass, snowM, black, blackGloss, tape, hi, label, skin, tutu, tutu2, hair, teal, rose, glint, baseM, sheetM, dotM;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { init = false; }
    static void Init()
    {
        if (init && pink != null && gold != null) return; init = true;
        pink = Pal.Textured(RNTex.PinkWood(), 0.62f, new Vector2(1, 3), 0.1f); pinkDark = Pal.Lit(Pal.H("#B8608A"), 0.5f, 0.05f); pinkTop = Pal.Lit(Pal.H("#D87FA8"), 0.8f, 0.1f); gold = Pal.Lit(Pal.H("#E8C77A"), 0.85f, 0.12f);
        keyW = Pal.Lit(Pal.H("#FBF6FA"), 0.7f, 0.18f); keyB = Pal.Lit(Pal.H("#120C18"), 0.85f);
        bark = Pal.Textured(RNTex.Bark(), 0.25f, new Vector2(1, 2)); leaf = Pal.Lit(Pal.H("#7C9A68"), 0.35f, 0.04f); leaf2 = Pal.Lit(Pal.H("#5F8458"), 0.35f, 0.04f);
        petalW = Pal.Lit(Pal.H("#FFF3F7"), 0.4f, 0.28f); petalP = Pal.Lit(Pal.H("#F7B6CF"), 0.4f, 0.25f);
        satin = Pal.Lit(Pal.H("#EDB0C8"), 0.75f, 0.12f); satinLt = Pal.Lit(Pal.H("#F9CFDF"), 0.8f, 0.14f); satinDk = Pal.Lit(Pal.H("#B65A7C"), 0.5f); ribbon = Pal.Lit(Pal.H("#F7B9D6"), 0.85f, 0.25f);
        glass = Pal.Glass(new Color(0.86f, 0.9f, 1f, 0.2f)); snowM = Pal.Lit(Pal.H("#FFFFFF"), 0.4f, 0.3f);
        black = Pal.Lit(Pal.H("#0B0810"), 0.9f); blackGloss = Pal.Lit(Pal.H("#0E0A14"), 0.95f); tape = Pal.Lit(Pal.H("#A3A1B3"), 0.5f, 0.15f); hi = Pal.Lit(Pal.H("#F4F2FF"), 0.5f, 0.9f); label = Pal.Lit(Pal.H("#FF5FB8"), 0.8f, 0.7f);
        skin = Pal.Lit(Pal.H("#F6D9C8"), 0.5f); tutu = Pal.Lit(Pal.H("#F7B6D2"), 0.4f, 0.12f); tutu2 = Pal.Lit(Pal.H("#FFD6E8"), 0.4f, 0.12f); hair = Pal.Lit(Pal.H("#E6C27A"), 0.4f);
        teal = Pal.Lit(Pal.H("#8FD9D8"), 0.7f, 0.15f); rose = Pal.Lit(Pal.H("#E26C93"), 0.5f, 0.1f); glint = Pal.Sprite(RNTex.Dot(), new Color(1, 1, 1, 0.55f)); dotM = Pal.Sprite(RNTex.Dot(), new Color(1, 1, 1, 0.95f));
        baseM = Pal.Textured(RNTex.GlobeBase(), 0.45f, new Vector2(4, 1), 0.2f); sheetM = Pal.Textured(RNTex.Sheet(), 0.3f, null, 0.15f);
    }
    public static float Lane(int l) => (l - 1) * LaneW;

    // ───────────────── PIANO ─────────────────
    /// <summary>Piano rosa muy largo: la tapa superior es un teclado que se hunde y suena al pisarlo. Origen en el frente (z=0), crece hacia +Z.</summary>
    public static GameObject Piano(Transform parent, float len, List<Transform> keys)
    {
        Init(); var g = new GameObject("Piano" + (int)len); g.transform.SetParent(parent, false); var T = g.transform; float W = 2.4f, H = PianoTop, bl = len - 1.2f;
        U.Box(T, new Vector3(0, 0.15f, bl / 2), new Vector3(W - 0.2f, 0.3f, bl), pinkDark, false);
        U.Box(T, new Vector3(0, 0.3f + (H - 0.4f) / 2f, bl / 2), new Vector3(W, H - 0.4f, bl), pink, false);
        // cola redondeada de piano de cola
        U.Cyl(T, new Vector3(0, 0.15f, bl), 1.08f, 0.3f, pinkDark, false); U.Cyl(T, new Vector3(0, 0.3f + (H - 0.4f) / 2f, bl), W / 2, H - 0.4f, pink, false); U.Cyl(T, new Vector3(0, H - 0.05f, bl), W / 2, 0.1f, pinkTop, false);
        U.Box(T, new Vector3(0, H - 0.075f, bl - 0.65f), new Vector3(W - 0.1f, 0.05f, 0.9f), pinkTop, false);
        // molduras doradas y mejillas del teclado
        U.Box(T, new Vector3(0, 0.34f, bl / 2), new Vector3(W + 0.06f, 0.06f, bl), gold, false);
        for (int s = -1; s <= 1; s += 2) { U.Box(T, new Vector3(s * 1.27f, H + 0.02f, (bl - 1.3f) / 2 + 0.1f), new Vector3(0.14f, 0.24f, bl - 1.3f), pinkTop, false); U.Box(T, new Vector3(s * 1.27f, H + 0.15f, (bl - 1.3f) / 2 + 0.1f), new Vector3(0.16f, 0.03f, bl - 1.3f), gold, false); }
        // teclas
        float kl = 0.55f; int n = Mathf.FloorToInt((bl - 1.5f) / kl);
        for (int i = 0; i < n; i++)
        {
            var k = U.Empty(T, "key", new Vector3(0, KeyRest, 0.35f + i * kl + kl / 2));
            U.Box(k.transform, Vector3.zero, new Vector3(2.1f, 0.1f, kl - 0.045f), keyW, false);
            if (i % 7 != 2 && i % 7 != 6) U.Box(k.transform, new Vector3(0.52f, 0.07f, kl * 0.5f), new Vector3(1.0f, 0.1f, 0.27f), keyB, false);
            keys?.Add(k.transform);
        }
        // frente: partitura, corazón dorado y pedales
        U.Quad(T, new Vector3(0, 0.82f, -0.01f), new Vector2(1.9f, 0.95f), sheetM, Quaternion.identity);
        U.Box(T, new Vector3(0, 0.82f, 0.03f), new Vector3(2.02f, 1.07f, 0.06f), gold, false);
        for (int i = -1; i <= 1; i++) { U.Box(T, new Vector3(i * 0.3f, 0.12f, -0.18f), new Vector3(0.18f, 0.04f, 0.3f), gold, false); }
        U.Box(T, new Vector3(0, 0.2f, -0.02f), new Vector3(0.05f, 0.3f, 0.05f), gold, false);
        for (int sx = -1; sx <= 1; sx += 2) { U.Sph(T, new Vector3(sx * 0.95f, 0.1f, 0.3f), 0.13f, gold, false); U.Sph(T, new Vector3(sx * 0.95f, 0.1f, bl - 0.2f), 0.13f, gold, false); }
        return g;
    }

    // ───────────────── VINILO DE CORAZÓN ─────────────────
    /// <summary>Disco de vinilo negro en forma de corazón (cinta gris rota y etiqueta rosa), de pie. size = altura en metros.</summary>
    public static GameObject HeartVinyl(Transform parent, float size, string name = "HeartVinyl")
    {
        Init(); var g = new GameObject(name); g.transform.SetParent(parent, false);
        var piv = U.Empty(g.transform, "piv", new Vector3(0, size * 0.5f + 0.05f, 0.25f)).transform; piv.gameObject.AddComponent<RNBob>().yaw = 0f;
        var rot = U.Empty(piv, "rot", Vector3.zero).transform; var sp = rot.gameObject.AddComponent<Spin>(); sp.axis = Vector3.up; sp.speed = 38f;
        var body = RNGeo.MeshObj(rot, "body", RNGeo.Heart("hb", 0.16f, 0.035f), blackGloss, Vector3.zero, Vector3.one * size);
        float zf = -0.08f * size;
        for (int side = 0; side < 2; side++)
        {
            float sg = side == 0 ? 1f : -1f; var face = U.Empty(rot, side == 0 ? "front" : "back", Vector3.zero).transform; face.localScale = new Vector3(1, 1, sg);
            RNGeo.MeshObj(face, "tape", RNGeo.VinylTape(0f), tape, new Vector3(0, 0, zf - 0.0015f * size), Vector3.one * size);
            RNGeo.MeshObj(face, "label", RNGeo.Heart("hl", 0.03f, 0.008f), label, new Vector3(0, -0.075f * size, zf - 0.006f * size), Vector3.one * (0.46f * size));
            var hole = U.Cyl(face, new Vector3(0, -0.075f * size, zf - 0.016f * size), 0.03f * size, 0.01f * size, black, false); hole.transform.localRotation = Quaternion.Euler(90, 0, 0);
            RNGeo.MeshObj(face, "arcs", RNGeo.VinylArcs(0f), hi, new Vector3(0, 0, zf - 0.004f * size), Vector3.one * size);
        }
        return g;
    }

    // ───────────────── BOLA DE CRISTAL CON BAILARINA ─────────────────
    public static GameObject SnowGlobe(Transform parent)
    {
        Init(); var g = new GameObject("SnowGlobe"); g.transform.SetParent(parent, false); var T = g.transform; float cz = 0.8f;
        var core = U.Empty(T, "core", new Vector3(0, 0, cz)).transform;
        var band = YSPSProps.Turn(core, "gl_band", new[] { new Vector2(1.02f, 0.12f), new Vector2(0.9f, 1.02f) }, baseM, Vector3.zero, 24); band.transform.localRotation = Quaternion.Euler(0, -45f, 0);
        YSPSProps.Turn(core, "gl_foot", new[] { new Vector2(0.001f, 0f), new Vector2(1.06f, 0f), new Vector2(1.08f, 0.06f), new Vector2(1.02f, 0.14f), new Vector2(1.0f, 0.2f) }, gold, Vector3.zero, 24);
        YSPSProps.Turn(core, "gl_top", new[] { new Vector2(0.88f, 1.0f), new Vector2(0.96f, 1.05f), new Vector2(0.96f, 1.12f), new Vector2(0.82f, 1.16f), new Vector2(0.001f, 1.16f) }, gold, Vector3.zero, 24);
        U.Cyl(core, new Vector3(0, 1.17f, 0), 0.82f, 0.05f, snowM, false);
        // rosas y lazo azul de la base
        for (int i = 0; i < 5; i++) { float a = i / 5f * Mathf.PI * 2f + 0.4f; RNGeo.Ell(core, new Vector3(Mathf.Cos(a) * 0.55f, 1.24f, Mathf.Sin(a) * 0.55f), new Vector3(0.2f, 0.14f, 0.2f), rose); }
        RNGeo.Ell(core, new Vector3(-0.2f, 1.15f, -0.95f), new Vector3(0.36f, 0.2f, 0.12f), teal, Quaternion.Euler(0, 0, 18)); RNGeo.Ell(core, new Vector3(0.2f, 1.15f, -0.95f), new Vector3(0.36f, 0.2f, 0.12f), teal, Quaternion.Euler(0, 0, -18)); U.Sph(core, new Vector3(0, 1.15f, -0.97f), 0.07f, teal, false);
        // bailarina
        var bal = U.Empty(core, "ballerina", new Vector3(0, 1.2f, 0)).transform; bal.gameObject.AddComponent<Spin>().speed = 75f; bal.localScale = Vector3.one * 1.18f;
        U.Cyl(bal, new Vector3(0, 0.28f, 0), 0.035f, 0.56f, skin, false); U.Sph(bal, new Vector3(0, 0.02f, 0.02f), 0.045f, satinLt, false);
        RNGeo.Limb(bal, new Vector3(0, 0.5f, 0), new Vector3(0.2f, 0.38f, 0.07f), 0.032f, skin); RNGeo.Limb(bal, new Vector3(0.2f, 0.38f, 0.07f), new Vector3(0.12f, 0.2f, 0.1f), 0.03f, skin);
        RNGeo.Ell(bal, new Vector3(0, 0.5f, 0), new Vector3(0.8f, 0.07f, 0.8f), tutu); RNGeo.Ell(bal, new Vector3(0, 0.57f, 0), new Vector3(0.62f, 0.07f, 0.62f), tutu2); RNGeo.Ell(bal, new Vector3(0, 0.63f, 0), new Vector3(0.44f, 0.07f, 0.44f), tutu);
        U.Cyl(bal, new Vector3(0, 0.8f, 0), 0.085f, 0.3f, satinLt, false); U.Sph(bal, new Vector3(0, 1.0f, 0), 0.075f, skin, false); U.Sph(bal, new Vector3(0, 1.1f, -0.04f), 0.05f, hair, false); RNGeo.Ell(bal, new Vector3(0, 1.03f, 0.01f), new Vector3(0.17f, 0.12f, 0.16f), hair);
        RNGeo.Limb(bal, new Vector3(-0.07f, 0.9f, 0), new Vector3(-0.19f, 1.1f, 0), 0.022f, skin); RNGeo.Limb(bal, new Vector3(-0.19f, 1.1f, 0), new Vector3(-0.05f, 1.27f, 0), 0.02f, skin);
        RNGeo.Limb(bal, new Vector3(0.07f, 0.9f, 0), new Vector3(0.19f, 1.1f, 0), 0.022f, skin); RNGeo.Limb(bal, new Vector3(0.19f, 1.1f, 0), new Vector3(0.05f, 1.27f, 0), 0.02f, skin);
        // cristal, brillos y nieve
        U.Sph(core, new Vector3(0, 2.1f, 0), 1.05f, glass, false);
        U.Quad(core, new Vector3(-0.45f, 2.62f, -1.02f), new Vector2(0.7f, 0.5f), glint, Quaternion.Euler(0, 0, 25)); U.Quad(core, new Vector3(0.5f, 1.75f, -1.04f), new Vector2(0.22f, 0.22f), glint, Quaternion.identity);
        var sn = U.Empty(core, "snow", new Vector3(0, 2.1f, 0)); var ps = sn.AddComponent<ParticleSystem>(); var m = ps.main; m.loop = true; m.startLifetime = 4f; m.startSpeed = 0.04f; m.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.09f); m.maxParticles = 44; m.gravityModifier = 0.02f; m.simulationSpace = ParticleSystemSimulationSpace.Local;
        var em = ps.emission; em.rateOverTime = 12; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.8f; ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = dotM;
        return g;
    }

    // ───────────────── ÁRBOL CON ZAPATILLAS ─────────────────
    static Vector3 BP(float xs, float xe, float t, float zb) => new Vector3(Mathf.Lerp(xs, xe, t), 5.0f + 0.5f * Mathf.Sin(t * Mathf.PI * 0.9f) + 0.12f * Mathf.Sin(t * 13f), zb + 0.18f * Mathf.Sin(t * 7f));
    /// <summary>Árbol en flor en la acera con una rama que cruza los carriles de 'mask' (bit0=izq, bit1=centro, bit2=der) y de la que cuelgan zapatillas de ballet.</summary>
    public static GameObject BranchTree(Transform parent, int mask, bool treeRight)
    {
        Init(); var root = new GameObject("Branch" + mask + (treeRight ? "R" : "L")); root.transform.SetParent(parent, false); var rnd = new System.Random(mask * 31 + (treeRight ? 7 : 3));
        var tree = U.Empty(root.transform, "tree", Vector3.zero).transform; float sg = treeRight ? 1f : -1f, xT = sg * 5.7f, zb = 0.35f; int lo = 2, hi = 0; for (int l = 0; l < 3; l++) if ((mask & (1 << l)) != 0) { lo = Mathf.Min(lo, l); hi = Mathf.Max(hi, l); }
        float xEnd = treeRight ? Lane(lo) - 1.5f : Lane(hi) + 1.5f, xs = xT - sg * 0.9f;
        U.Cyl(tree, new Vector3(xT, 0.12f, zb), 0.8f, 0.24f, bark, false);
        RNGeo.Limb(tree, new Vector3(xT, 0f, zb), new Vector3(xT - sg * 0.25f, 2.2f, zb), 0.5f, bark); RNGeo.Limb(tree, new Vector3(xT - sg * 0.25f, 2.2f, zb), new Vector3(xT - sg * 0.55f, 4.0f, zb), 0.36f, bark); RNGeo.Limb(tree, new Vector3(xT - sg * 0.55f, 4.0f, zb), new Vector3(xs, 5.0f, zb), 0.28f, bark);
        const int S = 10; var pts = new Vector3[S + 1]; for (int i = 0; i <= S; i++) pts[i] = BP(xs, xEnd, i / (float)S, zb);
        for (int i = 0; i < S; i++) RNGeo.Limb(tree, pts[i], pts[i + 1], Mathf.Lerp(0.27f, 0.07f, i / (float)S), bark);
        // ramitas, hojas y flores
        for (int i = 1; i <= S; i++)
        {
            var p = pts[i]; int tw = rnd.Next(1, 3);
            for (int k = 0; k < tw; k++)
            {
                var e = p + new Vector3((float)(rnd.NextDouble() - 0.5) * 0.9f, (float)(rnd.NextDouble() * 0.9 - 0.2), (float)(rnd.NextDouble() - 0.5) * 0.9f); RNGeo.Limb(tree, p, e, 0.035f, bark);
                for (int q = 0; q < 3; q++) RNGeo.Ell(tree, e + new Vector3((float)(rnd.NextDouble() - 0.5) * 0.4f, (float)(rnd.NextDouble() - 0.5) * 0.3f, (float)(rnd.NextDouble() - 0.5) * 0.4f), new Vector3(0.34f, 0.07f, 0.13f), rnd.Next(2) == 0 ? leaf : leaf2, Quaternion.Euler((float)rnd.NextDouble() * 40, (float)rnd.NextDouble() * 180, (float)rnd.NextDouble() * 40));
            }
            for (int f = 0; f < 3; f++)
            {
                var fp = p + new Vector3((float)(rnd.NextDouble() - 0.5) * 0.7f, -0.12f - (float)rnd.NextDouble() * 0.45f, (float)(rnd.NextDouble() - 0.5) * 0.7f); bool w = rnd.NextDouble() < 0.6; var pm = w ? petalW : petalP;
                for (int q = 0; q < 3; q++) RNGeo.Ell(tree, fp, new Vector3(0.3f, 0.06f, 0.1f), pm, Quaternion.Euler(0, q * 60 + (float)rnd.NextDouble() * 20, 0));
                U.Sph(tree, fp + Vector3.up * 0.03f, 0.03f, gold, false);
            }
        }
        YSPSCombine.Chunk(tree);
        // cintas con zapatillas (columpian solas)
        for (int l = 0; l < 3; l++)
        {
            if ((mask & (1 << l)) == 0) continue; float lx = Lane(l); float t = Mathf.Clamp01((lx - xs) / (xEnd - xs)); var bp = BP(xs, xEnd, t, zb);
            ShoePair(root.transform, new Vector3(lx, bp.y - 0.12f, zb - 0.05f), bp.y - 0.12f - 1.72f, l * 1.7f);
        }
        return root;
    }

    public static void ShoePair(Transform p, Vector3 top, float L, float phase)
    {
        var r = U.Empty(p, "pair", top); var sw = r.AddComponent<RNSwing>(); sw.amp = 6f; sw.speed = 1.5f; sw.phase = phase; var T = r.transform;
        for (int i = -1; i <= 1; i += 2) { var rb = U.Box(T, new Vector3(i * 0.05f, -L / 2, 0), new Vector3(0.07f, L, 0.012f), ribbon, false); rb.transform.localRotation = Quaternion.Euler(0, 0, i * 1.5f); }
        RNGeo.Ell(T, new Vector3(-0.16f, 0.0f, 0), new Vector3(0.32f, 0.14f, 0.05f), ribbon, Quaternion.Euler(0, 0, 20)); RNGeo.Ell(T, new Vector3(0.16f, 0.0f, 0), new Vector3(0.32f, 0.14f, 0.05f), ribbon, Quaternion.Euler(0, 0, -20)); U.Sph(T, new Vector3(0, 0, 0), 0.07f, ribbon, false);
        for (int i = -1; i <= 1; i += 2) { var tail = U.Box(T, new Vector3(i * 0.12f, -0.42f, 0), new Vector3(0.06f, 0.7f, 0.01f), ribbon, false); tail.transform.localRotation = Quaternion.Euler(0, 0, i * 10); }
        Shoe(T, new Vector3(-0.2f, -L, 0), 12f); Shoe(T, new Vector3(0.2f, -L, 0), -12f);
        for (int i = -1; i <= 1; i += 2) RNGeo.Limb(T, new Vector3(i * 0.05f, -L + 0.02f, 0), new Vector3(i * 0.2f, -L, 0), 0.018f, ribbon);
    }
    static void Shoe(Transform p, Vector3 pos, float tilt)
    {
        var s = U.Empty(p, "shoe", pos); s.transform.localRotation = Quaternion.Euler(0, 0, tilt); var T = s.transform;
        RNGeo.Ell(T, new Vector3(0, -0.27f, 0), new Vector3(0.27f, 0.56f, 0.21f), satin); RNGeo.Ell(T, new Vector3(0, -0.52f, 0.015f), new Vector3(0.22f, 0.18f, 0.2f), satinLt);
        RNGeo.Ell(T, new Vector3(0, -0.015f, 0.01f), new Vector3(0.21f, 0.08f, 0.16f), satinDk); RNGeo.Ell(T, new Vector3(-0.05f, -0.22f, -0.09f), new Vector3(0.05f, 0.18f, 0.03f), hi);
        RNGeo.Ell(T, new Vector3(0, -0.12f, -0.1f), new Vector3(0.12f, 0.05f, 0.03f), ribbon, Quaternion.Euler(0, 0, 15));
    }
}
