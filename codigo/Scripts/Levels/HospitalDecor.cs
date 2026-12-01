using System.Collections.Generic;
using UnityEngine;

// ═════════════════════════ TEXTURAS DEL HOSPITAL (todo procedural) ═════════════════════════
/// <summary>Texturas hechas en código a partir de tus fotos: paredes de parches menta/verde azulado/rosa con azulejo de ladrillo,
/// suelo de ajedrez verde/crema, caja de rayos X, bloques de vidrio naranja.</summary>
public static class HTex
{
    static Color C(string h) => Pal.H(h);
    static float Rf(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }
    static Color D(Color c, float k) { return new Color(c.r * k, c.g * k, c.b * k, 1f); }
    static Color Jit(System.Random r, Color c, float a) { float k = Rf(r, -a, a); return new Color(Mathf.Clamp01(c.r + k), Mathf.Clamp01(c.g + k), Mathf.Clamp01(c.b + k), 1f); }
    static Texture2D Rep(Texture2D t) { t.wrapMode = TextureWrapMode.Repeat; return t; }

    public static Texture2D Wall(int variant)
    {
        var r = new System.Random(500 + variant); const int w = 256, h = 256;
        Color[][] pals = {
            new[] { C("#7FB59D"), C("#3F8A86"), C("#D7A3B2"), C("#CFC9A6"), C("#5E9C9A") },
            new[] { C("#D7A3B2"), C("#7FB59D"), C("#B8607F"), C("#CFC9A6"), C("#9FCBB8") },
            new[] { C("#3F8A86"), C("#CFC39A"), C("#D7A3B2"), C("#6FA58F"), C("#2F6E70") } };
        Color[] bricks = { C("#4F8F8C"), C("#B87F94"), C("#6E9B7E") };
        var pal = pals[variant % 3]; var t = new Tex(w, h, D(pal[0], 0.8f));
        // parches de pintura (mural de retales)
        for (int i = 0; i < 18; i++)
        {
            float x0 = Rf(r, -20, w - 30), y0 = Rf(r, 92, h - 40), ww = Rf(r, 50, 120), hh = Rf(r, 36, 90); var c = D(pal[r.Next(pal.Length)], 0.82f);
            t.Rect(x0, y0, x0 + ww, Mathf.Min(h, y0 + hh), c);
            t.Rect(x0, y0, x0 + ww, y0 + 1.5f, Color.black, 0.25f); t.Rect(x0, y0, x0 + 1.5f, Mathf.Min(h, y0 + hh), Color.black, 0.2f);
        }
        // zócalo de azulejo tipo ladrillo
        t.Rect(0, 0, w, 96, C("#34393A"));
        for (int row = 0; row < 8; row++)
        {
            float y0 = row * 12, off = (row % 2) * 14; var bc = bricks[variant % 3];
            for (float x = -off; x < w; x += 28) t.Rect(x + 1, y0 + 1, x + 27, y0 + 11, D(Jit(r, bc, 0.05f), 0.85f));
        }
        t.Rect(0, 92, w, 98, D(pal[1], 0.55f)); t.Rect(0, 97, w, 98.5f, Color.white, 0.18f);
        // humedad, goteras y manchas
        for (int i = 0; i < 8; i++) { float x = Rf(r, 0, w), len = Rf(r, 30, 100); t.Rect(x, h - len, x + Rf(r, 2, 5), h, Color.black, 0.12f); }
        for (int i = 0; i < 8; i++) t.Disc(Rf(r, 0, w), Rf(r, 10, h), Rf(r, 14, 40), Color.black, 8f, 0.09f);
        for (int i = 0; i < 4; i++) t.Disc(Rf(r, 0, w), Rf(r, 150, h), Rf(r, 12, 26), C("#2D4A2F"), 8f, 0.12f);
        return Rep(t.Noise(0.035f, variant + 7).Make());
    }
    public static Texture2D Floor()
    {
        var r = new System.Random(77); var t = new Tex(128, 128, C("#CFC9A8"));
        for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) if ((x + y) % 2 == 0) t.Rect(x * 16, y * 16, x * 16 + 16, y * 16 + 16, C("#5E8F7A"));
        for (int i = 0; i <= 8; i++) { t.Rect(i * 16 - 0.5f, 0, i * 16 + 0.5f, 128, Color.black, 0.28f); t.Rect(0, i * 16 - 0.5f, 128, i * 16 + 0.5f, Color.black, 0.28f); }
        for (int i = 0; i < 12; i++) t.Disc(Rf(r, 0, 128), Rf(r, 0, 128), Rf(r, 8, 24), Color.black, 6f, 0.13f);
        for (int i = 0; i < 3; i++) { float x = Rf(r, 10, 118), y = Rf(r, 10, 118); t.Line(x, y, x + Rf(r, -30, 30), y + Rf(r, -30, 30), 1.2f, Color.black, 0.5f); }
        return Rep(t.Noise(0.05f, 4).Make());
    }
    public static Texture2D Ceil()
    {
        var r = new System.Random(81); var t = new Tex(128, 128, C("#7C8581"));
        for (int i = 0; i <= 2; i++) { t.Rect(i * 64 - 1, 0, i * 64 + 1, 128, Color.black, 0.4f); t.Rect(0, i * 64 - 1, 128, i * 64 + 1, Color.black, 0.4f); }
        for (int i = 0; i < 10; i++) t.Disc(Rf(r, 0, 128), Rf(r, 0, 128), Rf(r, 8, 24), C("#3A2F22"), 6f, 0.2f);
        return Rep(t.Noise(0.04f, 5).Make());
    }
    public static Texture2D XRay()
    {
        var t = new Tex(128, 96, C("#0D171C")); var bone = C("#BFD8E6");
        t.Ellipse(40, 50, 22, 32, C("#274150"), 0.7f); t.Ellipse(88, 50, 22, 32, C("#274150"), 0.7f);
        t.Line(64, 6, 64, 90, 4, bone, 0.9f); for (int i = 0; i < 12; i++) t.Disc(64, 10 + i * 7, 3.4f, bone, 1f, 0.8f);
        for (int i = 0; i < 7; i++) { float y = 78 - i * 8; t.Line(64, y, 30 - i * 0.5f, y - 10, 2f, bone, 0.75f); t.Line(64, y, 98 + i * 0.5f, y - 10, 2f, bone, 0.75f); }
        t.Ellipse(52, 40, 7, 9, C("#E3EFF6"), 0.5f);
        t.Rect(0, 0, 128, 3, Color.white, 0.5f); t.Rect(0, 93, 128, 96, Color.white, 0.5f);
        return t.Noise(0.03f, 9).Make();
    }
    public static Texture2D GlassBlock()
    {
        var t = new Tex(128, 128, C("#8C4A12"));
        for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++)
        {
            float x0 = x * 32 + 3, y0 = y * 32 + 3; t.Rect(x0, y0, x0 + 26, y0 + 26, C("#E39A3A")); t.Rect(x0 + 4, y0 + 4, x0 + 22, y0 + 22, C("#F2B85E"));
            t.Disc(x0 + 8, y0 + 18, 4, Color.white, 2f, 0.55f); t.Rect(x0, y0, x0 + 26, y0 + 2, C("#B8680F"));
        }
        return t.Noise(0.03f, 11).Make();
    }
}

