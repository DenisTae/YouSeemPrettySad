using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Imágenes de "recuerdo" saturadas que cubren la pantalla cuando Arivelle pierde una vida.
/// Dibujadas por código: degradados chillones, polaroids, corazones rotos, humo, pasillos…
/// </summary>
public static class YSPSMemories
{
    const int W = 480, H = 270;
    static readonly Texture2D[] cache = new Texture2D[9];
    public static readonly string[] Captions =
    {
        "otra vez el mismo recuerdo", "no me dejes sola con esto", "todavía duele como el primer día",
        "me acuerdo de todo", "fue ayer, o eso parece", "no quiero volver a sentirlo"
    };
    // Imágenes reales (Resources/Memories/mem_0..4: las de Pinterest que mandó la autora). Si faltan, se usan las dibujadas por código.
    static Texture2D[] real; static int realN = -1;
    static void LoadReal()
    {
        if (realN >= 0 && (realN == 0 || (real != null && real[0] != null))) return;
        var l = new List<Texture2D>(); for (int k = 0; k < 12; k++) { var t = Resources.Load<Texture2D>("Memories/mem_" + k); if (t == null) break; t.wrapMode = TextureWrapMode.Clamp; l.Add(t); }
        real = l.ToArray(); realN = real.Length;
    }
    public static int RealCount { get { LoadReal(); return realN; } }
    public static Texture2D Real(int i) { LoadReal(); return realN == 0 ? null : real[((i % realN) + realN) % realN]; }
    public static int Count { get { LoadReal(); return realN > 0 ? realN : cache.Length; } }
    /// <summary>Color del texto manuscrito sobre cada recuerdo (rojo sobre el póster azul y el espejo, tiza blanca en el negro).</summary>
    public static Color CaptionColor(int i)
    {
        if (RealCount > 0) { i = Mathf.Abs(i) % RealCount; return i == 4 ? Pal.H("#B3112B") : (i == 5 ? Pal.H("#4A2A2E") : Color.white); }
        i = Mathf.Abs(i) % cache.Length; return i == 6 || i == 7 ? Pal.H("#C4122F") : (i == 8 ? Pal.H("#F4F0E6") : Color.white); }
    public static void Reset() { for (int i = 0; i < cache.Length; i++) cache[i] = null; }

    public static Texture2D Get(int i)
    {
        if (RealCount > 0) return Real(i);
        i = Mathf.Abs(i) % cache.Length;
        if (cache[i] == null) cache[i] = Build(i);
        return cache[i];
    }

    static void Gradient(Tex t, Color top, Color bottom)
    {
        for (int y = 0; y < H; y++) t.Rect(0, y, W, y + 1, Color.Lerp(bottom, top, y / (float)H));
    }
    static void Frame(Tex t, Color c, float th)
    {
        t.Rect(0, 0, W, th, c); t.Rect(0, H - th, W, H, c); t.Rect(0, 0, th, H, c); t.Rect(W - th, 0, W, H, c);
    }
    static void Polaroid(Tex t, float cx, float cy, float w, float h, Color photo, Color paper)
    {
        t.Rect(cx - w / 2 + 6, cy - h / 2 - 6, cx + w / 2 + 6, cy + h / 2 - 6, Color.black, 0.3f);
        t.Rect(cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2, paper);
        t.Rect(cx - w / 2 + 10, cy - h / 2 + 34, cx + w / 2 - 10, cy + h / 2 - 10, photo);
    }
    static void Rhinestone(Tex t, float x, float y, float s)
    {
        t.Heart(x, y, s * 1.18f, Pal.H("#FFFFFF")); t.Heart(x, y, s, Pal.H("#FF8FBE")); t.Heart(x - s * 0.25f, y + s * 0.2f, s * 0.45f, Pal.H("#FFD2E6"));
    }
    static void Poly(Tex t, float th, Color c, params float[] xy) { for (int k = 0; k + 3 < xy.Length; k += 2) t.Line(xy[k], xy[k + 1], xy[k + 2], xy[k + 3], th, c); }
    static void Tape(Tex t, float cx, float cy, Color c) { t.Line(cx - 26, cy - 6, cx + 26, cy + 6, 14, c, 0.75f); }

