using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Fotos "de recuerdo" para las paredes del cuarto: escenas de concierto, vinilos, guitarras, mariposas, ciudad de noche…
/// Son imágenes con aspecto de fotografía instantánea (borde polaroid, grano y viñeta), no figuras sueltas.
/// </summary>
public static class YSPSPhotos
{
    const int PW = 96, PH = 120, Count = 12;
    static readonly Texture2D[] cache = new Texture2D[Count];
    public static void Reset() { for (int i = 0; i < cache.Length; i++) cache[i] = null; }
    public static Texture2D Get(int i) { i = ((i % Count) + Count) % Count; if (cache[i] == null) cache[i] = Build(i); return cache[i]; }

    static void Grad(Tex t, Color top, Color bottom, int y0 = 0, int y1 = PH) { for (int y = y0; y < y1; y++) t.Rect(0, y, PW, y + 1, Color.Lerp(bottom, top, (y - y0) / (float)(y1 - y0))); }

    static Texture2D Build(int i)
    {
        var rnd = new System.Random(100 + i); var t = new Tex(PW, PH, Pal.H("#F4ECE4"));
        const int x0 = 6, y0 = 20, x1 = PW - 6, y1 = PH - 6;   // zona de la foto dentro del marco polaroid
        var P = Pal.H("#FF5FB8"); var V = Pal.H("#6B3FA0"); var D = Pal.H("#150A24"); var W = Pal.H("#FFF1F8"); var Y = Pal.H("#FFD98A");
        // fondo de la foto
        switch (i)
        {
            case 0: // concierto: haces de luz sobre el escenario, silueta con micrófono
                Grad(t, Pal.H("#2B0F5A"), Pal.H("#120628"), y0, y1);
                for (int k = 0; k < 4; k++) { float bx = 20 + k * 20; t.Tri(bx, y1, bx - 14, y0, bx + 14, y0, Pal.H("#6A2E92")); }
                for (int y = y0; y < y1; y++) t.Rect(x0, y, x1, y + 1, Color.Lerp(Pal.H("#120628"), Pal.H("#5A1F8A"), 0.35f), 0.62f);
                t.Rect(x0, y0, x1, y0 + 18, Pal.H("#1B0A30")); t.Line(48, y0 + 18, 48, y0 + 62, 2, Pal.H("#C9B8E6")); t.Disc(48, y0 + 64, 3, Pal.H("#C9B8E6"));
                t.Ellipse(58, y0 + 48, 6, 7, D); t.Rect(53, y0 + 18, 64, y0 + 42, D); t.Line(55, y0 + 40, 49, y0 + 58, 3, D);
                for (int k = 0; k < 14; k++) t.Disc(x0 + rnd.Next(x1 - x0), y0 + 20 + rnd.Next(y1 - y0 - 20), 2 + rnd.Next(4), Color.Lerp(P, Y, (float)rnd.NextDouble()), 2f, 0.55f);
                break;
            case 1: // guitarra acústica rosa
                Grad(t, Pal.H("#F7C7DD"), Pal.H("#C98AB2"), y0, y1);
                t.Line(62, y0 + 28, 82, y1 - 6, 7, Pal.H("#5A3A28")); t.Ellipse(44, y0 + 30, 24, 28, Pal.H("#E9A0C4")); t.Ellipse(50, y0 + 58, 17, 19, Pal.H("#E9A0C4")); t.Ellipse(44, y0 + 38, 9, 9, D);
                for (int k = 0; k < 3; k++) t.Line(30 + k * 2, y0 + 8, 80 + k, y1 - 8, 1, Pal.H("#FFF1F8"), 0.7f);
                break;
            case 2: // mariposa sobre lavanda
                Grad(t, Pal.H("#D8C8F5"), Pal.H("#9B7BD0"), y0, y1);
                t.Ellipse(36, 78, 18, 22, Pal.H("#C2306E")); t.Ellipse(60, 78, 18, 22, Pal.H("#C2306E")); t.Ellipse(40, 54, 13, 16, Pal.H("#8E4FD6")); t.Ellipse(56, 54, 13, 16, Pal.H("#8E4FD6"));
                t.Ellipse(36, 82, 7, 8, W, 0.5f); t.Ellipse(60, 82, 7, 8, W, 0.5f); t.Rect(46, 46, 50, 92, D);
                break;
            case 3: // ciudad de noche con luna
                Grad(t, Pal.H("#241148"), Pal.H("#7A3F9A"), y0, y1);
                t.Disc(70, y1 - 22, 11, Pal.H("#FFF4E0"), 2f);
                for (int b = 0; b < 8; b++) { int bx = x0 + b * 10, bh = 18 + rnd.Next(38); t.Rect(bx, y0, bx + 9, y0 + bh, D); for (int w = 0; w < 5; w++) if (rnd.Next(2) == 0) t.Rect(bx + 2 + (w % 2) * 4, y0 + 4 + (w / 2) * 9, bx + 4 + (w % 2) * 4, y0 + 7 + (w / 2) * 9, Y); }
                break;
            case 4: // atardecer con nubes
                Grad(t, Pal.H("#FF8FB4"), Pal.H("#FFD08A"), y0, y1);
                for (int k = 0; k < 6; k++) t.Ellipse(x0 + rnd.Next(x1 - x0), y0 + 18 + rnd.Next(y1 - y0 - 30), 18 + rnd.Next(10), 5 + rnd.Next(4), W, 0.55f);
                t.Disc(48, y0 + 14, 14, Pal.H("#FFF0B8"), 3f); t.Rect(x0, y0, x1, y0 + 9, Pal.H("#3A2A55"));
                break;
            case 5: // ramo de rosas
                Grad(t, Pal.H("#F0DDE8"), Pal.H("#C9A8BE"), y0, y1);
                for (int k = 0; k < 5; k++) t.Line(48, y0 + 4, 30 + k * 9, y0 + 44, 2, Pal.H("#3F8A62"));
                for (int k = 0; k < 5; k++) { float rx = 30 + k * 9, ry = y0 + 46 + (k % 2) * 8; t.Disc(rx, ry, 8, k % 2 == 0 ? Pal.H("#D8365E") : Pal.H("#F28DB4"), 1.5f); t.Disc(rx, ry, 4, Pal.H("#A81C48"), 1.5f, 0.7f); }
                break;
            case 6: // vinilo sobre fondo morado
                Grad(t, Pal.H("#5B2B96"), Pal.H("#2A1250"), y0, y1);
                t.Disc(48, 70, 36, Pal.H("#0C0812"), 1.2f); for (int r = 12; r < 36; r += 5) t.Ring(48, 70, r, 1, Pal.H("#2B2040")); t.Disc(48, 70, 11, P, 1.2f); t.Disc(48, 70, 2, W, 1f);
                break;
            case 7: // público con luces
                Grad(t, Pal.H("#3A1670"), Pal.H("#0E0618"), y0, y1);
                for (int k = 0; k < 16; k++) t.Disc(x0 + rnd.Next(x1 - x0), y0 + 25 + rnd.Next(y1 - y0 - 25), 3 + rnd.Next(7), Color.Lerp(P, Pal.H("#9DE3FF"), (float)rnd.NextDouble()), 2.4f, 0.6f);
                for (int k = 0; k < 7; k++) { float ax = x0 + 6 + k * 12; t.Line(ax, y0, ax + (k % 3 - 1) * 4, y0 + 38 + rnd.Next(10), 4, D); t.Disc(ax + (k % 3 - 1) * 4, y0 + 42 + rnd.Next(10), 4, D); }
                break;
            case 8: // habitación con luces de hadas
                Grad(t, Pal.H("#4B2F7A"), Pal.H("#2A1848"), y0, y1);
                t.Rect(14, y0 + 6, 82, y0 + 26, Pal.H("#8E6BC0")); t.Rect(14, y0 + 26, 40, y0 + 34, Pal.H("#C9B3F0")); t.Rect(8, y0, 90, y0 + 6, Pal.H("#1B0F30"));
                for (int k = 0; k < 18; k++) t.Disc(x0 + 2 + k * 5, y1 - 14 - (int)(Mathf.Sin(k * 0.8f) * 5), 2, Y, 2f);
                break;
            case 9: // cielo con estrellas y luna creciente
                Grad(t, Pal.H("#0E1240"), Pal.H("#3B1F70"), y0, y1);
                for (int k = 0; k < 40; k++) t.Disc(x0 + rnd.Next(x1 - x0), y0 + rnd.Next(y1 - y0), 0.8f, W, 1f, 0.9f);
                t.Disc(62, 80, 15, Pal.H("#FFF1D0"), 1.5f); t.Disc(68, 84, 13, Pal.H("#241260"), 1.2f);
                break;
            case 10: // rama de cerezo
                Grad(t, Pal.H("#CFE3FF"), Pal.H("#F0DDF5"), y0, y1);
                t.Line(x0, y0 + 20, x1, y0 + 62, 4, Pal.H("#4A3040")); t.Line(40, y0 + 34, 56, y1 - 10, 2, Pal.H("#4A3040"));
                for (int k = 0; k < 30; k++) { float fx = x0 + 6 + rnd.Next(x1 - x0 - 12); float fy = y0 + 20 + (fx - x0) * 0.47f + rnd.Next(-10, 16); t.Disc(fx, fy, 3 + rnd.Next(3), rnd.Next(2) == 0 ? Pal.H("#FFB4D0") : Pal.H("#F58CB8"), 1.6f); }
                break;
            default: // corazones y globos
                Grad(t, Pal.H("#E6D8F8"), Pal.H("#B49BE0"), y0, y1);
                for (int k = 0; k < 6; k++) { float hx = x0 + 12 + rnd.Next(x1 - x0 - 24), hy = y0 + 18 + rnd.Next(y1 - y0 - 40); t.Line(hx, hy, 48, y0, 1, W, 0.8f); t.Heart(hx, hy, 6 + rnd.Next(5), k % 2 == 0 ? P : Pal.H("#FF9BD2")); }
                break;
        }
        t.Noise(0.05f, 31 + i); t.Vignette(0.7f);
        // marco polaroid
        t.Rect(0, 0, PW, y0, Pal.H("#F4ECE4")); t.Rect(0, 0, x0, PH, Pal.H("#F4ECE4")); t.Rect(x1, 0, PW, PH, Pal.H("#F4ECE4")); t.Rect(0, y1, PW, PH, Pal.H("#F4ECE4"));
        var tx = t.Make(); tx.wrapMode = TextureWrapMode.Clamp; return tx;
    }
}

