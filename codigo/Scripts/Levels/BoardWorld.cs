using System.Collections.Generic;
using UnityEngine;

public class MPSway : MonoBehaviour { public float amp = 10f, speed = 1f; float ph; void Start() { ph = Random.value * 6.28f; } void Update() { transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * speed + ph) * amp); } }
public class MPSpin : MonoBehaviour { public Vector3 axis = Vector3.forward; public float speed = 30f; void Update() { transform.Rotate(axis, speed * Time.deltaTime, Space.Self); } }
public class MPPulse : MonoBehaviour { public float amp = 0.15f, speed = 4f; Vector3 s0; float ph; void Start() { s0 = transform.localScale; ph = Random.value * 6.28f; } void Update() { transform.localScale = s0 * (1f + Mathf.Sin(Time.time * speed + ph) * amp); } }

/// <summary>Texturas procedurales del tablero (casillas, flechas, portales...).</summary>
public static class MPTex
{
    static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { cache.Clear(); }
    static Color C(string h) { return Pal.H(h); }
    static Texture2D Get(string k, System.Func<Texture2D> f) { Texture2D t; if (!cache.TryGetValue(k, out t) || t == null) { t = f(); cache[k] = t; } return t; }

    public static void Star(Tex t, float cx, float cy, float R, float r, Color c)
    {
        for (int i = 0; i < 10; i++)
        {
            float a0 = Mathf.PI / 2 + i * Mathf.PI / 5, a1 = a0 + Mathf.PI / 5; float r0 = i % 2 == 0 ? R : r, r1 = i % 2 == 0 ? r : R;
            t.Tri(cx, cy, cx + Mathf.Cos(a0) * r0, cy + Mathf.Sin(a0) * r0, cx + Mathf.Cos(a1) * r1, cy + Mathf.Sin(a1) * r1, c);
        }
        t.Disc(cx, cy, r * 1.05f, c);
    }
    static Tex Base(string top, string bot, string border, string line)
    {
        var t = new Tex(256, 256, C(bot)).Grad(C(top), C(bot)); var b = C(border); var l = C(line);
        t.Rect(0, 0, 256, 12, b).Rect(0, 244, 256, 256, b).Rect(0, 0, 12, 256, b).Rect(244, 0, 256, 256, b);
        t.Rect(18, 18, 238, 20, l, 0.9f).Rect(18, 236, 238, 238, l, 0.9f).Rect(18, 18, 20, 238, l, 0.9f).Rect(236, 18, 238, 238, l, 0.9f);
        for (int i = 0; i < 4; i++) t.Disc(i % 2 == 0 ? 30 : 226, i < 2 ? 30 : 226, 5, l);
        return t;
    }
    public static Texture2D Top(TT type)
    {
        return Get("top" + type, () =>
        {
            Tex t;
            switch (type)
            {
                case TT.Heart:
                    t = Base("#FFCBE2", "#F3A0C6", "#D9779F", "#FFEAF3"); t.Heart(128, 112, 62, C("#B8456F")).Heart(128, 118, 58, C("#FF5FA2")).Heart(120, 134, 26, C("#FF9CC8")).Ellipse(98, 150, 10, 6, Color.white, 0.9f); break;
                case TT.Star:
                    t = Base("#FFE0EE", "#F6B3D2", "#D9779F", "#FFF4F8"); MPTex.Star(t, 128, 128, 84, 38, C("#C98A1A")); MPTex.Star(t, 128, 132, 74, 33, C("#FFD04A")); t.Ellipse(112, 150, 10, 5, Color.white, 0.8f); break;
                case TT.Broken:
                    t = Base("#BCC8F0", "#8D9BD6", "#5C6AA8", "#E3E9FF"); t.Heart(128, 112, 62, C("#1F1440")); t.Heart(124, 118, 52, C("#3A2A70"));
                    t.Line(130, 206, 112, 158, 9, C("#9AA7DC")).Line(112, 158, 140, 128, 9, C("#9AA7DC")).Line(140, 128, 118, 92, 9, C("#9AA7DC")).Line(118, 92, 134, 52, 9, C("#9AA7DC")); break;
                case TT.Memory:
                    t = Base("#DCCBF9", "#B59AE8", "#7C5CC4", "#F3EBFF"); t.Rect(78, 58, 182, 192, C("#7D62B8")).Rect(74, 66, 178, 200, Color.white).Rect(84, 100, 168, 190, C("#F7A8CE")).Rect(84, 100, 168, 140, C("#7A5AD0"), 0.8f).Heart(126, 150, 20, Color.white).Rect(104, 190, 150, 200, C("#FFD7E8"), 0.9f); break;
                case TT.Portal:
                    t = Base("#5A2AA8", "#2A1160", "#B07CFF", "#D9B8FF"); t.Ring(128, 128, 92, 8, C("#C79BFF")).Ring(128, 128, 70, 6, C("#9F6BFF"));
                    for (int k = 0; k < 130; k++) { float a = k * 0.32f, r = 8 + k * 0.62f; t.Disc(128 + Mathf.Cos(a) * r, 128 + Mathf.Sin(a) * r, 3.6f, Color.Lerp(C("#FFB6F0"), C("#E6D0FF"), k / 130f)); }
                    t.Disc(128, 128, 16, Color.white); break;
                case TT.PortalOut:
                    t = Base("#3B2C8A", "#1C1450", "#7CE0FF", "#BFF1FF"); t.Ring(128, 128, 92, 8, C("#7CE0FF")).Ring(128, 128, 62, 5, C("#B8F0FF")); MPTex.Star(t, 128, 128, 44, 20, C("#FFFFFF")); break;
                case TT.Eco:
                    t = Base("#2E1A46", "#120820", "#FF3FA0", "#7A2A6A"); t.Ellipse(128, 128, 84, 46, C("#FF3FA0")).Ellipse(128, 128, 66, 34, C("#1A0B28")).Disc(128, 128, 22, C("#FF8AC9")).Rect(124, 108, 132, 148, C("#1A0B28"));
                    t.Line(30, 60, 70, 96, 4, C("#FF3FA0"), 0.7f).Line(226, 196, 190, 160, 4, C("#FF3FA0"), 0.7f).Line(40, 210, 80, 176, 3, C("#FF3FA0"), 0.6f); break;
                case TT.Dice:
                    t = Base("#FFF8FB", "#F4DCE8", "#E8A9C6", "#FFFFFF"); t.Rect(64, 64, 192, 192, C("#D77AA2")).Rect(68, 70, 188, 192, C("#F7A8C8"));
                    t.Heart(100, 100, 13, Color.white).Heart(156, 100, 13, Color.white).Heart(128, 130, 13, Color.white).Heart(100, 160, 13, Color.white).Heart(156, 160, 13, Color.white); break;
                case TT.Start:
                    t = Base("#FFC8E2", "#F28FBE", "#E8C77A", "#FFF1C8"); t.Ring(128, 128, 84, 8, C("#E8C77A")).Heart(128, 112, 52, C("#FF5FA2")); MPTex.Star(t, 128, 150, 22, 10, C("#FFE08A")); break;
                case TT.Goal:
                    t = Base("#FFEBB0", "#E8C77A", "#FFFFFF", "#FFF8DC"); t.Heart(128, 112, 66, Color.white).Heart(128, 118, 56, C("#FF8AC0")); MPTex.Star(t, 128, 150, 26, 12, C("#FFE08A")); break;
                default:
                    t = Base("#E6DCEE", "#CFC2DE", "#A99BC0", "#F4EFFA"); t.Heart(128, 114, 56, C("#BFB0D4")); break;
            }
            return t.Noise(0.014f, (int)type + 3).Make();
        });
    }
    public static Texture2D Arrow() { return Get("arrow", () => { var t = new Tex(64, 64, new Color(1f, 0.85f, 0.95f, 0f)); var w = new Color(1f, 0.93f, 0.97f, 1f); t.Tri(32, 62, 6, 26, 58, 26, w).Rect(22, 4, 42, 28, w); return t.Make(); }); }
    public static Texture2D HeartSprite() { return Get("heart", () => { var t = new Tex(128, 128, new Color(1f, 1f, 1f, 0f)); t.Heart(64, 56, 36, Color.white); return t.Make(); }); }
    public static Texture2D StarSprite() { return Get("star", () => { var t = new Tex(128, 128, new Color(1f, 1f, 1f, 0f)); MPTex.Star(t, 64, 64, 56, 26, Color.white); return t.Make(); }); }
    public static Texture2D Swirl() { return Get("swirl", () => { var t = new Tex(256, 256, C("#4A1E96")).Grad(C("#7A3AD0"), C("#2A0F66")); for (int k = 0; k < 260; k++) { float a = k * 0.28f, r = 6 + k * 0.45f; float sz = 4 + k * 0.025f; t.Disc(128 + Mathf.Cos(a) * r, 128 + Mathf.Sin(a) * r, sz, Color.Lerp(C("#FFB6F0"), C("#E6D0FF"), k / 260f)); t.Disc(128 + Mathf.Cos(a + 3.14f) * r, 128 + Mathf.Sin(a + 3.14f) * r, sz * 0.8f, C("#8AD8FF"), 1.2f, 0.9f); } t.Disc(128, 128, 22, Color.white); return t.Make(); }); }
    public static Texture2D Soft() { return Get("soft", () => Tex.SoftDot()); }
    public static Texture2D RosePetal() { return Get("petal", () => { var t = new Tex(64, 64, new Color(1f, 0.7f, 0.85f, 0f)); t.Ellipse(32, 32, 14, 24, new Color(1f, 0.62f, 0.8f, 1f)); return t.Make(); }); }
    public static Texture2D Wood() { return Get("wood", () => { var t = new Tex(64, 64, C("#B98A6A")); var r = new System.Random(7); for (int i = 0; i < 14; i++) t.Rect(0, r.Next(64), 64, r.Next(64) + 1, C("#9A6E52"), 0.5f); return t.Noise(0.05f, 9).Make(); }); }
    static Texture2D[] pics;
    public static Texture2D[] Pictures()
    {
        if (pics != null && pics.Length > 0 && pics[0] != null) return pics;
        var l = new List<Texture2D>(); var a = Resources.LoadAll<Texture2D>("Puzzles"); foreach (var t in a) if (t != null) l.Add(t);
        var b = Resources.LoadAll<Texture2D>("Nyc/Screens"); foreach (var t in b) if (t != null) l.Add(t);
        var c = Resources.LoadAll<Texture2D>("Memories"); foreach (var t in c) if (t != null) l.Add(t);
        if (l.Count == 0) l.Add(PuzzleArt.Polaroid());
        foreach (var t in l) t.wrapMode = TextureWrapMode.Clamp; pics = l.ToArray(); return pics;
    }
}