// ═════════════════════════ DECORADO ═════════════════════════
public class HDecor
{
    public Material[] wall = new Material[3]; public Material floor, ceil, wood, iron, white, yarn, rubber, steel, teal, tealDark, pink, mattress, cream, amber, slat, paper, pipe, dark, screen, redGlow;
    public Material xray, glassBlock, moon;
    public HDecor()
    {
        for (int i = 0; i < 3; i++) wall[i] = Pal.Textured(HTex.Wall(i), 0.2f);
        floor = Pal.Textured(HTex.Floor(), 0.35f); ceil = Pal.Textured(HTex.Ceil(), 0.1f);
        wood = Pal.Lit(Pal.H("#5E4330"), 0.3f); iron = Pal.Lit(Pal.H("#D8D6D0"), 0.55f); white = Pal.Lit(Pal.H("#C9C6BE"), 0.25f); yarn = Pal.Lit(Pal.H("#B3182D"), 0.2f);
        rubber = Pal.Lit(Pal.H("#1E1B22"), 0.3f); steel = Pal.Lit(Pal.H("#9AA0A4"), 0.8f); teal = Pal.Lit(Pal.H("#2F7F7E"), 0.35f); tealDark = Pal.Lit(Pal.H("#1F5558"), 0.3f);
        pink = Pal.Lit(Pal.H("#D99AB4"), 0.3f); mattress = Pal.Lit(Pal.H("#B9B4A2"), 0.1f); cream = Pal.Lit(Pal.H("#D8CFA8"), 0.25f); amber = Pal.Glow(Pal.H("#F0A040"), 1.6f);
        slat = Pal.Lit(Pal.H("#AFB5B8"), 0.4f); paper = Pal.Lit(Pal.H("#D7D3C6"), 0.1f); pipe = Pal.Lit(Pal.H("#5D6664"), 0.5f); dark = Pal.Lit(Pal.H("#0E0F12"), 0.1f);
        screen = Pal.Glow(Pal.H("#5CFF9A"), 1.8f); redGlow = Pal.Glow(Pal.H("#FF2A3A"), 2.4f);
        xray = Pal.Textured(HTex.XRay(), 0.2f, null, 1.1f); glassBlock = Pal.Textured(HTex.GlassBlock(), 0.7f, null, 0.8f); moon = Pal.Lit(Pal.H("#2A3C58"), 0.8f, 0.7f);
    }