/// <summary>Acabados extra de la habitación: ventana con moldura y riel, puerta, tocador con taburete, guitarra, cabecera capitoné, pósters y mariposas.</summary>
public static class YSPSRoom
{
    static GameObject B(Transform p, Vector3 pos, Vector3 size, Material m) => U.Box(p, pos, size, m, false);

    static Texture2D ButterflyDecal(Color a, Color b)
    {
        var t = new Tex(96, 72, new Color(0, 0, 0, 0));
        t.Ellipse(32, 44, 26, 22, a); t.Ellipse(64, 44, 26, 22, a); t.Ellipse(34, 20, 18, 15, b); t.Ellipse(62, 20, 18, 15, b);
        t.Ellipse(32, 46, 9, 8, new Color(1, 1, 1, 1), 0.5f); t.Ellipse(64, 46, 9, 8, new Color(1, 1, 1, 1), 0.5f); t.Rect(46, 10, 50, 56, new Color(0.1f, 0.05f, 0.15f, 1)); t.Line(48, 56, 40, 68, 1.5f, new Color(0.1f, 0.05f, 0.15f, 1)); t.Line(48, 56, 56, 68, 1.5f, new Color(0.1f, 0.05f, 0.15f, 1));
        return t.Make();
    }

    public static void Dress(Transform T)
    {
        var cream = Pal.Lit(Pal.H("#E9D8E6"), 0.4f); var gold = Pal.Lit(Pal.Gold, 0.8f); var wood = Pal.Lit(Pal.H("#E6D5E4"), 0.45f); var dark = Pal.Lit(Pal.H("#2A1B22"), 0.4f);
        var pink = Pal.Lit(Pal.H("#E8A3C4"), 0.25f); var pinkDeep = Pal.Lit(Pal.H("#C2689A"), 0.25f); var glass = Pal.Glass(new Color(0.85f, 0.8f, 1f, 0.35f)); var sheer = Pal.Glass(new Color(1f, 0.92f, 1f, 0.10f));
        var root = U.Empty(T, "acabados", Vector3.zero).transform;

        // ── ventana: moldura, alféizar, riel con remates y visillo ──
        B(root, new Vector3(-0.86f, 1.72f, 3.0f), new Vector3(0.1f, 1.85f, 0.14f), cream); B(root, new Vector3(0.86f, 1.72f, 3.0f), new Vector3(0.1f, 1.85f, 0.14f), cream);
        B(root, new Vector3(0, 2.62f, 3.0f), new Vector3(1.9f, 0.12f, 0.14f), cream); B(root, new Vector3(0, 2.72f, 3.0f), new Vector3(2.0f, 0.05f, 0.18f), cream);
        B(root, new Vector3(0, 0.86f, 2.92f), new Vector3(1.95f, 0.06f, 0.3f), cream);
        U.Cyl(root, new Vector3(0, 2.9f, 2.9f), 0.018f, 3.0f, gold).transform.localRotation = Quaternion.Euler(0, 0, 90);
        foreach (int s in new[] { -1, 1 }) { U.Sph(root, new Vector3(s * 1.52f, 2.9f, 2.9f), 0.045f, gold); }
        B(root, new Vector3(0, 1.7f, 2.985f), new Vector3(1.6f, 1.62f, 0.01f), sheer);
        // alféizar con macetita
        var pot = U.Cyl(root, new Vector3(-0.55f, 0.97f, 2.84f), 0.07f, 0.16f, pinkDeep); for (int k = 0; k < 5; k++) U.Sph(root, new Vector3(-0.55f + (k - 2) * 0.03f, 1.1f + (k % 2) * 0.05f, 2.84f), 0.045f, Pal.Lit(Pal.H("#3F8A62"), 0.3f));

        // ── puerta en la pared derecha ──
        var door = U.Empty(root, "puerta", new Vector3(3.53f, 0, -2.6f)).transform;
        B(door, new Vector3(0.0f, 1.12f, 0), new Vector3(0.07f, 2.26f, 1.12f), dark);                           // marco
        B(door, new Vector3(-0.03f, 1.05f, 0), new Vector3(0.05f, 2.1f, 0.94f), Pal.Lit(Pal.H("#EBDDF0"), 0.5f)); // hoja
        foreach (float py in new[] { 0.55f, 1.62f }) B(door, new Vector3(-0.065f, py, 0), new Vector3(0.02f, 0.82f, 0.62f), Pal.Lit(Pal.H("#DCCAE6"), 0.4f));
        B(door, new Vector3(-0.065f, 1.1f, 0), new Vector3(0.02f, 0.04f, 0.7f), cream);
        U.Sph(door, new Vector3(-0.09f, 1.0f, 0.34f), 0.035f, gold); B(door, new Vector3(-0.07f, 1.0f, 0.34f), new Vector3(0.02f, 0.14f, 0.06f), gold);
        B(door, new Vector3(-0.045f, 0.01f, 0), new Vector3(0.04f, 0.02f, 0.94f), Pal.Glow(Pal.H("#FFC9A0"), 1.2f));    // luz bajo la puerta

        // ── tocador con taburete (bajo el espejo) ──
        var vt = U.Empty(root, "tocador", new Vector3(1.6f, 0, -2.78f)).transform;
        B(vt, new Vector3(0, 0.76f, 0), new Vector3(1.4f, 0.05f, 0.5f), wood);
        B(vt, new Vector3(0, 0.66f, 0), new Vector3(1.3f, 0.12f, 0.44f), cream);
        foreach (int sx in new[] { -1, 1 }) { B(vt, new Vector3(sx * 0.62f, 0.36f, 0.0f), new Vector3(0.05f, 0.7f, 0.4f), wood); for (int d = 0; d < 2; d++) { B(vt, new Vector3(sx * 0.4f, 0.5f - d * 0.2f, 0.215f), new Vector3(0.36f, 0.16f, 0.02f), Pal.Lit(Pal.H("#F0E2EE"), 0.4f)); U.Sph(vt, new Vector3(sx * 0.4f, 0.5f - d * 0.2f, 0.235f), 0.02f, gold); } }
        B(vt, new Vector3(0, 0.36f, -0.18f), new Vector3(1.2f, 0.7f, 0.04f), cream);
        var perf = Pal.Glass(new Color(1f, 0.7f, 0.85f, 0.7f));
        for (int k = 0; k < 3; k++) { U.Cyl(vt, new Vector3(-0.5f + k * 0.13f, 0.84f, 0.05f), 0.04f, 0.1f + k * 0.03f, perf); U.Sph(vt, new Vector3(-0.5f + k * 0.13f, 0.91f + k * 0.015f, 0.05f), 0.025f, gold); }
        U.Cyl(vt, new Vector3(0.25f, 0.83f, 0.1f), 0.012f, 0.08f, Pal.Lit(Pal.Red, 0.5f)); U.Cyl(vt, new Vector3(0.28f, 0.83f, 0.1f), 0.012f, 0.08f, Pal.Lit(Pal.PinkHot, 0.5f));
        B(vt, new Vector3(0.5f, 0.82f, 0.02f), new Vector3(0.2f, 0.07f, 0.14f), Pal.Lit(Pal.H("#8E4F7A"), 0.5f));
        var stool = U.Empty(root, "taburete", new Vector3(1.6f, 0, -2.18f)).transform;
        U.Cyl(stool, new Vector3(0, 0.44f, 0), 0.22f, 0.09f, pink); U.Cyl(stool, new Vector3(0, 0.49f, 0), 0.2f, 0.04f, Pal.Lit(Pal.H("#F5C6DC"), 0.2f));
        for (int k = 0; k < 4; k++) { float a = k * 1.5708f + 0.78f; U.Cyl(stool, new Vector3(Mathf.Cos(a) * 0.14f, 0.2f, Mathf.Sin(a) * 0.14f), 0.018f, 0.4f, gold); }

        // ── guitarra acústica apoyada en la pared ──
        var gt = U.Empty(root, "guitarra", new Vector3(-3.45f, 0, 2.8f)).transform; gt.localRotation = Quaternion.Euler(0, 90, 0) * Quaternion.Euler(-6, 0, 0);
        var gb = Pal.Lit(Pal.H("#E9A0C4"), 0.7f); var gd = Pal.Lit(Pal.H("#5A3A28"), 0.5f);
        U.Sph(gt, new Vector3(0, 0.3f, 0), 0.5f, gb).transform.localScale = new Vector3(0.40f, 0.44f, 0.12f);
        U.Sph(gt, new Vector3(0, 0.62f, 0), 0.5f, gb).transform.localScale = new Vector3(0.30f, 0.34f, 0.115f);
        U.Cyl(gt, new Vector3(0, 0.42f, 0.062f), 0.06f, 0.01f, Pal.Lit(Color.black, 0.2f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        B(gt, new Vector3(0, 0.98f, 0.01f), new Vector3(0.065f, 0.62f, 0.035f), gd); B(gt, new Vector3(0, 1.36f, 0.01f), new Vector3(0.09f, 0.16f, 0.03f), gd);
        B(gt, new Vector3(0, 0.2f, 0.07f), new Vector3(0.14f, 0.025f, 0.02f), gd);
        for (int k = 0; k < 3; k++) B(gt, new Vector3(-0.012f + k * 0.012f, 0.8f, 0.035f), new Vector3(0.003f, 1.1f, 0.003f), Pal.Lit(Pal.H("#F4ECE4"), 0.8f));

        // ── cabecera capitoné con botones ──
        B(root, new Vector3(-3.41f, 1.05f, 0.9f), new Vector3(0.07f, 1.05f, 2.05f), Pal.Lit(Pal.H("#F4BBD0"), 0.15f));
        for (int r = 0; r < 3; r++) for (int c = 0; c < 5; c++) U.Sph(root, new Vector3(-3.365f, 0.75f + r * 0.28f, 0.1f + c * 0.4f), 0.022f, Pal.Lit(Pal.H("#F5D4E6"), 0.6f));
        B(root, new Vector3(-3.4f, 1.58f, 0.9f), new Vector3(0.08f, 0.05f, 2.1f), gold);
        // cojines decorativos (mallas blandas) apoyados contra las almohadas
        var cA = YSPSSoft.Make(root, new Vector3(-2.86f, 0.98f, 0.92f), new Vector3(0.42f, 0.15f, 0.42f), pink, 0.55f, 0.5f, 0.35f); cA.transform.localRotation = Quaternion.Euler(0, 12, 62);
        var cB = YSPSSoft.Make(root, new Vector3(-2.7f, 0.82f, 1.62f), new Vector3(0.36f, 0.13f, 0.36f), Pal.Lit(Pal.H("#FFF2F6"), 0.2f), 0.55f, 0.5f, 0.35f); cB.transform.localRotation = Quaternion.Euler(0, -25, 28);
        var cC = YSPSSoft.Make(root, new Vector3(-2.7f, 0.82f, 0.25f), new Vector3(0.34f, 0.13f, 0.34f), Pal.Lit(Pal.H("#F7E3EE"), 0.2f), 0.55f, 0.5f, 0.35f); cC.transform.localRotation = Quaternion.Euler(0, 35, -24);
        // pie de cama, laterales y patas
        B(root, new Vector3(-1.33f, 0.5f, 0.9f), new Vector3(0.08f, 0.55f, 2.5f), Pal.Lit(Pal.H("#F6E4EA"), 0.4f)); B(root, new Vector3(-1.33f, 0.8f, 0.9f), new Vector3(0.1f, 0.06f, 2.56f), gold);
        foreach (int sz in new[] { -1, 1 }) B(root, new Vector3(-2.35f, 0.3f, 0.9f + sz * 1.27f), new Vector3(2.04f, 0.45f, 0.05f), Pal.Lit(Pal.H("#F8E8EE"), 0.4f));
        // escritorio: faldón, lámpara, laptop, portalápices, libros y cuadro
        var desk = U.Empty(root, "escritorio", Vector3.zero).transform;
        foreach (float ax in new[] { 2.68f, 3.42f }) B(desk, new Vector3(ax, 0.68f, 1.6f), new Vector3(0.03f, 0.12f, 1.72f), Pal.Lit(Pal.H("#E9D7BC"), 0.4f));
        B(desk, new Vector3(3.05f, 0.795f, 1.1f), new Vector3(0.62f, 0.008f, 0.9f), Pal.Lit(Pal.H("#E8B7D0"), 0.2f));   // tapete
        // silla: cojín del asiento y respaldo acolchado
        // ── mariposas decorativas en la pared ──
        // ── galería de fotos: las imágenes de Pinterest + cualquier foto que pongas en Assets/Resources/Fotos ──
        var frame = Pal.Lit(Pal.H("#2A1B22"), 0.5f); var wf = Pal.Lit(Pal.H("#F4ECE4"), 0.3f);
        System.Action<Texture2D, Vector3, float, int> hang = (hT, hP, hH, hSide) =>
        {
            float hW = hH * hT.width / (float)hT.height; var hG = U.Empty(root, "foto", hP).transform;
            // hSide: 0 = pared de la ventana (mira -z), 1 = derecha (mira -x), 2 = izquierda (mira +x), 3 = trasera (mira +z)
            hG.localRotation = hSide == 0 ? Quaternion.identity : (hSide == 1 ? Quaternion.Euler(0, 90, 0) : (hSide == 2 ? Quaternion.Euler(0, -90, 0) : Quaternion.Euler(0, 180, 0)));
            B(hG, new Vector3(0, 0, 0.012f), new Vector3(hW + 0.1f, hH + 0.1f, 0.02f), wf); B(hG, new Vector3(0, 0, 0.022f), new Vector3(hW + 0.03f, hH + 0.03f, 0.01f), frame);
            U.Quad(hG, Vector3.zero, new Vector2(hW, hH), Pal.Sprite(hT), Quaternion.identity);
            B(hG, new Vector3(0, hH / 2 + 0.07f, 0.012f), new Vector3(0.012f, 0.1f, 0.004f), gold);   // clavito / cinta
        };
        // en las paredes solo van fotos: las imágenes que traen letras de canciones escritas (mem_2..mem_5) no se cuelgan; en su lugar van fotos sin texto
        Texture2D R(int k) { if (k == 0 || k == 1 || k == 6) { var t = YSPSMemories.Real(k); if (t != null) return t; } return YSPSPhotos.Get(k); }
        // pared izquierda, sobre la cama (mira +x)
        hang(R(5), new Vector3(-3.5f, 2.05f, 0.1f), 0.62f, 2); hang(R(6), new Vector3(-3.5f, 2.05f, 1.0f), 0.5f, 2); hang(R(1), new Vector3(-3.5f, 2.05f, 1.88f), 0.5f, 2);
        // pared derecha, sobre el escritorio (mira -x)
        hang(R(0), new Vector3(3.5f, 1.75f, 0.88f), 0.62f, 1); hang(R(2), new Vector3(3.5f, 1.75f, 1.55f), 0.62f, 1); hang(R(3), new Vector3(3.5f, 1.75f, 2.22f), 0.62f, 1);
        // pared de la ventana
        hang(R(4), new Vector3(1.4f, 1.75f, 3.0f), 0.7f, 0);
        // fotos propias de la autora (Assets/Resources/Fotos): se cuelgan solas en la pared de la ventana (izquierda) y la pared trasera
        var own = Resources.LoadAll<Texture2D>("Fotos");
        for (int k = 0; k < own.Length && k < 10; k++)
        {
            if (k < 5) hang(own[k], new Vector3(-3.0f + k * 0.62f, 1.75f, 3.0f), 0.42f, 0);
            else hang(own[k], new Vector3(-1.3f + (k - 5) * 0.55f, 2.35f, -3.0f), 0.36f, 3);
        }
        // ── detalles pequeños: vasos, tazas, flores, velas, libros, reloj, pantuflas, portarretratos ──
        var ns = U.Empty(root, "detalles", Vector3.zero).transform;
                YSPSProps.FramedPhoto(ns, new Vector3(3.45f, 0.795f, 1.2f), YSPSMemories.Real(6), 90f, 0.2f);
        YSPSProps.CandleJar(ns, new Vector3(0.55f, 0.89f, 2.84f)); YSPSProps.FlowerVase(ns, new Vector3(0.18f, 0.89f, 2.84f), 6, 0.2f, 5);
        YSPSProps.Books(ns, new Vector3(3.25f, 0.465f, -0.62f), 2, 90f); YSPSProps.FramedPhoto(ns, new Vector3(3.26f, 0.965f, -0.8f), YSPSMemories.Real(0), 90f, 0.2f); YSPSProps.CandleJar(ns, new Vector3(3.25f, 1.465f, -1.5f)); YSPSProps.Books(ns, new Vector3(3.25f, 1.465f, -0.7f), 3, 95f); YSPSProps.FlowerVase(ns, new Vector3(3.25f, 1.965f, -1.0f), 5, 0.14f, 21).localScale = Vector3.one * 0.7f;
        YSPSProps.Brush(ns, new Vector3(1.62f, 0.79f, -2.66f), 20f); YSPSProps.JewelBox(ns, new Vector3(2.15f, 0.79f, -2.72f), 10f); YSPSProps.Tissues(ns, new Vector3(1.0f, 0.79f, -2.7f), 8f); YSPSProps.FlowerVase(ns, new Vector3(1.85f, 0.79f, -2.8f), 4, 0.12f, 31).localScale = Vector3.one * 0.6f;
        YSPSProps.Slippers(ns, new Vector3(-0.55f, 0.0f, 0.45f), 25f); YSPSProps.LeanPhotos(ns, new Vector3(0.9f, 0.014f, -0.4f), 30f, 5, 3);
        NoColliders(root.gameObject);
    }
    static void NoColliders(GameObject g) { foreach (var c in g.GetComponentsInChildren<Collider>()) Object.Destroy(c); }
}