/// <summary>Escenario del tablero: islas flotantes, nubes, cama, tocadiscos, portal de salida...</summary>
public static class MPWorld
{
    static Material stone, stoneDark, grass, gold, pinkSat, cream, glassM, white, wood, iron;
    static Vector2 V(float x, float y) { return new Vector2(x, y); }
    static void Mats()
    {
        stone = Pal.Lit(Pal.H("#8E7AAE"), 0.25f); stoneDark = Pal.Lit(Pal.H("#6B5A8C"), 0.15f); grass = Pal.Lit(Pal.H("#E2A9D8"), 0.3f); gold = Pal.Lit(Pal.Gold, 0.8f);
        pinkSat = Pal.Lit(Pal.H("#E9709F"), 0.75f); cream = Pal.Lit(Pal.H("#FFF1E0"), 0.35f); white = Pal.Lit(Pal.H("#FFF4F8"), 0.5f);
        wood = Pal.Lit(Pal.H("#B98A6A"), 0.3f); iron = Pal.Lit(Pal.H("#F4E9F0"), 0.7f);
        glassM = Pal.Glass(new Color(0.9f, 0.95f, 1f, 0.22f));
    }

    // ───────── pieza de tablero ─────────
    public static void BuildTile(Transform T, Tile t)
    {
        var g = U.Empty(T, "casilla" + t.id, t.pos); t.root = g.transform;
        float s = t.isNode ? 3.9f : 3.5f;
        var slab = YSPSSoft.Make(g.transform, Vector3.zero, new Vector3(s, 0.5f, s), Pal.Lit(Pal.H("#F4E2EE"), 0.45f), 0.14f, 0f, 0f, true, "bloque"); t.col = slab.GetComponent<Collider>();
        YSPSSoft.Make(g.transform, new Vector3(0, -0.24f, 0), new Vector3(s + 0.2f, 0.2f, s + 0.2f), gold, 0.08f, 0f, 0f, false, "base");
        var q = U.Quad(g.transform, new Vector3(0, 0.262f, 0), new Vector2(s - 0.34f, s - 0.34f), Pal.Textured(MPTex.Top(t.type), 0.45f, null, 0.28f), Quaternion.Euler(90, 0, 0)); t.topR = q.GetComponent<Renderer>();
        YSPSDeco.RockS(g.transform, new Vector3(0, -0.34f, 0), s * 0.5f, 3.2f + (t.id % 5) * 0.8f, (t.id % 2 == 0) ? stone : stoneDark, t.id + 7);
        if (t.type == TT.Portal || t.type == TT.PortalOut) { var l = U.Lamp(g.transform, new Vector3(0, 1.6f, 0), t.type == TT.Portal ? Pal.H("#B07CFF") : Pal.H("#7CE0FF"), 1.4f, 7f); }
        if (t.type == TT.Memory) { var l = U.Lamp(g.transform, new Vector3(0, 1.6f, 0), Pal.H("#C9B3F0"), 0.8f, 5f); }
    }
    public static void SetTileType(Tile t, TT type) { t.type = type; if (t.topR != null) { var m = Pal.Textured(MPTex.Top(type), 0.45f, null, 0.28f); t.topR.sharedMaterial = m; } }

