using System.Collections.Generic;
using UnityEngine;

// Decoración extra de los niveles 3 y 4 (NYC nocturno y carrera bajo la luna).
// Todo es procedural y sin colisiones: solo atmósfera.
public static class YSPSScenery
{
    // ───────── NYC ─────────
    public class NycKit
    {
        public Material taxi, taxiDark, glass, steel, subGreen, subWall, barRed, barBlue, dark, red, amber, green, poster1, poster2, moon;
    }

    static Texture2D Butterfly(Color bg, Color wing, Color wing2, Color body)
    {
        var t = new Tex(128, 160, bg);
        t.Rect(4, 4, 124, 156, bg * 0.82f); t.Rect(8, 8, 120, 152, bg);
        t.Ellipse(44, 96, 34, 34, wing, 1f); t.Ellipse(84, 96, 34, 34, wing, 1f);
        t.Ellipse(48, 52, 24, 26, wing2, 1f); t.Ellipse(80, 52, 24, 26, wing2, 1f);
        t.Ellipse(44, 100, 14, 14, bg, 0.55f); t.Ellipse(84, 100, 14, 14, bg, 0.55f);
        t.Rect(61, 36, 67, 124, body);
        t.Line(64, 124, 50, 148, 2f, body); t.Line(64, 124, 78, 148, 2f, body);
        return t.Make();
    }

    public static NycKit MakeNycKit()
    {
        var k = new NycKit();
        k.taxi = Pal.Lit(Pal.H("#FFC93C"), 0.6f); k.taxiDark = Pal.Lit(Pal.H("#15101C"), 0.8f);
        k.glass = Pal.Lit(Pal.H("#3A2F55"), 0.95f); k.steel = Pal.Lit(Pal.H("#5A5470"), 0.8f);
        k.subGreen = Pal.Glow(Pal.H("#47E08A"), 2.2f); k.subWall = Pal.Lit(Pal.H("#2B2238"), 0.4f);
        k.barRed = Pal.Glow(Pal.H("#FF4F7B"), 2.6f); k.barBlue = Pal.Glow(Pal.H("#7FD8FF"), 2.2f);
        k.dark = Pal.Lit(Pal.H("#120C1A"), 0.7f);
        k.red = Pal.Glow(Pal.H("#FF3A4A"), 2.6f); k.amber = Pal.Glow(Pal.H("#FFC04A"), 1.2f); k.green = Pal.Glow(Pal.H("#5CFFA0"), 1.2f);
        k.poster1 = Pal.Textured(Butterfly(Pal.H("#F9C9DE"), Pal.H("#C9429A"), Pal.H("#8E6BE0"), Pal.H("#3A1B4A")), 0.3f, null, 0.9f);
        k.poster2 = Pal.Textured(Butterfly(Pal.H("#2A1745"), Pal.H("#FF8FC6"), Pal.H("#FFE29A"), Pal.H("#FFF1E0")), 0.3f, null, 1.1f);
        return k;
    }

    static void NoCol(GameObject g) { foreach (var c in g.GetComponentsInChildren<Collider>()) Object.Destroy(c); }