    static Texture2D Build(int i)
    {
        var P = Pal.H("#FF2E93"); var V = Pal.H("#7A2CFF"); var Y = Pal.H("#FFE24A"); var C = Pal.H("#28E1FF"); var D = Pal.H("#2A0A3A"); var Wh = Pal.H("#FFF1F8");
        var t = new Tex(W, H, P);
        switch (i)
        {
            case 0: // corazón roto sobre rosa eléctrico
                Gradient(t, Pal.H("#FF5AB4"), Pal.H("#C2007A"));
                for (int k = 0; k < 60; k++) { var r = new System.Random(k * 13); t.Heart(r.Next(W), r.Next(H), 4 + r.Next(9), Color.Lerp(Wh, Y, (float)r.NextDouble())); }
                t.Heart(W * 0.5f, H * 0.45f, 62, Pal.H("#FF1472")); t.Heart(W * 0.5f, H * 0.45f, 46, Pal.H("#FF6FB5"));
                t.Line(W * 0.5f, H * 0.82f, W * 0.46f, H * 0.62f, 6, D); t.Line(W * 0.46f, H * 0.62f, W * 0.54f, H * 0.5f, 6, D); t.Line(W * 0.54f, H * 0.5f, W * 0.48f, H * 0.28f, 6, D);
                break;
            case 1: // polaroid: la habitación, silueta en la cama
                Gradient(t, V, Pal.H("#FF4FA3"));
                Polaroid(t, W * 0.5f, H * 0.5f, 250, 230, Pal.H("#FFB0D8"), Wh);
                t.Rect(W * 0.5f - 105, H * 0.5f - 30, W * 0.5f + 105, H * 0.5f - 6, Pal.H("#8A2BE2"));
                t.Ellipse(W * 0.5f - 20, H * 0.5f + 8, 22, 24, D); t.Ellipse(W * 0.5f + 28, H * 0.5f - 12, 52, 20, D);
                t.Ellipse(W * 0.5f + 80, H * 0.5f + 62, 22, 22, Y); // luna
                Tape(t, W * 0.5f, H * 0.5f + 112, Y); t.Heart(70, 200, 22, Y); t.Heart(410, 70, 18, Wh);
                break;
            case 2: // humo de cigarro sobre naranja ácido
                Gradient(t, Pal.H("#FF7A1A"), Pal.H("#E4005F"));
                for (int k = 0; k < 14; k++) { float x = 70 + k * 26 + Mathf.Sin(k * 1.7f) * 24; float y = 40 + k * 14; t.Ellipse(x, y, 60 + k * 3, 26 + k, Wh, 0.28f); }
                t.Rect(W * 0.18f, 30, W * 0.82f, 52, Wh); t.Rect(W * 0.18f, 30, W * 0.30f, 52, Pal.H("#FF9A3C")); t.Ellipse(W * 0.82f, 41, 9, 11, Pal.H("#FF3A1A"));
                t.Heart(W * 0.5f, H * 0.62f, 30, D);
                break;
            case 3: // pasillo de hospital en rojo y cian
                Gradient(t, Pal.H("#18003A"), Pal.H("#FF1F4B"));
                for (int k = 0; k < 9; k++) { float a = k / 8f; t.Line(W * 0.5f, H * 0.52f, a * W, 0, 4, C, 0.9f); t.Line(W * 0.5f, H * 0.52f, a * W, H, 4, Pal.H("#FF6AA0"), 0.9f); }
                t.Rect(W * 0.43f, H * 0.42f, W * 0.57f, H * 0.62f, Wh); t.Rect(W * 0.49f, H * 0.44f, W * 0.51f, H * 0.60f, Pal.H("#FF1F4B")); t.Rect(W * 0.45f, H * 0.5f, W * 0.55f, H * 0.54f, Pal.H("#FF1F4B"));
                break;
            case 4: // mariposa
                Gradient(t, Pal.H("#FFB6DA"), Pal.H("#9B3DFF"));
                t.Ellipse(W * 0.38f, H * 0.62f, 96, 78, Pal.H("#FF2E93")); t.Ellipse(W * 0.62f, H * 0.62f, 96, 78, Pal.H("#FF2E93"));
                t.Ellipse(W * 0.4f, H * 0.28f, 70, 52, Y); t.Ellipse(W * 0.6f, H * 0.28f, 70, 52, Y);
                t.Ellipse(W * 0.36f, H * 0.64f, 38, 34, Wh, 0.6f); t.Ellipse(W * 0.64f, H * 0.64f, 38, 34, Wh, 0.6f);
                t.Rect(W * 0.5f - 6, H * 0.12f, W * 0.5f + 6, H * 0.84f, D);
                break;
            case 5: // mensaje de teléfono sin respuesta
                Gradient(t, Pal.H("#2B0E5A"), Pal.H("#FF2E93"));
                t.Rect(W * 0.28f, 20, W * 0.72f, H - 20, D); t.Rect(W * 0.30f, 34, W * 0.70f, H - 34, Pal.H("#5B2BD9"));
                t.Rect(W * 0.33f, H * 0.62f, W * 0.66f, H * 0.72f, Wh); t.Rect(W * 0.34f, H * 0.45f, W * 0.55f, H * 0.55f, Pal.H("#FF8FC6")); t.Rect(W * 0.33f, H * 0.28f, W * 0.62f, H * 0.38f, Wh);
                t.Ellipse(W * 0.66f, H * 0.2f, 9, 9, Pal.H("#FF2E93")); t.Heart(W * 0.12f, H * 0.7f, 26, Y); t.Heart(W * 0.86f, H * 0.3f, 20, C);
                break;
            case 6: // radiografía: costillas blancas, corazón rojo y venas sobre azul pervinca
                Gradient(t, Pal.H("#6C8BD6"), Pal.H("#4F6DBD"));
                for (int k = 0; k < 14; k++) { t.Rect(W * 0.5f - 10, 10 + k * 18, W * 0.5f + 10, 10 + k * 18 + 14, Wh); t.Rect(W * 0.5f - 10, 10 + k * 18, W * 0.5f - 6, 10 + k * 18 + 14, Pal.H("#C9D4F2")); }
                for (int r = 0; r < 7; r++)
                {
                    float y0 = H * 0.86f - r * 26;
                    Poly(t, 8, Wh, W * 0.5f - 10, y0, W * 0.5f - 62, y0 + 12, W * 0.5f - 118, y0 - 6, W * 0.5f - 148, y0 - 34);
                    Poly(t, 8, Wh, W * 0.5f + 10, y0, W * 0.5f + 62, y0 + 12, W * 0.5f + 118, y0 - 6, W * 0.5f + 148, y0 - 34);
                    Poly(t, 2, Pal.H("#9DB1E8"), W * 0.5f - 12, y0 - 3, W * 0.5f - 62, y0 + 8, W * 0.5f - 118, y0 - 10);
                }
                t.Heart(W * 0.5f + 60, H * 0.52f, 44, Pal.H("#E01826"));
                for (int r = 0; r < 4; r++) t.Line(W * 0.5f + 20, H * 0.34f + r * 26, W * 0.5f + 104, H * 0.4f + r * 26, 7, Wh);
                Poly(t, 5, Pal.H("#E01826"), W * 0.5f + 50, H * 0.74f, W * 0.5f + 34, H * 0.9f, W * 0.5f + 60, H); Poly(t, 5, Pal.H("#E01826"), W * 0.5f + 90, H * 0.7f, W * 0.5f + 130, H * 0.86f, W * 0.5f + 160, H * 0.72f, W * 0.5f + 200, H * 0.9f);
                Poly(t, 4, Pal.H("#E01826"), W * 0.5f + 70, H * 0.34f, W * 0.5f + 96, H * 0.14f, W * 0.5f + 150, H * 0.06f, W * 0.5f + 190, H * 0.22f); Poly(t, 4, Pal.H("#E01826"), W * 0.5f + 20, H * 0.46f, W * 0.5f - 10, H * 0.3f, W * 0.5f - 70, H * 0.22f);
                t.Rect(W * 0.1f, 14, W * 0.9f, 66, Pal.H("#FFB4D8")); t.Rect(W * 0.1f, 14, W * 0.9f, 18, Pal.H("#FF8FBE"));
                Rhinestone(t, 30, 236, 11); Rhinestone(t, W * 0.5f - 90, H * 0.62f, 9); Rhinestone(t, W - 30, H * 0.35f, 10); Rhinestone(t, W * 0.5f + 20, H * 0.9f, 8); Rhinestone(t, 36, 100, 9);
                break;
            case 7: // retrato en el espejo ovalado, violeta y lágrimas
                Gradient(t, Pal.H("#2A1560"), Pal.H("#4A2A9A"));
                t.Ellipse(W * 0.5f, H * 0.5f, 122, 134, Pal.H("#8F85C8")); t.Ellipse(W * 0.5f, H * 0.5f, 108, 120, Pal.H("#B8A8F0"));
                t.Ellipse(W * 0.5f, H * 0.46f, 78, 104, Pal.H("#2B1B25")); t.Ellipse(W * 0.5f, H * 0.5f, 54, 74, Pal.H("#E6B9A0"));
                t.Ellipse(W * 0.5f - 18, H * 0.57f, 11, 6, Wh); t.Ellipse(W * 0.5f + 18, H * 0.57f, 11, 6, Wh); t.Ellipse(W * 0.5f - 18, H * 0.57f, 5, 5, D); t.Ellipse(W * 0.5f + 18, H * 0.57f, 5, 5, D);
                t.Line(W * 0.5f - 32, H * 0.64f, W * 0.5f - 8, H * 0.62f, 3, D); t.Line(W * 0.5f + 8, H * 0.62f, W * 0.5f + 32, H * 0.64f, 3, D);
                t.Ellipse(W * 0.5f, H * 0.33f, 13, 5, Pal.H("#A24A55")); t.Line(W * 0.5f, H * 0.46f, W * 0.5f + 4, H * 0.5f, 2, Pal.H("#C58F7C"));
                t.Line(W * 0.5f - 20, H * 0.54f, W * 0.5f - 24, H * 0.36f, 2, Pal.H("#FF8FBE"), 0.8f); t.Line(W * 0.5f + 20, H * 0.54f, W * 0.5f + 26, H * 0.38f, 2, Pal.H("#FF8FBE"), 0.8f);
                t.Ellipse(W * 0.5f - 62, H * 0.34f, 22, 36, Pal.H("#E6B9A0")); for (int f = 0; f < 4; f++) t.Ellipse(W * 0.5f - 76 + f * 9, H * 0.5f, 4, 11, Pal.H("#E6B9A0"));
                t.Ellipse(W * 0.5f - 54, H * 0.5f, 3, 4, D);
                for (int k = 0; k < 8; k++) { double a = k * 0.785; t.Ellipse(W * 0.5f + (float)System.Math.Cos(a) * 132, H * 0.5f + (float)System.Math.Sin(a) * 140, 11, 11, Pal.H("#9B91D6")); }
                Rhinestone(t, 38, 40, 10); Rhinestone(t, W - 40, H - 40, 10);
                t.Rect(W * 0.2f, 14, W * 0.8f, 56, Pal.H("#FFB4D8"), 0.9f);
                break;
            default: // tiza negra: el árbol partido en dos
                t = new Tex(W, H, Pal.H("#07060A"));
                t.Ellipse(W * 0.72f, 54, 120, 12, Pal.H("#56601F"), 0.55f); t.Ellipse(W * 0.28f, 50, 100, 10, Pal.H("#2A2A33"), 0.7f);
                t.Line(W * 0.66f, 56, W * 0.65f, 150, 10, Pal.H("#4A3F30")); t.Line(W * 0.65f, 120, W * 0.74f, 150, 5, Pal.H("#4A3F30"));
                foreach (var c in new[] { new Vector3(0.68f, 190, 56), new Vector3(0.78f, 176, 44), new Vector3(0.6f, 172, 42), new Vector3(0.7f, 150, 40) }) t.Ellipse(W * c.x, c.y, c.z, c.z * 0.82f, Color.Lerp(Pal.H("#6E7F2A"), Pal.H("#B7BE48"), c.x));
                t.Line(10, 62, W * 0.46f, 92, 16, Pal.H("#3B3B42")); t.Line(10, 62, 3, 100, 5, Pal.H("#3B3B42")); t.Line(40, 74, 6, 120, 4, Pal.H("#3B3B42"));
                t.Ellipse(W * 0.33f, 120, 6, 7, Pal.H("#DCD3D3")); t.Rect(W * 0.33f - 5, 82, W * 0.33f + 5, 114, Pal.H("#E7C8C0")); t.Rect(W * 0.33f - 5, 60, W * 0.33f - 1, 82, Pal.H("#D9D0D0")); t.Rect(W * 0.33f + 1, 60, W * 0.33f + 5, 82, Pal.H("#D9D0D0"));
                t.Ellipse(W * 0.6f, 100, 6, 7, Pal.H("#E9B7A6")); t.Rect(W * 0.6f - 7, 70, W * 0.6f + 7, 94, Pal.H("#F58AA0")); t.Rect(W * 0.6f - 4, 52, W * 0.6f - 1, 70, Pal.H("#E9B7A6")); t.Rect(W * 0.6f + 1, 52, W * 0.6f + 4, 70, Pal.H("#E9B7A6"));
                Poly(t, 3, Pal.H("#C9CFD6"), W * 0.52f, 4, W * 0.5f, 40, W * 0.53f, 80, W * 0.49f, 120, W * 0.52f, 170, W * 0.5f, 210, W * 0.53f, 266);
                t.Ring(60, 222, 16, 3, Pal.H("#DDE3EA")); t.Ring(60, 222, 8, 3, Pal.H("#DDE3EA"));
                for (int k = 0; k < 40; k++) { var r2 = new System.Random(k * 7); t.Disc(r2.Next(W), r2.Next(H), 1.2f, Pal.H("#BFC6CC"), 1f, 0.4f); }
                break;
        }
        // grano, viñeta y marco tipo película gastada
        t.Noise(0.12f, 7 + i); t.Vignette(1.1f); Frame(t, Wh, 8);
        var tex = t.Make(); tex.wrapMode = TextureWrapMode.Clamp; return tex;
    }
}