    public static void Connectors(Transform T, List<Tile> tiles)
    {
        var arrowM = Pal.Sprite(MPTex.Arrow()); var dot = Pal.Glow(Pal.H("#FFC9E4"), 1.3f);
        foreach (var a in tiles) foreach (var b in a.next)
        {
            Vector3 pa = a.pos, pb = b.pos; Vector3 d = pb - pa; float len = d.magnitude; Vector3 dir = d / len; Vector3 flat = new Vector3(dir.x, 0, dir.z).normalized;
            float s0 = (a.isNode ? 2.1f : 1.9f), s1 = len - (b.isNode ? 2.1f : 1.9f);
            if (s1 - s0 < 0.6f) continue;
            // adoquines de camino
            int n = Mathf.Max(1, Mathf.RoundToInt((s1 - s0) / 0.85f));
            for (int i = 0; i <= n; i++)
            {
                float k = s0 + (s1 - s0) * i / n; var p = pa + dir * k;
                var st = U.Cyl(T, p + Vector3.down * 0.12f, 0.34f, 0.16f, (i % 2 == 0) ? Pal.Lit(Pal.H("#F4C9DE"), 0.4f) : Pal.Lit(Pal.H("#D9B3E8"), 0.4f), false);
            }
            // flecha de dirección
            var mid = pa + dir * (s0 + (s1 - s0) * 0.5f) + Vector3.up * 0.1f;
            var ar = U.Quad(T, mid, new Vector2(0.95f, 0.95f), arrowM, Quaternion.LookRotation(Vector3.down, flat));
        }
    }

    // ───────── decoración ─────────
    static GameObject Holder(Transform p, string n, Vector3 pos, Quaternion? rot = null) { var g = new GameObject(n); g.transform.SetParent(p, false); g.transform.localPosition = pos; if (rot.HasValue) g.transform.localRotation = rot.Value; return g; }