    /// <summary>Marco de una pared: origen en la superficie interior, +Z hacia dentro del cuarto, +Y arriba.</summary>
    public Transform Frame(Transform parent, Vector3 cellCenter, Vector3 dv, float inset)
    {
        var g = new GameObject("pared"); g.transform.SetParent(parent, false); g.transform.position = cellCenter + dv * (HospitalScene.T / 2f - inset); g.transform.rotation = Quaternion.LookRotation(-dv); return g.transform;
    }
    public static void Face(TextMesh tm) { tm.transform.localRotation = Quaternion.Euler(0, 180, 0); }

    // ───────── tramo de hilo rojo enredado (de la foto de la cama) ─────────
    void Seg(Transform p, Vector3 a, Vector3 b, float th)
    {
        var g = U.Cyl(p, (a + b) * 0.5f, th, (b - a).magnitude + 0.01f, yarn, false); g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
    }
    public void Yarn(Transform p, Vector3 a, Vector3 b, System.Random r, float sag, float th = 0.011f)
    {
        int n = 7; Vector3 prev = a;
        for (int i = 1; i <= n; i++)
        {
            float k = i / (float)n; Vector3 q = Vector3.Lerp(a, b, k); q.y -= Mathf.Sin(k * Mathf.PI) * sag;
            if (i < n) q += new Vector3((float)(r.NextDouble() - 0.5) * 0.08f, (float)(r.NextDouble() - 0.5) * 0.08f, (float)(r.NextDouble() - 0.5) * 0.05f);
            Seg(p, prev, q, th); prev = q;
        }
    }
    public void WallWires(Transform f, System.Random r)
    {
        int n = 2 + r.Next(3);
        for (int i = 0; i < n; i++)
        {
            Vector3 a = new Vector3(-1.3f + (float)r.NextDouble() * 0.5f, 0.6f + (float)r.NextDouble() * 2.2f, 0.04f), b = new Vector3(0.8f + (float)r.NextDouble() * 0.6f, 0.6f + (float)r.NextDouble() * 2.2f, 0.04f + (float)r.NextDouble() * 0.05f);
            Yarn(f, a, b, r, 0.25f + (float)r.NextDouble() * 0.3f, 0.009f);
        }
    }