    static GameObject Taxi(Transform p, NycKit k, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "taxi", pos); g.transform.localRotation = Quaternion.Euler(0, yaw, 0);
        U.Box(g.transform, new Vector3(0, 0.55f, 0), new Vector3(1.8f, 0.6f, 4.1f), k.taxi, false);
        U.Box(g.transform, new Vector3(0, 1.1f, -0.2f), new Vector3(1.55f, 0.55f, 2.1f), k.taxi, false);
        U.Box(g.transform, new Vector3(0, 1.12f, -0.2f), new Vector3(1.58f, 0.36f, 1.9f), k.glass, false);
        U.Box(g.transform, new Vector3(0, 1.45f, -0.2f), new Vector3(0.7f, 0.18f, 0.3f), Pal.Glow(Pal.H("#FFF2B0"), 2f), false);
        U.Box(g.transform, new Vector3(0, 0.22f, 0), new Vector3(1.9f, 0.18f, 4.2f), k.taxiDark, false);
        for (int i = -1; i <= 1; i += 2) { U.Cyl(g.transform, new Vector3(i * 0.92f, 0.34f, 1.3f), 0.34f, 0.25f, k.taxiDark, false).transform.localRotation = Quaternion.Euler(0, 0, 90); U.Cyl(g.transform, new Vector3(i * 0.92f, 0.34f, -1.3f), 0.34f, 0.25f, k.taxiDark, false).transform.localRotation = Quaternion.Euler(0, 0, 90); }
        U.Box(g.transform, new Vector3(0.6f, 0.62f, 2.06f), new Vector3(0.4f, 0.16f, 0.05f), Pal.Glow(Pal.H("#FFF2B0"), 2.4f), false); U.Box(g.transform, new Vector3(-0.6f, 0.62f, 2.06f), new Vector3(0.4f, 0.16f, 0.05f), Pal.Glow(Pal.H("#FFF2B0"), 2.4f), false);
        U.Box(g.transform, new Vector3(0.6f, 0.62f, -2.06f), new Vector3(0.4f, 0.14f, 0.05f), k.red, false); U.Box(g.transform, new Vector3(-0.6f, 0.62f, -2.06f), new Vector3(0.4f, 0.14f, 0.05f), k.red, false);
        return g;
    }

    static void TrafficLight(Transform p, NycKit k, Vector3 pos, int side, int state)
    {
        var g = U.Empty(p, "traffic", pos);
        U.Cyl(g.transform, new Vector3(0, 2.6f, 0), 0.09f, 5.2f, k.steel, false);
        U.Box(g.transform, new Vector3(-side * 0.9f, 5.1f, 0), new Vector3(1.8f, 0.1f, 0.1f), k.steel, false);
        var h = U.Empty(g.transform, "head", new Vector3(-side * 1.7f, 4.6f, 0));
        U.Box(h.transform, Vector3.zero, new Vector3(0.45f, 1.25f, 0.4f), k.dark, false);
        U.Sph(h.transform, new Vector3(0, 0.38f, -0.2f), 0.14f, state == 0 ? k.red : Pal.Lit(Pal.H("#401018"), 0.2f), false);
        U.Sph(h.transform, new Vector3(0, 0, -0.2f), 0.14f, state == 1 ? k.amber : Pal.Lit(Pal.H("#40300F"), 0.2f), false);
        U.Sph(h.transform, new Vector3(0, -0.38f, -0.2f), 0.14f, state == 2 ? k.green : Pal.Lit(Pal.H("#0F4025"), 0.2f), false);
        if (state == 0) U.Lamp(h.transform, new Vector3(0, 0.4f, -0.8f), Pal.H("#FF3A4A"), 1.4f, 7f);
    }

    static void Subway(Transform p, NycKit k, Vector3 pos, int side)
    {
        var g = U.Empty(p, "subway", pos);
        U.Box(g.transform, new Vector3(0, 0.12f, 0), new Vector3(2.6f, 0.05f, 2.4f), k.subWall, false);
        for (int s = -1; s <= 1; s += 2)
        {
            U.Box(g.transform, new Vector3(s * 1.2f, 0.7f, 0), new Vector3(0.1f, 1.1f, 2.4f), k.steel, false);
            U.Cyl(g.transform, new Vector3(s * 1.2f, 1.9f, -1.1f), 0.07f, 3.4f, k.steel, false);
            U.Sph(g.transform, new Vector3(s * 1.2f, 3.65f, -1.1f), 0.28f, k.subGreen, false);
            U.Lamp(g.transform, new Vector3(s * 1.2f, 3.6f, -1.1f), Pal.H("#47E08A"), 1.2f, 6f);
        }
        U.Box(g.transform, new Vector3(0, 0.05f, 0.3f), new Vector3(2f, 0.05f, 1.6f), k.dark, false);
        for (int i = 0; i < 5; i++) U.Box(g.transform, new Vector3(0, 0.12f + i * 0.0f, -0.8f + i * 0.35f), new Vector3(1.9f, 0.02f, 0.06f), Pal.Lit(Pal.H("#6A5E80"), 0.3f), false);
        var sign = U.Box(g.transform, new Vector3(0, 2.7f, 1.1f), new Vector3(2.6f, 0.7f, 0.12f), k.subWall, false);
        var lab = U.Label(g.transform, "SUBWAY", new Vector3(0, 2.7f, 1.03f), 0.9f, Pal.H("#7DFFB5")); lab.transform.localRotation = Quaternion.Euler(0, 180, 0);
        g.transform.localRotation = Quaternion.Euler(0, side > 0 ? -90 : 90, 0);
    }

    static void BarSign(Transform p, NycKit k, Vector3 pos, int side, System.Random r)
    {
        var g = U.Empty(p, "bar", pos); g.transform.localRotation = Quaternion.Euler(0, side > 0 ? -90 : 90, 0);
        U.Box(g.transform, Vector3.zero, new Vector3(3.2f, 1.4f, 0.15f), k.dark, false);
        U.Box(g.transform, new Vector3(0, 0, -0.1f), new Vector3(3.0f, 1.2f, 0.04f), r.Next(2) == 0 ? k.barRed : k.barBlue, false).transform.localScale = new Vector3(3.0f, 1.2f, 0.04f) * 0.98f;
        var tm = U.Label(g.transform, "BAR", new Vector3(0, 0, -0.16f), 1.7f, Pal.H("#FFF6FB")); tm.transform.localRotation = Quaternion.Euler(0, 180, 0);
        U.Lamp(g.transform, new Vector3(0, 0, -1.4f), Pal.H("#FF7FB5"), 1.6f, 8f);
    }

    static void PosterKiosk(Transform p, NycKit k, Vector3 pos, int side, int v)
    {
        var g = U.Empty(p, "poster", pos); g.transform.localRotation = Quaternion.Euler(0, side > 0 ? -90 : 90, 0);
        U.Box(g.transform, new Vector3(0, 1.4f, 0.1f), new Vector3(1.9f, 2.7f, 0.12f), k.dark, false);
        var q = U.Quad(g.transform, new Vector3(0, 1.4f, -0.04f), new Vector2(1.6f, 2.3f), v == 0 ? k.poster1 : k.poster2, Quaternion.Euler(0, 180, 0));
        U.Box(g.transform, new Vector3(-0.8f, 0.7f, 0.1f), new Vector3(0.1f, 1.4f, 0.1f), k.steel, false); U.Box(g.transform, new Vector3(0.8f, 0.7f, 0.1f), new Vector3(0.1f, 1.4f, 0.1f), k.steel, false);
    }

    /// <summary>Añade a un tramo de calle (40 m en Z) letreros BAR, metro, taxis, carteles de mariposa y semáforos.</summary>
    public static void NycChunk(Transform ch, NycKit k, System.Random r, int index)
    {
        int side = (index % 2 == 0) ? 1 : -1;
        BarSign(ch, k, new Vector3(side * 5.9f, 4.0f + (float)r.NextDouble() * 1.2f, 9 + (float)r.NextDouble() * 6), side, r);
        Subway(ch, k, new Vector3(-side * 7.3f, 0.2f, 26 + (float)r.NextDouble() * 6), -side);
        PosterKiosk(ch, k, new Vector3(-side * 7.7f, 0.2f, 12), -side, index % 2);
        PosterKiosk(ch, k, new Vector3(side * 7.7f, 0.2f, 33), side, (index + 1) % 2);
        Taxi(ch, k, new Vector3(side * 6.9f, 0.2f, 20 + (float)r.NextDouble() * 6), 0);
        if (index % 3 == 0) Taxi(ch, k, new Vector3(-side * 7.0f, 0.2f, 4), 180);
        TrafficLight(ch, k, new Vector3(5.2f, 0.2f, 38), 1, index % 3); TrafficLight(ch, k, new Vector3(-5.2f, 0.2f, 38), -1, index % 3);
        // cruce peatonal
        for (int i = -4; i <= 4; i++) U.Box(ch, new Vector3(i * 0.9f, 0.025f, 38.8f), new Vector3(0.5f, 0.02f, 2.4f), Pal.Lit(Pal.Cream * 0.9f, 0.3f), false);
        // cables con luces de cálida
        for (int i = 0; i < 8; i++) { float t = i / 7f; U.Sph(ch, new Vector3(Mathf.Lerp(-5.5f, 5.5f, t), 6.8f - Mathf.Sin(t * Mathf.PI) * 0.7f, 20), 0.09f, Pal.Glow(i % 2 == 0 ? Pal.H("#FFD9A0") : Pal.H("#FFB4D8"), 2.6f), false); }
        U.Box(ch, new Vector3(0, 6.9f, 20), new Vector3(11f, 0.02f, 0.02f), Pal.Lit(Pal.H("#2A2036"), 0.3f), false);
        NoCol(ch.gameObject);
    }

    /// <summary>Luna grande y estrellas fijas respecto al cielo (siguen a la cámara).</summary>
    public static void NycSky(Transform world)
    {
        var sky = new GameObject("SkyFollow").AddComponent<SkyFollow>(); sky.transform.SetParent(world, false);
        MoonDisc(sky.transform, new Vector3(-140, 190, 330), 38f);
        var r = new System.Random(77); var star = Pal.Glow(Pal.H("#FFF1E0"), 2.4f);
        for (int i = 0; i < 70; i++) { var v = Random.onUnitSphere; v.y = Mathf.Abs(v.y) * 0.7f + 0.12f; U.Sph(sky.transform, v.normalized * 380f, 0.7f + (float)r.NextDouble() * 0.9f, star, false); }
    }

    static void MoonDisc(Transform p, Vector3 pos, float rad)
    {
        var mm = Pal.Glow(Pal.H("#FFF1E8"), 2.6f);
        var m = U.Sph(p, pos, rad, mm, false);
        U.Sph(p, pos + new Vector3(0, 0, -2), rad * 1.28f, Pal.Sprite(Tex.SoftDot(), new Color(1f, 0.78f, 0.92f, 0.28f)), false);
        var crater = Pal.Lit(Pal.H("#E9D3E6"), 0.1f, 0.9f);
        foreach (var o in new[] { new Vector3(0.25f, 0.18f, -0.93f), new Vector3(-0.3f, -0.1f, -0.95f), new Vector3(0.05f, -0.35f, -0.93f) })
            U.Sph(p, pos + o.normalized * rad * 0.97f, rad * 0.14f, crater, false);
    }

    // ───────── CARRERA ─────────
    public static void RaceDress(Transform root, List<Vector3> pts, List<Vector3> rights, float width, Transform gate)
    {
        var r = new System.Random(31);
        // cerezos a ambos lados
        for (int i = 8; i < pts.Count - 8; i += 7)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                if (r.NextDouble() < 0.35) continue;
                Vector3 pos = pts[i] + rights[i] * (s * (width / 2 + 7f + (float)r.NextDouble() * 9f)) + Vector3.down * 0.2f;
                var t = YSPSDeco.CherryTree(root, pos, 1.6f + (float)r.NextDouble() * 1.2f, r); NoCol(t);
                if (i % 21 == 0) U.Lamp(t.transform, new Vector3(0, 6, 0), Pal.H("#FF9BD2"), 1.4f, 14f);
            }
        }
        // farolas rosadas
        for (int i = 20; i < pts.Count - 10; i += 28)
        {
            Vector3 pos = pts[i] + rights[i] * (-(width / 2 + 3.2f));
            var l = YSPSDeco.StreetLamp(root, pos, 7f, Pal.H("#FFB4D8"), false); NoCol(l);
        }
        // horizonte, luna, pétalos
        var sky = new GameObject("RaceSky").AddComponent<SkyFollow>(); sky.transform.SetParent(root, false);
        MoonDisc(sky.transform, new Vector3(-130, 150, 330), 46f);
        var wall = new Material[] { Pal.Textured(Tex.Windows(11, Pal.H("#241440"), Pal.H("#FFB6DA"), Pal.H("#FFE29A")), 0.2f, new Vector2(1, 1), 1.0f), Pal.Textured(Tex.Windows(12, Pal.H("#1A0E33"), Pal.H("#C9B3F0"), Pal.H("#FF9BD2")), 0.2f, new Vector2(1, 1), 1.0f) };
        for (int i = 0; i < 44; i++)
        {
            float a = i / 44f * Mathf.PI * 2f; float rad = 330f + (float)r.NextDouble() * 30f; float h = 40 + (float)r.NextDouble() * 110;
            var b = U.Box(sky.transform, new Vector3(Mathf.Cos(a) * rad, h / 2 - 60f, Mathf.Sin(a) * rad), new Vector3(26 + (float)r.NextDouble() * 26, h, 26 + (float)r.NextDouble() * 20), wall[i % 2], false);
            b.transform.rotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg + 90f, 0);
        }
        sky.petals = true;
        // banderín de meta a cuadros
        if (gate != null)
        {
            var chk = Tex.Checker(Color.white, Pal.H("#16101F"), 8, 16);
            var m = Pal.Textured(chk, 0.3f, new Vector2(6, 1), 0.35f);
            var ban = U.Quad(gate, new Vector3(0, 10.6f, -1.05f), new Vector2(18f, 2.0f), m, Quaternion.Euler(0, 180, 0));
            var ban2 = U.Quad(gate, new Vector3(0, 10.6f, 1.05f), new Vector2(18f, 2.0f), m, Quaternion.identity);
            U.Box(gate, new Vector3(0, 11.7f, 0), new Vector3(18.4f, 0.2f, 0.4f), Pal.Glow(Pal.H("#FF5FB8"), 2f), false);
            U.Box(gate, new Vector3(0, 9.5f, 0), new Vector3(18.4f, 0.2f, 0.4f), Pal.Glow(Pal.H("#FF5FB8"), 2f), false);
        }
    }
}