    public static GameObject Bow(Transform p, Vector3 pos, float s, Quaternion rot)
    {
        var g = Holder(p, "mono", pos, rot); var m = pinkSat; var d = Pal.Lit(Pal.H("#C8427A"), 0.6f);
        for (int sd = -1; sd <= 1; sd += 2)
        {
            var loop = U.Sph(g.transform, new Vector3(sd * 1.35f * s, 0.1f * s, 0), 1f, m); loop.transform.localScale = new Vector3(2.3f * s, 1.6f * s, 0.7f * s); loop.transform.localRotation = Quaternion.Euler(0, 0, sd * -14);
            var inner = U.Sph(g.transform, new Vector3(sd * 1.35f * s, 0.1f * s, -0.28f * s), 1f, d); inner.transform.localScale = new Vector3(1.4f * s, 0.9f * s, 0.4f * s); inner.transform.localRotation = Quaternion.Euler(0, 0, sd * -14);
            var tail = U.Box(g.transform, new Vector3(sd * 0.6f * s, -1.5f * s, 0.1f * s), new Vector3(0.75f * s, 2.4f * s, 0.12f * s), m, false); tail.transform.localRotation = Quaternion.Euler(0, 0, sd * 16);
        }
        U.Sph(g.transform, Vector3.zero, 0.6f * s, d); return g;
    }
    public static GameObject Column(Transform p, Vector3 pos, float h, bool broken)
    {
        Vector2[] pr = broken ? new[] { V(1.0f, 0), V(1.0f, .35f), V(.72f, .5f), V(.62f, .8f), V(.56f, h * .6f), V(.5f, h * .75f), V(.36f, h * .8f), V(.01f, h * .72f) }
                              : new[] { V(1.0f, 0), V(1.0f, .35f), V(.72f, .5f), V(.62f, .8f), V(.56f, h - 1f), V(.66f, h - .7f), V(1.0f, h - .4f), V(1.0f, h), V(.01f, h) };
        var g = YSPSDeco.MeshObj(p, YSPSDeco.LatheSmooth(pr, 16, "columna"), cream, pos, 1f); return g;
    }
    public static void Roses(Transform p, Vector3 pos, float s, System.Random r)
    {
        var g = Holder(p, "rosal", pos); var leaf = Pal.Lit(Pal.H("#3F8A74"), 0.3f);
        for (int i = 0; i < 5; i++) { var l = U.Sph(g.transform, new Vector3((float)(r.NextDouble() - 0.5f) * 1.3f * s, 0.35f * s, (float)(r.NextDouble() - 0.5f) * 1.1f * s), 0.55f * s, leaf); l.transform.localScale = new Vector3(1.1f, 0.7f, 1.0f) * 1.1f * s; }
        string[] cols = { "#FF6FA8", "#E0457F", "#FFB3D2", "#FFFFFF", "#FF4F8F" };
        for (int i = 0; i < 8; i++) { var c = Pal.Lit(Pal.H(cols[i % cols.Length]), 0.55f, 0.2f); var rs = U.Sph(g.transform, new Vector3((float)(r.NextDouble() - 0.5f) * 1.6f * s, (0.5f + (float)r.NextDouble() * 0.5f) * s, (float)(r.NextDouble() - 0.5f) * 1.2f * s), 0.22f * s, c); rs.transform.localScale = new Vector3(1f, 0.85f, 1f) * 0.45f * s; }
    }
    public static GameObject Swing(Transform p, Vector3 pos, float len)
    {
        var root = Holder(p, "columpio", pos); var rnd = new System.Random(pos.GetHashCode());
        YSPSDeco.Cloud(root.transform, new Vector3(0, 0.8f, 0), 1.6f, Pal.Lit(Pal.H("#FFE3F4"), 0.05f, 0.55f), rnd);
        var pivot = Holder(root.transform, "pivote", Vector3.zero); var sw = pivot.AddComponent<MPSway>(); sw.amp = 9; sw.speed = 0.9f;
        var rope = Pal.Lit(Pal.H("#E8D0B8"), 0.2f);
        RNGeo.Limb(pivot.transform, new Vector3(-0.8f, 0, 0), new Vector3(-0.8f, -len, 0), 0.05f, rope); RNGeo.Limb(pivot.transform, new Vector3(0.8f, 0, 0), new Vector3(0.8f, -len, 0), 0.05f, rope);
        YSPSSoft.Make(pivot.transform, new Vector3(0, -len, 0), new Vector3(2.0f, 0.16f, 0.8f), wood, 0.06f, 0f, 0f, false, "asiento");
        Bow(pivot.transform, new Vector3(0.8f, -len * 0.2f, -0.1f), 0.18f, Quaternion.identity);
        return root;
    }
    public static GameObject Vinyl(Transform p, Vector3 pos, float r, Quaternion rot)
    {
        var g = Holder(p, "vinilo", pos, rot); var blk = Pal.Lit(Pal.H("#150F1E"), 0.9f); var gr = Pal.Lit(Pal.H("#2A2238"), 0.9f);
        var disc = U.Cyl(g.transform, Vector3.zero, r, 0.12f, blk, false); disc.transform.localRotation = Quaternion.Euler(90, 0, 0);
        for (int i = 0; i < 3; i++) { var rg = U.Cyl(g.transform, new Vector3(0, 0, -0.065f), r * (0.55f + i * 0.14f), 0.01f, gr, false); rg.transform.localRotation = Quaternion.Euler(90, 0, 0); }
        var lab = U.Cyl(g.transform, new Vector3(0, 0, -0.07f), r * 0.34f, 0.02f, Pal.Lit(Pal.H("#FF8AC0"), 0.5f, 0.3f), false); lab.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var hole = U.Cyl(g.transform, new Vector3(0, 0, -0.085f), r * 0.05f, 0.02f, white, false); hole.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var sh = U.Quad(g.transform, new Vector3(r * 0.35f, r * 0.35f, -0.075f), new Vector2(r * 0.7f, r * 0.12f), Pal.Sprite(MPTex.Soft(), new Color(1, 1, 1, 0.5f)), Quaternion.Euler(0, 0, 45));
        return g;
    }
    static Mesh halfL, halfR;
    static Mesh Half(bool left)
    {
        if (left && halfL != null) return halfL; if (!left && halfR != null) return halfR;
        var poly = new List<Vector2>(); int n = 28;
        for (int i = 0; i <= n; i++) { float t = left ? Mathf.PI + Mathf.PI * i / n : Mathf.PI * i / n; poly.Add(RNGeo.HeartPt(t)); }
        float y0 = -0.5f, y1 = 0.2586f; int zn = 6;
        if (left) { for (int k = 1; k < zn; k++) poly.Add(new Vector2((k % 2 == 0 ? 0.035f : -0.035f), Mathf.Lerp(y1, y0, k / (float)zn) * 1f)); }
        else { for (int k = zn - 1; k >= 1; k--) poly.Add(new Vector2((k % 2 == 0 ? 0.035f : -0.035f), Mathf.Lerp(y1, y0, k / (float)zn))); }
        var m = RNGeo.Fan(poly, 0f); if (left) halfL = m; else halfR = m; return m;
    }
    public static GameObject BrokenHeart(Transform p, Vector3 pos, float s)
    {
        var g = Holder(p, "corazon_roto", pos); var mat = Pal.Lit(Pal.H("#FF7DB8"), 0.6f, 0.5f); Pal.TwoSided(mat);
        var a = RNGeo.MeshObj(g.transform, "izq", Half(true), mat, new Vector3(-0.1f * s, 0, 0), Vector3.one * s); a.transform.localRotation = Quaternion.Euler(0, 0, 9);
        var b = RNGeo.MeshObj(g.transform, "der", Half(false), mat, new Vector3(0.1f * s, -0.05f * s, 0), Vector3.one * s); b.transform.localRotation = Quaternion.Euler(0, 0, -9);
        return g;
    }
    public static GameObject Picture(Transform p, Vector3 pos, Vector2 size, Texture tex, Quaternion rot)
    {
        var g = Holder(p, "cuadro", pos, rot); float t = 0.16f;
        YSPSSoft.Make(g.transform, Vector3.zero, new Vector3(size.x + t * 2, size.y + t * 2, 0.14f), gold, 0.05f, 0f, 0f, false, "marco");
        U.Quad(g.transform, new Vector3(0, 0, -0.085f), size, Pal.Sprite(tex), Quaternion.identity); return g;
    }
    public static GameObject Bed(Transform p, Vector3 pos, float yaw)
    {
        var g = Holder(p, "cama", pos, Quaternion.Euler(0, yaw, 0)); var pk = Pal.Lit(Pal.H("#F3A6C8"), 0.4f); var pk2 = Pal.Lit(Pal.H("#E88BB5"), 0.4f); var bl = Pal.Lit(Pal.H("#A8C8F0"), 0.35f);
        var rug = U.Cyl(g.transform, new Vector3(0, 0.05f, 0.3f), 3.2f, 0.1f, Pal.Lit(Pal.H("#8FB8E8"), 0.2f), false); rug.transform.localScale = new Vector3(rug.transform.localScale.x * 1.1f, rug.transform.localScale.y, rug.transform.localScale.z * 0.85f);
        YSPSSoft.Make(g.transform, new Vector3(0, 0.75f, 0), new Vector3(2.6f, 0.8f, 3.6f), pk, 0.3f, 0.05f, 0f, false, "colchon");
        YSPSSoft.Make(g.transform, new Vector3(0, 1.25f, 0.5f), new Vector3(2.75f, 0.28f, 2.6f), pk2, 0.12f, 0.05f, 0f, false, "manta");
        YSPSSoft.Make(g.transform, new Vector3(-0.65f, 1.38f, -1.15f), new Vector3(1.1f, 0.4f, 0.8f), bl, 0.18f, 0.08f, 0f, false, "almohada");
        YSPSSoft.Make(g.transform, new Vector3(0.65f, 1.38f, -1.15f), new Vector3(1.1f, 0.4f, 0.8f), bl, 0.18f, 0.08f, 0f, false, "almohada");
        for (int sx = -1; sx <= 1; sx += 2) { U.Cyl(g.transform, new Vector3(sx * 1.4f, 1.35f, -1.9f), 0.07f, 2.7f, iron, false); U.Cyl(g.transform, new Vector3(sx * 1.4f, 0.55f, 1.9f), 0.07f, 1.1f, iron, false); U.Sph(g.transform, new Vector3(sx * 1.4f, 2.75f, -1.9f), 0.12f, iron); }
        for (int i = 0; i < 7; i++) { float x = -1.2f + i * 0.4f; U.Cyl(g.transform, new Vector3(x, 1.7f, -1.9f), 0.03f, 1.2f, iron, false); }
        U.Box(g.transform, new Vector3(0, 2.3f, -1.9f), new Vector3(2.8f, 0.07f, 0.07f), iron, false); U.Box(g.transform, new Vector3(0, 1.1f, -1.9f), new Vector3(2.8f, 0.07f, 0.07f), iron, false);
        for (int i = 0; i < 6; i++) { float a = i / 5f * Mathf.PI; var sp = U.Sph(g.transform, new Vector3(Mathf.Cos(a) * 0.5f, 2.45f + Mathf.Sin(a) * 0.35f, -1.9f), 0.07f, iron); }
        // lámpara de noche
        U.Cyl(g.transform, new Vector3(2.4f, 0.55f, -1.3f), 0.25f, 1.1f, Pal.Lit(Pal.H("#8FC8E0"), 0.5f), false); var sh = U.Cyl(g.transform, new Vector3(2.4f, 1.35f, -1.3f), 0.4f, 0.5f, Pal.Glow(Pal.H("#FFE9A8"), 1.2f), false);
        U.Lamp(g.transform, new Vector3(2.4f, 1.5f, -1.3f), Pal.H("#FFE9A8"), 1.0f, 8f);
        return g;
    }
    public static GameObject RecordPlayer(Transform p, Vector3 pos, float s, float yaw)
    {
        var g = Holder(p, "tocadiscos", pos, Quaternion.Euler(0, yaw, 0)); g.transform.localScale = Vector3.one * s;
        var pk = Pal.Lit(Pal.H("#E8A0BC"), 0.45f); var pk2 = Pal.Lit(Pal.H("#F4C4D6"), 0.4f); var plate = Pal.Lit(Pal.H("#5A5865"), 0.4f);
        YSPSSoft.Make(g.transform, new Vector3(0, 0.6f, 0), new Vector3(5.2f, 1.2f, 3.6f), pk, 0.2f, 0.03f, 0f, false, "caja");
        U.Box(g.transform, new Vector3(0, 1.22f, 0), new Vector3(4.6f, 0.05f, 3.0f), plate, false);
        var lid = Holder(g.transform, "tapa", new Vector3(0, 1.2f, 1.8f)); lid.transform.localRotation = Quaternion.Euler(-100, 0, 0);
        YSPSSoft.Make(lid.transform, new Vector3(0, 0, -1.8f), new Vector3(5.2f, 0.4f, 3.6f), pk2, 0.15f, 0.03f, 0f, false, "tapa");
        var vm = Pal.Lit(Pal.H("#1B1424"), 0.85f);
        RNGeo.MeshObj(g.transform, "vinilo_corazon", RNGeo.Heart("mpheartdisc", 0.07f, 0.02f), vm, new Vector3(-0.6f, 1.3f, -0.05f), new Vector3(2.3f, 2.3f, 2.3f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        var lab = U.Cyl(g.transform, new Vector3(-0.6f, 1.34f, -0.05f), 0.4f, 0.03f, Pal.Lit(Pal.H("#8FD0F0"), 0.5f, 0.3f), false);
        var arm = RNGeo.Limb(g.transform, new Vector3(1.4f, 1.5f, 0.6f), new Vector3(-0.1f, 1.38f, -0.4f), 0.05f, iron); U.Sph(g.transform, new Vector3(1.5f, 1.45f, 0.65f), 0.25f, Pal.Lit(Pal.H("#2A2430"), 0.5f));
        U.Sph(g.transform, new Vector3(1.9f, 1.28f, -0.9f), 0.12f, Pal.Lit(Pal.H("#1B1424"), 0.3f)); U.Sph(g.transform, new Vector3(1.9f, 1.28f, -0.5f), 0.1f, Pal.Lit(Pal.H("#1B1424"), 0.3f));
        U.Box(g.transform, new Vector3(0, 0.9f, -1.83f), new Vector3(1.2f, 0.18f, 0.06f), gold, false);
        return g;
    }
    public static GameObject GlobeOnBooks(Transform p, Vector3 pos, float s)
    {
        var g = Holder(p, "globo", pos); g.transform.localScale = Vector3.one * s;
        string[] bc = { "#7FA9B8", "#9AB8C8", "#C9B3F0", "#8E9BC8" };
        for (int i = 0; i < 4; i++) { var b = YSPSSoft.Make(g.transform, new Vector3((i % 2 - 0.5f) * 0.2f, 0.28f + i * 0.5f, 0), new Vector3(3.4f - i * 0.1f, 0.42f, 2.4f), Pal.Lit(Pal.H(bc[i]), 0.3f), 0.06f, 0f, 0f, false, "libro"); b.transform.localRotation = Quaternion.Euler(0, i * 7 - 10, 0); U.Box(g.transform, new Vector3(0.05f, 0.28f + i * 0.5f, 1.2f), new Vector3(3.2f, 0.34f, 0.04f), cream, false).transform.localRotation = Quaternion.Euler(0, i * 7 - 10, 0); }
        var gl = U.Sph(g.transform, new Vector3(0, 3.5f, 0), 1.9f, glassM);
        var d = Vinyl(g.transform, new Vector3(0, 2.2f, 0), 1.1f, Quaternion.Euler(-70, 0, 0));
        var c1 = U.Cyl(g.transform, new Vector3(-0.25f, 3.0f, 0), 0.16f, 1.3f, Pal.Lit(Pal.H("#FF8AC0"), 0.4f), false); var c2 = U.Cyl(g.transform, new Vector3(0.25f, 3.0f, 0), 0.16f, 1.3f, Pal.Lit(Pal.H("#F4F0F4"), 0.4f), false);
        U.Sph(g.transform, new Vector3(-0.25f, 3.75f, 0), 0.14f, Pal.Glow(Pal.H("#FFE08A"), 2f)); U.Sph(g.transform, new Vector3(0.25f, 3.75f, 0), 0.14f, Pal.Glow(Pal.H("#FFE08A"), 2f));
        U.Lamp(g.transform, new Vector3(0, 3.8f, -0.5f), Pal.H("#FFD7A0"), 1.2f, 9f);
        return g;
    }
    public static GameObject Teardrop(Transform p, Vector3 pos, float s)
    {
        var g = Holder(p, "lagrima", pos); g.transform.localScale = Vector3.one * s;
        var pr = new List<Vector2>(); int n = 14; for (int i = 0; i <= n; i++) { float t = i / (float)n; float y = t * 5.2f; float r = Mathf.Sin(Mathf.Pow(1f - t, 0.62f) * Mathf.PI) * 1.8f * (1f - 0.1f * t); if (i == n) r = 0.01f; pr.Add(V(Mathf.Max(0.01f, r), y)); }
        var m = Pal.Glass(new Color(0.55f, 0.78f, 1f, 0.5f)); YSPSDeco.MeshObj(g.transform, YSPSDeco.LatheSmooth(pr.ToArray(), 20, "lagrima"), m, Vector3.zero, 1f);
        var hair = Pal.Lit(Pal.H("#2A2A4A"), 0.2f); var skin = Pal.Lit(Pal.H("#E8A8B8"), 0.3f);
        U.Sph(g.transform, new Vector3(0, 1.5f, 0), 0.7f, skin).transform.localScale = new Vector3(1.0f, 1.3f, 1.0f); U.Sph(g.transform, new Vector3(0.1f, 1.9f, 0.05f), 0.55f, hair);
        U.Sph(g.transform, new Vector3(0, 0.8f, 0), 0.8f, Pal.Lit(Pal.H("#C9A8E8"), 0.3f)).transform.localScale = new Vector3(1.4f, 1.1f, 1.0f);
        U.Lamp(g.transform, new Vector3(0, 1.8f, -1.5f), Pal.H("#BFE0FF"), 1.0f, 8f);
        return g;
    }
    public static GameObject Arch(Transform p, Vector3 pos)
    {
        var g = Holder(p, "salida", pos); var heartM = Pal.Lit(Pal.H("#FF6FB0"), 0.7f, 0.6f);
        const float S = 11f; const int N = 64; var C = new Vector3(0, 7.2f, 0);
        // portal en forma de corazón (fondo violeta brillante) + marco de corazón hecho de tubos
        var fill = new System.Collections.Generic.List<Vector2>(); var ring = new Vector3[N];
        for (int i = 0; i < N; i++) { var q = RNGeo.HeartPt(i * Mathf.PI * 2f / N); fill.Add(RNGeo.HeartC + (q - RNGeo.HeartC) * 0.95f); ring[i] = C + new Vector3(q.x, q.y, 0) * S; }
        RNGeo.MeshObj(g.transform, "portal_corazon", RNGeo.Fan(fill, 0f), Pal.Glow(Pal.H("#7A3CE0"), 1.5f), C, Vector3.one * S);
        var swirl = U.Quad(g.transform, new Vector3(0, 7.6f, -0.15f), new Vector2(7.2f, 7.2f), Pal.Sprite(MPTex.Swirl()), Quaternion.identity); swirl.AddComponent<MPSpin>().speed = 28f;
        for (int i = 0; i < N; i++)
        {
            var a = ring[i] + new Vector3(0, 0, -0.35f); var b = ring[(i + 1) % N] + new Vector3(0, 0, -0.35f);
            RNGeo.Limb(g.transform, a, b, 0.5f, heartM); U.Sph(g.transform, a, 0.5f, heartM, false);
            if (i % 4 == 0) U.Sph(g.transform, a + new Vector3(0, 0, -0.35f), 0.34f, Pal.Lit(Pal.Gold, 0.8f), false);
        }
        for (int sx = -1; sx <= 1; sx += 2) { Column(g.transform, new Vector3(sx * 7.2f, -0.1f, 0.4f), 6.2f, false); }
        Bow(g.transform, new Vector3(0, 11.4f, -0.9f), 1.1f, Quaternion.identity);
        var lb = U.Label(g.transform, "SALIDA", new Vector3(0, 13.9f, -0.5f), 2.1f, Pal.H("#FFF1B8")); lb.gameObject.AddComponent<MPPulse>().amp = 0.06f;
        U.Lamp(g.transform, new Vector3(0, 6.5f, -3f), Pal.H("#E0B8FF"), 3.2f, 24f);
        return g;
    }
    static void Cluster(Transform P, Transform F, System.Random r, Vector3 c, float rad, int kind)
    {
        for (int i = 0; i < 3; i++) { float a = (float)r.NextDouble() * 6.28f; var o = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * rad * (0.6f + (float)r.NextDouble() * 0.5f); Roses(P, c + o + Vector3.up * 0.05f, 0.8f + (float)r.NextDouble() * 0.5f, r); }
    }

    public static void Build(Transform T, List<Tile> tiles)
    {
        Mats(); var stat = new GameObject("estatico").transform; stat.SetParent(T, false); var flo = new GameObject("flotante").transform; flo.SetParent(T, false);
        var r = new System.Random(21);
        foreach (var t in tiles) BuildTile(T, t);
        Connectors(stat, tiles);
        // ── islas de los nodos ──
        foreach (var t in tiles) if (t.isNode)
        {
            float rad = t.type == TT.Goal ? 9f : 7f;
            YSPSDeco.RockS(stat, t.pos + Vector3.down * 0.3f, rad, 12f, stone, t.id + 40); U.Cyl(stat, t.pos + Vector3.down * 0.18f, rad * 0.97f, 0.22f, grass, false);
            for (int i = 0; i < 14; i++) { float a = i / 14f * 6.28f; U.Sph(stat, t.pos + new Vector3(Mathf.Cos(a), -0.1f, Mathf.Sin(a)) * rad * 0.95f, 0.3f, Pal.Lit(Pal.H("#F4C4E4"), 0.3f)); }
        }
        Vector3 N(string seg) { foreach (var t in tiles) if (t.isNode && t.seg == seg) return t.pos; return Vector3.zero; }
        // START: moño gigante, dado grande, columna
        var s0 = N("S");
        Bow(stat, s0 + new Vector3(-4.8f, 3.2f, 3.6f), 1.6f, Quaternion.Euler(0, 20, 0));
        var bd = YSPSSoft.Make(stat, s0 + new Vector3(-6.2f, 1.7f, -2.8f), Vector3.one * 3.1f, Pal.Lit(Pal.H("#F7A8C8"), 0.5f), 0.45f, 0.04f, 0f, false, "dado_grande"); bd.transform.localRotation = Quaternion.Euler(12, 28, 8);
        for (int i = 0; i < 3; i++) { var hp = U.Quad(stat, s0 + new Vector3(-6.2f, 1.7f, -2.8f) + new Vector3(0, 0, 0), new Vector2(0.7f, 0.7f), Pal.Sprite(MPTex.HeartSprite()), Quaternion.identity); hp.transform.SetParent(bd.transform, false); hp.transform.localPosition = new Vector3((i - 1) * 0.5f, (i - 1) * -0.35f, -0.52f); hp.transform.localScale = new Vector3(0.3f, 0.3f, 1f); }
        Column(stat, s0 + new Vector3(-9f, 0f, 1f), 6.5f, false); Column(stat, s0 + new Vector3(-3.5f, 0f, 6f), 4f, true);
        var st = U.Label(stat, "START", s0 + new Vector3(-0.5f, 4.6f, 3.4f), 2.0f, Pal.H("#FFE9A8"));
        // J1: columpio + cerezo + cuadros
        var j1 = N("J1"); Swing(flo, j1 + new Vector3(2.5f, 10f, 6f), 6.5f); YSPSDeco.CherryTree(stat, j1 + new Vector3(-5.5f, -0.1f, 5.5f), 0.65f, r); Roses(stat, j1 + new Vector3(4.5f, 0, 4f), 1.2f, r);
        // J2: cama
        var j2 = N("J2"); Bed(stat, j2 + new Vector3(-1.5f, 0.0f, 4.2f), 195f); Roses(stat, j2 + new Vector3(4.2f, 0, -2f), 1.1f, r); Column(stat, j2 + new Vector3(-5f, 0, -2f), 5.5f, true);
        // J3: globo sobre libros
        var j3 = N("J3"); GlobeOnBooks(stat, j3 + new Vector3(0.5f, 0f, -4.6f), 1.15f); Roses(stat, j3 + new Vector3(-4.5f, 0, 2f), 1.1f, r); YSPSDeco.ChessPiece(stat, 1, j3 + new Vector3(4.4f, 0, 3f), 2.6f, white);
        // J4: tocadiscos
        var j4 = N("J4"); RecordPlayer(stat, j4 + new Vector3(-1f, 0f, -5.6f), 1.2f, 8f); Roses(stat, j4 + new Vector3(5f, 0, 1f), 1.2f, r); Column(stat, j4 + new Vector3(5.5f, 0, -3f), 6.2f, false);
        // J5: lágrima
        var j5 = N("J5"); Teardrop(stat, j5 + new Vector3(3.5f, 0.0f, -4f), 1.15f); Roses(stat, j5 + new Vector3(-4.5f, 0, -3f), 1.1f, r); YSPSDeco.CherryTree(stat, j5 + new Vector3(-5.5f, -0.1f, 4.5f), 0.6f, r);
        // J6: columpio + cerezos + vinilo gigante
        var j6 = N("J6"); Swing(flo, j6 + new Vector3(-3f, 10f, 5f), 6.5f); YSPSDeco.CherryTree(stat, j6 + new Vector3(5.5f, -0.1f, 4.5f), 0.7f, r); Vinyl(stat, j6 + new Vector3(-4.5f, 3.2f, 3f), 2.6f, Quaternion.Euler(8, 25, 12));
        // salida
        Arch(stat, N("F") + new Vector3(2.5f, 0f, 3.5f));
        Roses(stat, N("F") + new Vector3(-5.5f, 0, 2f), 1.4f, r); Roses(stat, N("F") + new Vector3(6f, 0, -1f), 1.3f, r);
        // ── decoración a lo largo del camino (desordenada) ──
        foreach (var t in tiles)
        {
            if (t.isNode) continue; int h = t.id * 7919 % 100;
            Vector3 side = new Vector3(Mathf.Sin(t.id * 2.3f), 0, Mathf.Cos(t.id * 2.3f)); side.Normalize(); Vector3 c = t.pos + side * (3.8f + (h % 3));
            if (h < 14) Roses(stat, c, 0.8f + (h % 5) * 0.1f, r);
            else if (h < 22) Column(stat, c, 3f + (h % 4), h % 2 == 0);
            else if (h < 28) YSPSDeco.ChessPiece(stat, h, c, 1.5f + (h % 3) * 0.4f, h % 2 == 0 ? white : Pal.Lit(Pal.H("#2C1B45"), 0.5f));
            else if (h < 33) YSPSDeco.CherryTree(stat, c, 0.4f + (h % 4) * 0.05f, r);
            else if (h < 38) { var pp = U.Quad(stat, t.pos + side * 2.6f + Vector3.up * 0.12f, new Vector2(0.9f, 1.1f), Pal.Sprite(PuzzleArt.Note(h)), Quaternion.Euler(90, h * 17, 0)); }
        }
        // ── cielo, nubes, objetos flotantes ──
        var cl = Pal.Lit(Pal.H("#FFE3F4"), 0.05f, 0.55f); var cl2 = Pal.Lit(Pal.H("#E0C4FA"), 0.05f, 0.45f); var rn = new System.Random(5);
        for (int i = 0; i < 110; i++)
            YSPSDeco.Cloud(stat, new Vector3((float)(rn.NextDouble() * 280 - 130), -28f + (float)rn.NextDouble() * 24f, (float)(rn.NextDouble() * 190 - 85)), 3.5f + (float)rn.NextDouble() * 7f, i % 3 == 0 ? cl2 : cl, rn);
        for (int i = 0; i < 26; i++)
            YSPSDeco.Cloud(stat, new Vector3((float)(rn.NextDouble() * 300 - 140), 18f + (float)rn.NextDouble() * 22f, 70f + (float)rn.NextDouble() * 80f), 6f + (float)rn.NextDouble() * 8f, i % 3 == 0 ? cl2 : cl, rn);
        // castillo lejano
        var tw = Pal.Lit(Pal.H("#B79AE0"), 0.2f, 0.25f);
        for (int i = 0; i < 9; i++) { float h = 14 + (i * 37 % 11) * 2.4f; var pr = new[] { V(2.6f, 0), V(2.6f, h), V(3.3f, h), V(.01f, h + 7f) }; YSPSDeco.MeshObj(stat, YSPSDeco.LatheSmooth(pr, 10, "torre"), tw, new Vector3(-20f + i * 9f, -14f, 150f + (i % 3) * 6f), 1f); }
        var sun = U.Sph(stat, new Vector3(35, 62, 170), 16f, Pal.Glow(Pal.H("#FFCBE8"), 1.6f));
        // objetos flotantes: cuadros, vinilos, corazones rotos, globos, estrellas
        var pics = MPTex.Pictures(); int placed = 0, guard = 0;
        while (placed < 64 && guard++ < 700)
        {
            Vector3 d = new Vector3((float)(r.NextDouble() * 190 - 105), (float)(r.NextDouble() * 46 - 14), (float)(r.NextDouble() * 120 - 58));
            bool bad = false; foreach (var t in tiles) { float dx = t.pos.x - d.x, dz = t.pos.z - d.z; if (dx * dx + dz * dz < 64f && d.y > t.pos.y - 6f && d.y < t.pos.y + 16f) { bad = true; break; } }
            if (bad) continue; placed++;
            GameObject o; var rot = Quaternion.Euler((float)(r.NextDouble() * 24 - 12), (float)(r.NextDouble() * 70 - 35), (float)(r.NextDouble() * 30 - 15));
            switch (placed % 6)
            {
                case 0: case 1: { var tx = pics[r.Next(pics.Length)]; float asp = tx.width / (float)tx.height; float hh = 3.4f + (float)r.NextDouble() * 2f; o = Picture(flo, d, new Vector2(hh * asp, hh), tx, rot); break; }
                case 2: o = Vinyl(flo, d, 1.6f + (float)r.NextDouble() * 1.2f, rot); break;
                case 3: o = BrokenHeart(flo, d, 3f + (float)r.NextDouble() * 2.5f); break;
                case 4: o = RNGeo.MeshObj(flo, "globo_corazon", RNGeo.Heart("mpballoon", 0.6f, 0.15f), Pal.Lit(r.NextDouble() > 0.5 ? Pal.H("#FF7DB8") : Pal.H("#C9B3F0"), 0.8f, 0.3f), d, Vector3.one * (2.2f + (float)r.NextDouble() * 1.4f)); break;
                default: o = U.Quad(flo, d, new Vector2(2f, 2f), Pal.Sprite(MPTex.StarSprite(), Pal.H("#FFE08A")), Quaternion.identity); break;
            }
            var f = o.AddComponent<Floaty>(); f.amp = 0.7f; f.speed = 0.2f + (float)r.NextDouble() * 0.4f; f.spin = placed % 6 < 2 ? 0f : 6f + (float)r.NextDouble() * 14f;
        }
        // pétalos y chispas que flotan
        var pe = U.Empty(T, "petalos", new Vector3(-8, 14, 0)); var ps = pe.AddComponent<ParticleSystem>(); var main = ps.main; main.loop = true; main.startLifetime = 16f; main.startSpeed = 0.4f; main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
        main.maxParticles = 260; main.simulationSpace = ParticleSystemSimulationSpace.World; main.gravityModifier = 0.01f; main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.7f, 0.86f, 0.9f), new Color(1f, 0.95f, 0.98f, 0.9f));
        var em = ps.emission; em.rateOverTime = 18; var shp = ps.shape; shp.shapeType = ParticleSystemShapeType.Box; shp.scale = new Vector3(150, 18, 100);
        var rd = ps.GetComponent<ParticleSystemRenderer>(); rd.sharedMaterial = Pal.Sprite(MPTex.RosePetal(), Color.white);
        var rot2 = ps.rotationOverLifetime; rot2.enabled = true; rot2.z = new ParticleSystem.MinMaxCurve(-1.2f, 1.2f);
        var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World; vel.x = new ParticleSystem.MinMaxCurve(0.2f, 0.8f); vel.y = new ParticleSystem.MinMaxCurve(-0.4f, 0.2f); vel.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
        YSPSCombine.Chunk(stat);
    }
}