    // ───────── objetos de pared ─────────
    public void Lightbox(Transform f, float x, System.Random r)
    {
        U.Box(f, new Vector3(x, 1.55f, 0.05f), new Vector3(1.3f, 0.98f, 0.1f), wood, false);
        var m = new Material(xray); var q = U.Quad(f, new Vector3(x, 1.55f, 0.108f), new Vector2(1.12f, 0.8f), m, Quaternion.Euler(0, 180, 0));
        var l = U.Lamp(f, new Vector3(x, 1.55f, 0.6f), Pal.H("#9CC8FF"), 0.5f, 3.2f); var fl = l.gameObject.AddComponent<FlickerLight>(); fl.l = l; fl.m = m; fl.em = Color.white * 0.55f;
    }
    public void Window(Transform f, float x, System.Random r)
    {
        U.Box(f, new Vector3(x, 1.7f, 0.05f), new Vector3(1.5f, 1.2f, 0.1f), white, false); U.Box(f, new Vector3(x, 1.7f, 0.108f), new Vector3(1.32f, 1.02f, 0.02f), moon, false);
        int n = 9; int open = r.Next(3, 6);
        for (int i = 0; i < n; i++)
        {
            float y = 2.15f - i * 0.1f; if (i > open) y = 2.15f - open * 0.1f - (i - open) * 0.015f;   // persiana a medio subir
            var s = U.Box(f, new Vector3(x, y, 0.13f), new Vector3(1.3f, 0.07f, 0.012f), slat, false); s.transform.localRotation = Quaternion.Euler(r.Next(2) == 0 ? -14 : 18, 0, 0);
        }
        U.Cyl(f, new Vector3(x + 0.55f, 1.1f, 0.14f), 0.01f, 1.0f, steel, false);
    }
    public void GlassWall(Transform f, float x)
    {
        U.Box(f, new Vector3(x, 1.5f, 0.05f), new Vector3(1.75f, 1.55f, 0.1f), wood, false); U.Quad(f, new Vector3(x, 1.5f, 0.108f), new Vector2(1.6f, 1.4f), glassBlock, Quaternion.Euler(0, 180, 0));
        var l = U.Lamp(f, new Vector3(x, 1.5f, 0.8f), Pal.H("#FFA23A"), 0.8f, 4.5f);
    }
    public void Plaque(Transform f, float x, string txt)
    {
        U.Box(f, new Vector3(x, 1.9f, 0.03f), new Vector3(0.9f, 0.34f, 0.04f), cream, false); var tm = U.Label(f, txt, new Vector3(x, 1.9f, 0.06f), 0.13f, Pal.H("#2F6E70")); Face(tm);
    }
    public void Curtain(Transform f, System.Random r)
    {
        var c1 = Pal.Lit(Pal.H("#6F8F86"), 0.1f, 0.0f); var c2 = Pal.Lit(Pal.H("#5B7A74"), 0.1f, 0.0f);
        U.Box(f, new Vector3(0, 2.7f, 0.2f), new Vector3(2.4f, 0.04f, 0.04f), steel, false);
        for (int i = 0; i < 8; i++) U.Sph(f, new Vector3(-1.05f + i * 0.3f, 1.4f, 0.2f + (i % 2) * 0.07f), 0.5f, i % 2 == 0 ? c1 : c2, false).transform.localScale = new Vector3(0.3f, 2.6f, 0.1f);
    }
    public void Rail(Transform f) { U.Cyl(f, new Vector3(0, 0.95f, 0.07f), 0.03f, HospitalScene.T * 0.9f, steel, false).transform.localRotation = Quaternion.Euler(0, 0, 90); }

