using UnityEngine;

/// <summary>Texturas dibujadas por código para la habitación: estrellas, ojos, vinilos, pantalla del monitor, calendario, portada del diario, cuadros…</summary>
public static partial class YSPSRoomPlus
{
    static readonly Color Clear = new Color(0, 0, 0, 0);
    static Color C(string h) => Pal.H(h);

    // ─────────── pegatinas y decoraciones ───────────
    public static Texture2D StarTex(Color a, Color edge)
    {
        var t = new Tex(96, 96, Clear); float cx = 48, cy = 50;
        for (int k = 0; k < 5; k++)
        {
            float a0 = Mathf.PI / 2 + k * Mathf.PI * 2 / 5, a1 = a0 + Mathf.PI / 5, a2 = a0 - Mathf.PI / 5;
            float ox = cx + Mathf.Cos(a0) * 44, oy = cy + Mathf.Sin(a0) * 44, ix1 = cx + Mathf.Cos(a1) * 19, iy1 = cy + Mathf.Sin(a1) * 19, ix2 = cx + Mathf.Cos(a2) * 19, iy2 = cy + Mathf.Sin(a2) * 19;
            t.Tri(cx, cy, ox, oy, ix1, iy1, a); t.Tri(cx, cy, ox, oy, ix2, iy2, a);
        }
        t.Disc(cx, cy, 9, edge, 1.5f, 0.35f);
        return t.Make();
    }
    public static Texture2D EyeTex(Color iris)
    {
        var t = new Tex(128, 72, Clear); var dk = C("#1B0E2A");
        t.Ellipse(64, 36, 58, 26, dk); t.Ellipse(64, 36, 52, 21, Color.white); t.Disc(64, 36, 19, iris, 1.5f); t.Disc(64, 36, 9, dk, 1.2f); t.Disc(57, 43, 4, Color.white, 1f);
        for (int k = 0; k < 9; k++) { float x = 18 + k * 11; float yy = 36 + 22 * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow((x - 64) / 58f, 2))); t.Line(x, yy, x + (x - 64) * 0.12f, yy + 11, 2, dk); }
        return t.Make();
    }
    public static Texture2D HeartTex(Color a)
    {
        var t = new Tex(64, 64, Clear); t.Heart(32, 30, 18, a); t.Disc(24, 40, 4, Color.white, 1.4f, 0.4f); return t.Make();
    }
    public static Texture2D SmileyTex()
    {
        var t = new Tex(64, 64, Clear); var dk = C("#2A1B22"); t.Disc(32, 32, 28, dk, 1.2f); t.Disc(32, 32, 25, C("#FFD76A"), 1.2f); t.Disc(23, 38, 3.5f, dk, 1f); t.Disc(41, 38, 3.5f, dk, 1f);
        for (int k = 0; k < 12; k++) { float a0 = Mathf.Lerp(3.5f, 5.9f, k / 12f), a1 = Mathf.Lerp(3.5f, 5.9f, (k + 1) / 12f); t.Line(32 + Mathf.Cos(a0) * 15, 30 + Mathf.Sin(a0) * 13, 32 + Mathf.Cos(a1) * 15, 30 + Mathf.Sin(a1) * 13, 2.5f, dk); }
        return t.Make();
    }
    public static Texture2D BoltTex(Color a)
    {
        var t = new Tex(64, 64, Clear); t.Tri(36, 60, 14, 28, 34, 30, a); t.Tri(28, 4, 50, 36, 30, 34, a); return t.Make();
    }
    static Texture2D[] stickers;
    static Texture2D Sticker(int i)
    {
        if (stickers == null) stickers = new[] { StarTex(C("#FFD76A"), C("#FFFFFF")), HeartTex(C("#FF5FB8")), SmileyTex(), BoltTex(C("#9DE3FF")), StarTex(C("#FF8FC6"), C("#FFFFFF")), EyeTex(C("#8E4FD6")), HeartTex(C("#B79AFF")), StarTex(C("#B79AFF"), C("#FFFFFF")) };
        return stickers[((i % stickers.Length) + stickers.Length) % stickers.Length];
    }

    // ─────────── vinilo, guitarra pixelada, post-its ───────────
    public static Texture2D VinylTex(Color label, int grooves = 6)
    {
        var t = new Tex(128, 128, Clear); t.Disc(64, 64, 62, C("#0C0812"), 1.2f);
        for (int r = 20; r < 60; r += Mathf.Max(3, 40 / grooves)) t.Ring(64, 64, r, 1, C("#2B2040"));
        t.Ellipse(44, 84, 26, 9, Color.white, 0.07f); t.Disc(64, 64, 22, label, 1.2f); t.Disc(64, 64, 3.5f, C("#0C0812"), 1f); t.Ring(64, 64, 17, 1, Color.white);
        return t.Make();
    }
    public static Texture2D PixelGuitar()
    {
        var t = new Tex(128, 128, C("#FBE6EF")); Color brown = C("#6B3F2A"), pink = C("#FF6FB5"), dpink = C("#C2306E"), dk = C("#2A1B22"), cream = C("#FFF4E0");
        System.Action<int, int, Color> px = (x, y, c) => t.Rect(x * 8, y * 8, x * 8 + 8, y * 8 + 8, c);
        for (int i = 0; i < 9; i++) { px(5 + i, 5 + i, brown); px(6 + i, 5 + i, brown); }
        px(13, 13, dk); px(14, 13, dk); px(13, 14, dk); px(14, 14, dk); px(12, 14, dk); px(14, 12, dk);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
        {
            float d1 = Mathf.Sqrt((x - 3.5f) * (x - 3.5f) + (y - 3.5f) * (y - 3.5f)), d2 = Mathf.Sqrt((x - 5.5f) * (x - 5.5f) + (y - 6.2f) * (y - 6.2f));
            if (d1 < 3.7f || d2 < 2.7f) px(x, y, (d1 > 2.9f && d2 > 1.8f) ? dpink : pink);
        }
        px(4, 4, dk); px(3, 4, dk); px(4, 3, dk); px(3, 3, dk); px(1, 1, cream); px(2, 1, cream);
        return t.Make(true);
    }
    public static Texture2D StickyTex(Color c, int seed)
    {
        var r = new System.Random(seed); var t = new Tex(64, 64, c); t.Rect(0, 56, 64, 64, Color.Lerp(c, Color.white, 0.3f));
        for (int k = 0; k < 5; k++) { float y = 46 - k * 9; float x0 = 8, len = 30 + r.Next(22); t.Line(x0, y, x0 + len, y + (float)r.NextDouble() * 2, 1.6f, C("#4A2A78"), 0.85f); }
        return t.Noise(0.02f, seed).Make();
    }

    // ─────────── moqueta, pantalla, teclado, calendario ───────────
    public static Texture2D CarpetTex()
    {
        var r = new System.Random(5); var t = new Tex(128, 128, new Color(0.93f, 0.93f, 0.93f));
        for (int y = 0; y < 128; y += 2) for (int x = 0; x < 128; x += 2) { float v = 0.88f + (float)r.NextDouble() * 0.12f; t.Rect(x, y, x + 2, y + 2, new Color(v, v * 0.985f, v)); }
        t.Noise(0.03f, 9); var tx = t.Make(); tx.wrapMode = TextureWrapMode.Repeat; return tx;
    }
    public static Texture2D ScreenTex()
    {
        var t = new Tex(160, 120, Color.black).Grad(C("#B98AF0"), C("#6B3FC0"));
        for (int i = 0; i < 18; i++) t.Disc(8 + (i * 37) % 150, 6 + (i * 53) % 108, 2.4f, Color.white, 1f, 0.35f);
        t.Rect(20, 28, 140, 98, C("#2A1B4A")); t.Rect(18, 30, 138, 100, C("#F6EEFF")); t.Rect(18, 88, 138, 100, C("#FF7FBF"));
        t.Disc(26, 94, 3, C("#FFD76A"), 1f); t.Disc(35, 94, 3, C("#9DE3FF"), 1f); t.Disc(44, 94, 3, C("#B7FFD0"), 1f);
        t.Rect(10, 8, 24, 18, C("#FFD76A")); t.Rect(10, 8, 17, 21, C("#FFD76A")); t.Rect(32, 8, 46, 18, C("#FF9BD2")); t.Rect(32, 8, 39, 21, C("#FF9BD2"));
        t.Heart(130, 20, 6, C("#FF3E8E")); t.Rect(0, 0, 160, 5, C("#E6D2FF"));
        return t.Make();
    }
    public static Texture2D KeysTex()
    {
        var t = new Tex(120, 40, C("#E7DAEF"));
        for (int row = 0; row < 4; row++) for (int k = 0; k < 14; k++) t.Rect(3 + k * 8.2f, 33 - row * 8, 3 + k * 8.2f + 7, 33 - row * 8 + 6.5f, row % 2 == 0 ? C("#FFF4FA") : C("#F5C6DC"));
        t.Rect(30, 1, 86, 7, C("#FFF4FA")); return t.Make();
    }
    public static Texture2D CalendarTex()
    {
        var t = new Tex(168, 200, C("#FFF8F2")); t.Rect(0, 150, 168, 200, C("#F28DB4")); t.Rect(0, 142, 168, 150, C("#F9C7DA"));
        for (int i = 0; i < 7; i++) t.Rect(4 + i * 23.5f, 126, 22 + i * 23.5f, 138, C("#FBE3EE"));
        int d = 1; for (int row = 0; row < 5; row++) for (int col = 0; col < 7; col++) { if (d > 30) break; float cx = 15 + col * 23.5f, cy = 112 - row * 22; if (d == 25) t.Disc(cx, cy, 10, C("#FF5FB8"), 1.2f, 0.35f); t.Digits(d.ToString(), cx, cy, 2.2f, C("#4A2A78")); d++; }
        t.Heart(24, 176, 9, C("#FFF1F8")); t.Heart(144, 176, 9, C("#FFF1F8")); return t.Noise(0.015f, 3).Make();
    }
    public static Texture2D CoverTex()
    {
        var r = new System.Random(21); var t = new Tex(256, 352, C("#F6A8C8")).Grad(C("#FBC4DA"), C("#EE8FB6"));
        for (int k = 0; k < 26; k++) { float x = r.Next(256), y = r.Next(352); Color c = Color.Lerp(C("#FFE7F1"), C("#D9B8FF"), (float)r.NextDouble()); if (k % 3 == 0) t.Heart(x, y, 5 + r.Next(5), c); else t.Disc(x, y, 3 + r.Next(5), c, 1.4f, 0.8f); }
        t.Line(-10, 330, 70, 352, 18, new Color(1f, 0.95f, 0.6f), 0.7f); t.Line(190, -4, 270, 24, 18, new Color(0.8f, 0.9f, 1f), 0.7f);
        t.Rect(26, 150, 230, 268, C("#FFF6FA")); t.Rect(30, 154, 226, 264, C("#FDE0EE")); t.Rect(24, 148, 232, 152, C("#C2306E")); t.Rect(24, 266, 232, 270, C("#C2306E"));
        t.Rect(46, 288, 112, 330, C("#9DB0FF")); t.Rect(50, 292, 108, 326, C("#2A1B4A")); t.Disc(79, 309, 9, C("#FF8FC6"), 1.2f);   // polaroid pegada
        t.Rect(140, 30, 214, 100, C("#FFF1D0")); t.Rect(144, 34, 210, 96, C("#FF8FA8")); t.Heart(177, 62, 14, C("#FFF1F8"));
        for (int k = 0; k < 7; k++) t.Line(34 + k * 5, 120, 34 + k * 5, 140, 1.5f, C("#8E4FD6"), 0.7f);
        return t.Noise(0.02f, 8).Make();
    }
    public static Texture2D BoothStrip()
    {
        var t = new Tex(44, 168, C("#FFF8F2"));
        for (int k = 0; k < 4; k++)
        {
            float y0 = 6 + k * 40; Color a = Color.Lerp(C("#F2B4D3"), C("#C9B3F0"), k / 3f);
            t.Rect(5, y0, 39, y0 + 34, a); t.Disc(22, y0 + 14, 9 + (k % 2) * 2, C("#3A2230"), 1.2f); t.Disc(22 + (k - 1.5f) * 3, y0 + 24, 6, C("#F2D6C0"), 1.2f); t.Rect(14, y0, 30, y0 + 9, C("#FF7FBF"));
        }
        return t.Noise(0.03f, 4).Vignette(0.2f).Make();
    }
    public static Texture2D PhoneTex()
    {
        var t = new Tex(60, 130, Color.black).Grad(C("#F6B5D6"), C("#7B5BD6")); t.Digits("0934", 30, 98, 3.2f, Color.white); t.Rect(18, 6, 42, 9, C("#FFFFFF"));
        t.Disc(30, 62, 13, C("#FFE3F1"), 1.2f, 0.5f); return t.Make();
    }
    public static Texture2D MagazineTex(int k)
    {
        var t = new Tex(80, 104, k == 0 ? C("#FFE3EE") : C("#E1D4FF")).Grad(k == 0 ? C("#FFE3EE") : C("#E1D4FF"), k == 0 ? C("#F28DB4") : C("#9B7BD0"));
        t.Rect(6, 84, 74, 98, k == 0 ? C("#C2306E") : C("#4A2A78")); t.Ellipse(40, 46, 20, 26, C("#3A2230")); t.Disc(40, 70, 11, C("#F2D6C0"), 1.2f); t.Rect(12, 8, 40, 14, Color.white, 0.9f); t.Rect(12, 18, 30, 22, Color.white, 0.7f);
        return t.Noise(0.02f, 6 + k).Make();
    }
    public static Texture2D PaintingMoon()
    {
        var t = new Tex(120, 160, Color.black).Grad(C("#F7C7DD"), C("#8E6BC0")); t.Disc(78, 112, 20, C("#FFF4E0"), 2f); t.Disc(86, 116, 17, C("#C8A5E8"), 2f, 0.9f);
        for (int k = 0; k < 24; k++) t.Disc((k * 47) % 120, 70 + (k * 29) % 85, 1.1f, Color.white, 1f, 0.9f);
        t.Tri(-10, 0, 40, 64, 90, 0, C("#4A2F7A")); t.Tri(50, 0, 100, 52, 140, 0, C("#3A2468")); t.Rect(0, 0, 120, 14, C("#2A1648"));
        return t.Noise(0.03f, 11).Make();
    }
    public static Texture2D PaintingFlowers()
    {
        var t = new Tex(120, 160, C("#FBEFE6")).Grad(C("#FFF4EA"), C("#F2D7DD"));
        t.Rect(40, 20, 80, 62, C("#C9B3F0")); t.Ellipse(60, 62, 20, 5, C("#E6D8F8"));
        for (int k = 0; k < 7; k++) { float x = 30 + k * 10; t.Line(60, 60, x, 100 + (k % 3) * 8, 1.8f, C("#3F8A62")); }
        for (int k = 0; k < 7; k++) { float x = 30 + k * 10, y = 100 + (k % 3) * 8; Color c = k % 2 == 0 ? C("#F26B95") : C("#FFB4D0"); t.Disc(x, y, 9, c, 1.4f); t.Disc(x, y, 3.5f, C("#FFE08A"), 1.2f); }
        return t.Noise(0.03f, 12).Make();
    }
}