/// <summary>Sigue la posición de la cámara (sin rotar) para que el cielo parezca infinito. Opcional: pétalos cayendo.</summary>
public class SkyFollow : MonoBehaviour
{
    public bool petals; ParticleSystem ps; Transform cam;
    void Start()
    {
        if (!petals) return;
        var g = new GameObject("petals"); g.transform.SetParent(transform, false);
        ps = g.AddComponent<ParticleSystem>(); var main = ps.main; main.loop = true; main.startLifetime = 9f; main.startSpeed = 0.4f; main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.4f); main.maxParticles = 220; main.gravityModifier = 0.04f; main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startColor = new ParticleSystem.MinMaxGradient(Pal.H("#FFC4DD"), Pal.H("#FF8FC6"));
        var em = ps.emission; em.rateOverTime = 26;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(60, 8, 60); sh.position = new Vector3(0, 14, 0);
        var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World; vel.x = new ParticleSystem.MinMaxCurve(-2f, 2f); vel.z = new ParticleSystem.MinMaxCurve(-2f, 2f); vel.y = new ParticleSystem.MinMaxCurve(-1.4f, -0.5f);
        var rot = ps.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-2f, 2f);
        var rd = ps.GetComponent<ParticleSystemRenderer>(); rd.sharedMaterial = Pal.Sprite(Tex.SoftDot(), Color.white);
    }
    void LateUpdate()
    {
        if (cam == null) { var c = Camera.main; if (c != null) cam = c.transform; }
        if (cam == null) return;
        transform.position = cam.position;
        if (ps != null) ps.transform.position = cam.position;
    }
}