    // ───────── mobiliario ─────────
    public void Bed(Transform p, Vector3 pos, float yaw, System.Random r, bool yarnOn = true)
    {
        var b = U.Empty(p, "cama", pos).transform; b.localRotation = Quaternion.Euler(0, yaw, 0);
        U.Box(b, new Vector3(0, 0.5f, 0), new Vector3(0.9f, 0.06f, 1.95f), iron);                                       // somier
        U.Box(b, new Vector3(0, 0.6f, 0), new Vector3(0.84f, 0.14f, 1.85f), mattress, false);
        U.Box(b, new Vector3(0, 0.72f, -0.72f), new Vector3(0.5f, 0.1f, 0.34f), white, false);                          // almohada
        U.Box(b, new Vector3(0.02f, 0.69f, 0.3f), new Vector3(0.86f, 0.05f, 1.2f), Pal.Lit(Pal.H("#8DA39C"), 0.1f), false);   // manta
        for (int e = -1; e <= 1; e += 2)
        {
            float z = e * 0.98f, hh = e < 0 ? 1.12f : 0.82f;
            for (int s = -1; s <= 1; s += 2) U.Cyl(b, new Vector3(s * 0.43f, hh / 2f, z), 0.02f, hh, iron, false);
            U.Cyl(b, new Vector3(0, hh, z), 0.02f, 0.88f, iron, false).transform.localRotation = Quaternion.Euler(0, 0, 90);
            for (int k = -3; k <= 3; k++) U.Cyl(b, new Vector3(k * 0.12f, (hh + 0.5f) / 2f, z), 0.008f, hh - 0.5f, iron, false);
        }
        for (int s = -1; s <= 1; s += 2) for (int e = -1; e <= 1; e += 2) U.Sph(b, new Vector3(s * 0.43f, 0.06f, e * 0.98f), 0.05f, rubber, false);
        if (yarnOn)
        {   // hilo rojo enredado sobre la cama y colgando
            for (int i = 0; i < 6; i++)
            {
                Vector3 a = new Vector3((float)(r.NextDouble() - 0.5) * 0.7f, 0.74f, (float)(r.NextDouble() - 0.5) * 1.6f), c = new Vector3((float)(r.NextDouble() - 0.5) * 0.9f, 0.7f + (float)r.NextDouble() * 0.4f, (float)(r.NextDouble() - 0.5) * 1.8f);
                Yarn(b, a, c, r, 0.12f);
            }
            Yarn(b, new Vector3(0.43f, 1.12f, -0.98f), new Vector3(0.43f, 0.05f, 0.4f), r, 0.2f); Yarn(b, new Vector3(-0.43f, 1.12f, -0.98f), new Vector3(0.1f, 0.5f, 0.7f), r, 0.3f);
        }
    }
    public void Cart(Transform p, Vector3 pos, float yaw, System.Random r, List<Light> flick)
    {
        var c = U.Empty(p, "carrito", pos).transform; c.localRotation = Quaternion.Euler(0, yaw, 0);
        U.Box(c, new Vector3(0, 0.78f, 0), new Vector3(0.85f, 0.05f, 0.55f), steel); U.Box(c, new Vector3(0, 0.3f, 0), new Vector3(0.8f, 0.04f, 0.5f), steel, false);
        for (int x = -1; x <= 1; x += 2) for (int z = -1; z <= 1; z += 2) { U.Cyl(c, new Vector3(x * 0.4f, 0.4f, z * 0.25f), 0.015f, 0.76f, steel, false); U.Sph(c, new Vector3(x * 0.4f, 0.05f, z * 0.25f), 0.05f, rubber, false); }
        // máquinas retro con diales
        var body = Pal.Lit(Pal.H("#B9B29A"), 0.3f);
        U.Box(c, new Vector3(-0.17f, 0.97f, 0), new Vector3(0.45f, 0.32f, 0.4f), body, false);
        for (int i = 0; i < 3; i++) { var d = U.Cyl(c, new Vector3(-0.3f + i * 0.13f, 0.99f, 0.205f), 0.035f, 0.03f, rubber, false); d.transform.localRotation = Quaternion.Euler(90, 0, 0); }
        U.Box(c, new Vector3(-0.17f, 1.09f, 0.205f), new Vector3(0.36f, 0.05f, 0.012f), Pal.Glow(Pal.H("#E8C060"), 1.2f), false);
        U.Box(c, new Vector3(0.22f, 0.93f, 0.02f), new Vector3(0.3f, 0.26f, 0.3f), Pal.Lit(Pal.H("#8E8B7B"), 0.3f), false);           // televisor CRT
        var sm = new Material(screen); U.Box(c, new Vector3(0.22f, 0.94f, 0.172f), new Vector3(0.22f, 0.18f, 0.01f), sm, false);
        var l = U.Lamp(c, new Vector3(0.22f, 1.0f, 0.5f), Pal.H("#5CFF9A"), 0.35f, 2.2f); var fk = l.gameObject.AddComponent<FlickerLight>(); fk.l = l; fk.m = sm; fk.em = Pal.H("#5CFF9A");
        // suero junto al carrito
        IVStand(c, new Vector3(0.62f, 0, 0.1f), r, false);
    }
    public void IVStand(Transform p, Vector3 pos, System.Random r, bool collide)
    {
        var iv = U.Empty(p, "suero", pos).transform; var bag = Pal.Glass(new Color(1f, 0.55f, 0.65f, 0.7f));
        U.Cyl(iv, new Vector3(0, 0.95f, 0), 0.018f, 1.9f, steel, collide);
        for (int i = 0; i < 4; i++) { float a = i * 1.5708f; U.Box(iv, new Vector3(Mathf.Cos(a) * 0.18f, 0.03f, Mathf.Sin(a) * 0.18f), new Vector3(0.36f, 0.03f, 0.04f), steel, false).transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0); }
        U.Sph(iv, new Vector3(0.12f, 1.62f, 0), 0.1f, bag, false).transform.localScale = new Vector3(0.18f, 0.32f, 0.08f); U.Box(iv, new Vector3(0.06f, 1.82f, 0), new Vector3(0.16f, 0.03f, 0.03f), steel, false);
        Yarn(iv, new Vector3(0.12f, 1.46f, 0), new Vector3(0.45f, 0.1f, 0.3f), r, 0.2f, 0.006f);
    }
    public void Wheelchair(Transform p, Vector3 pos, float yaw)
    {
        var wc = U.Empty(p, "silla_ruedas", pos).transform; wc.localRotation = Quaternion.Euler(0, yaw, 0);
        U.Box(wc, new Vector3(0, 0.5f, 0), new Vector3(0.5f, 0.06f, 0.5f), rubber, false); U.Box(wc, new Vector3(0, 0.85f, -0.22f), new Vector3(0.5f, 0.6f, 0.05f), rubber, false);
        for (int k = -1; k <= 1; k += 2) { U.Cyl(wc, new Vector3(k * 0.3f, 0.32f, 0), 0.32f, 0.03f, steel, false).transform.localRotation = Quaternion.Euler(0, 0, 90); U.Sph(wc, new Vector3(k * 0.26f, 0.08f, 0.3f), 0.07f, rubber, false); U.Box(wc, new Vector3(k * 0.26f, 0.7f, 0), new Vector3(0.04f, 0.04f, 0.5f), steel, false); }
        wc.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.8f, 1f, 0.7f);
    }
    public void Gurney(Transform p, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "camilla", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        U.Box(g, new Vector3(0, 0.6f, 0), new Vector3(0.8f, 0.07f, 1.9f), steel); U.Box(g, new Vector3(0, 0.7f, 0), new Vector3(0.74f, 0.11f, 1.8f), mattress, false);
        var sheet = U.Sph(g, new Vector3(0, 0.88f, 0.1f), 0.5f, white, false); sheet.transform.localScale = new Vector3(0.5f, 0.22f, 1.5f);           // bulto bajo la sábana
        for (int i = 0; i < 4; i++) U.Cyl(g, new Vector3(i % 2 == 0 ? -0.35f : 0.35f, 0.3f, i < 2 ? -0.8f : 0.8f), 0.05f, 0.6f, steel, false);
    }
    public void HeatLamp(Transform p, Vector3 pos, List<Light> flick)
    {
        var h = U.Empty(p, "lampara_calor", pos).transform; var warm = new Material(Pal.Glow(Pal.H("#FF8A2A"), 2.6f));
        for (int i = 0; i < 16; i++) { float a = i / 16f * Mathf.PI * 2; U.Sph(h, new Vector3(Mathf.Cos(a) * 0.5f, 0, Mathf.Sin(a) * 0.5f), 0.07f, warm, false); }
        U.Cyl(h, new Vector3(0, 0.25f, 0), 0.02f, 0.5f, steel, false); U.Cyl(h, Vector3.zero, 0.55f, 0.03f, Pal.Lit(Pal.H("#3A3A3C"), 0.4f), false);
        var l = U.Lamp(h, new Vector3(0, -0.4f, 0), Pal.H("#FF9A3A"), 1.6f, 7f); var f = l.gameObject.AddComponent<FlickerLight>(); f.l = l; f.m = warm; f.em = Pal.H("#FF8A2A"); flick?.Add(l);
    }
    public void Papers(Transform p, System.Random r, Vector3 c, int n)
    {
        for (int i = 0; i < n; i++) { var q = U.Box(p, c + new Vector3((float)(r.NextDouble() - 0.5) * 2.3f, 0.012f, (float)(r.NextDouble() - 0.5) * 2.3f), new Vector3(0.28f, 0.006f, 0.21f), paper, false); q.transform.localRotation = Quaternion.Euler(0, (float)r.NextDouble() * 360, 0); }
    }
    public void Pipes(Transform p, Vector3 c, bool alongX)
    {
        var g = U.Cyl(p, c + new Vector3(0, 3.05f, 0), 0.07f, HospitalScene.T, pipe, false); g.transform.localRotation = Quaternion.Euler(alongX ? 0 : 90, 0, alongX ? 90 : 0);
        var g2 = U.Cyl(p, c + new Vector3(alongX ? 0 : 0.25f, 3.0f, alongX ? 0.25f : 0), 0.04f, HospitalScene.T, pipe, false); g2.transform.localRotation = g.transform.localRotation;
    }
}

// ═════════════════════════ RECUERDOS FANTASMA ═════════════════════════
/// <summary>Material translúcido de un fantasma: permite aparecer, titilar al ser alumbrado y disolverse.</summary>
public class GhostVisual : MonoBehaviour
{
    public readonly List<Material> mats = new List<Material>(); readonly List<Color> baseCols = new List<Color>(); public float alpha = 1f;
    public Material Add(Material m) { mats.Add(m); baseCols.Add(m.color); return m; }
    public void SetAlpha(float k) { alpha = k; for (int i = 0; i < mats.Count; i++) { var c = baseCols[i]; c.a *= k; mats[i].color = c; } }
}

public static class HGhostModels
{
    public static string Name(int kind) { switch (kind) { case 1: return "Espectro"; case 2: return "Novia fantasma"; case 3: return "Niña fantasma"; case 4: return "Enfermera fantasma"; case 5: return "Alma errante"; default: return "Sombra"; } }

    // cuerpo de sábana flotante: cabeza, falda que se ensancha, dobladillo ondulado, brazos caídos, ojos huecos y boca
    static void Sheet(Transform t, Material body, Material dark, Material eyes, float h, float w, bool arms)
    {
        U.Sph(t, new Vector3(0, h * 0.84f, 0), 0.23f * w, body, false);
        for (int i = 0; i < 6; i++) { float k = i / 5f; U.Sph(t, new Vector3(0, h * (0.70f - 0.115f * i), 0), Mathf.Lerp(0.20f, 0.40f, k) * w, body, false); }
        for (int j = 0; j < 8; j++) { float a = j / 8f * 6.2832f; U.Sph(t, new Vector3(Mathf.Cos(a) * 0.36f * w, h * 0.10f + (j % 2) * 0.09f, Mathf.Sin(a) * 0.36f * w), 0.13f * w, body, false); }
        for (int s = -1; s <= 1; s += 2)
        {
            var sock = U.Sph(t, new Vector3(s * 0.085f * w, h * 0.86f, 0.19f * w), 0.055f * w, dark, false); sock.transform.localScale = new Vector3(0.11f * w, 0.17f * w, 0.06f * w);
            U.Sph(t, new Vector3(s * 0.085f * w, h * 0.855f, 0.225f * w), 0.022f * w, eyes, false);
            if (arms) { var a = U.Cyl(t, new Vector3(s * 0.33f * w, h * 0.55f, 0.16f * w), 0.05f * w, 0.55f * w, body, false); a.transform.localRotation = Quaternion.Euler(62f, 0f, s * 14f); }
        }
        var mouth = U.Sph(t, new Vector3(0, h * 0.775f, 0.2f * w), 0.05f * w, dark, false); mouth.transform.localScale = new Vector3(0.09f * w, 0.16f * w, 0.05f * w);
    }

    public static GhostVisual Build(int kind, Transform parent)
    {
        var root = new GameObject("visual"); root.transform.SetParent(parent, false); var gv = root.AddComponent<GhostVisual>(); var t = root.transform;
        Material body = gv.Add(Pal.Glass(new Color(0.86f, 0.82f, 1f, 0.55f))), pale = gv.Add(Pal.Glass(new Color(1f, 0.86f, 0.94f, 0.6f))), dark = gv.Add(Pal.Glass(new Color(0.04f, 0.01f, 0.09f, 0.92f))), eyes = Pal.Glow(Pal.H("#FF3050"), 3f);
        Color tint = Pal.H("#B8A0FF");
        switch (kind)
        {
            case 2:   // novia fantasma: vestido largo, velo y ramo
                Sheet(t, pale, dark, eyes, 2.15f, 0.8f, true);
                U.Box(t, new Vector3(0, 1.72f, -0.2f), new Vector3(0.5f, 0.75f, 0.02f), body, false); U.Box(t, new Vector3(0, 1.96f, 0.0f), new Vector3(0.46f, 0.05f, 0.34f), body, false);
                U.Sph(t, new Vector3(0, 1.0f, 0.42f), 0.11f, Pal.Glow(Pal.H("#FFB0D0"), 1.6f), false); tint = Pal.H("#FFB0D0"); break;
            case 3:   // niña fantasma: pequeña, con el pelo largo cayendo sobre la cara
                Sheet(t, body, dark, eyes, 1.25f, 0.7f, true);
                for (int i = 0; i < 9; i++) { float a = i / 9f * 6.2832f; var hr = U.Cyl(t, new Vector3(Mathf.Cos(a) * 0.17f, 0.78f, Mathf.Sin(a) * 0.17f - 0.02f), 0.025f, 0.55f, dark, false); hr.transform.localRotation = Quaternion.Euler(Mathf.Sin(a) * 9f, 0, -Mathf.Cos(a) * 9f); }
                tint = Pal.H("#FF9ACB"); break;
            case 4:   // enfermera fantasma: cofia con cruz roja y delantal
                Sheet(t, body, dark, eyes, 1.95f, 0.95f, true);
                U.Box(t, new Vector3(0, 1.98f, 0), new Vector3(0.36f, 0.12f, 0.28f), pale, false); U.Box(t, new Vector3(0, 1.99f, 0.15f), new Vector3(0.1f, 0.03f, 0.02f), eyes, false); U.Box(t, new Vector3(0, 1.99f, 0.15f), new Vector3(0.03f, 0.1f, 0.02f), eyes, false);
                U.Box(t, new Vector3(0, 0.85f, 0.36f), new Vector3(0.5f, 0.8f, 0.03f), pale, false); tint = Pal.H("#FF7088"); break;
            case 5:   // alma errante: una luz con estela que se desliza
                U.Sph(t, new Vector3(0, 1.3f, 0), 0.3f, pale, false);
                for (int i = 1; i <= 6; i++) U.Sph(t, new Vector3(0, 1.3f - i * 0.12f, -i * 0.2f), 0.3f - i * 0.04f, body, false);
                for (int s = -1; s <= 1; s += 2) { var sk = U.Sph(t, new Vector3(s * 0.1f, 1.34f, 0.24f), 0.06f, dark, false); sk.transform.localScale = new Vector3(0.11f, 0.17f, 0.06f); U.Sph(t, new Vector3(s * 0.1f, 1.33f, 0.27f), 0.024f, eyes, false); }
                tint = Pal.H("#7CFFB0"); break;
            default:  // espectro: la sábana clásica, alto y silencioso
                Sheet(t, body, dark, eyes, 1.95f, 1.0f, true); break;
        }
        U.Lamp(t, new Vector3(0, 1.0f, 0), tint, 0.9f, 5f);
        return gv;
    }
}
