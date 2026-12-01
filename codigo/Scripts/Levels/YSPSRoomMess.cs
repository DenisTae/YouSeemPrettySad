using System.Collections.Generic;
using UnityEngine;

/// <summary>Cosas tiradas por el suelo (guitarras, cajas, patineta, teclado rojo, tocadiscos…) y su sitio cuando todo se ordena; detalles pequeños y el diario decorado.</summary>
public static partial class YSPSRoomPlus
{
    // ───────────── objetos ─────────────
    static Transform GuitarCase(Vector3 pos, float yaw)
    {
        var g = G(T, "funda_guitarra", pos, new Vector3(0, yaw, 0)); var body = M("#2E2540", 0.45f); var gold = M("#E8C46A", 0.85f);
        Soft(g, new Vector3(0, 0.085f, 0), new Vector3(1.05f, 0.17f, 0.42f), body, 0.3f, 0.06f);
        Bx(g, new Vector3(0, 0.085f, 0), new Vector3(1.06f, 0.006f, 0.425f), M("#1A1424", 0.5f));
        for (int i = 0; i < 3; i++) Bx(g, new Vector3(-0.3f + i * 0.3f, 0.085f, -0.212f), new Vector3(0.06f, 0.045f, 0.012f), gold);
        Bx(g, new Vector3(0, 0.1f, 0.215f), new Vector3(0.16f, 0.04f, 0.02f), M("#6B4A3A", 0.4f));
        for (int i = 0; i < 9; i++) Decal(g, new Vector3(Rn(-0.42f, 0.42f), 0.1715f, Rn(-0.14f, 0.14f)), new Vector2(0.09f + (i % 3) * 0.02f, 0.09f + (i % 3) * 0.02f), Sticker(i + 2), Up(Rn(0, 360)));
        return g;
    }
    static Transform ElectricGuitar(Vector3 pos, float yaw)
    {
        var g = G(T, "guitarra_electrica", pos, new Vector3(0, yaw, 0)); var body = M("#E8559A", 0.85f); var wood = M("#6B3F2A", 0.5f); var dk = M("#1A1424", 0.6f); var met = M("#D9D2E6", 0.9f);
        var lo = Sp(g, new Vector3(0, 0, -0.13f), 0.5f, body); lo.transform.localScale = new Vector3(0.32f, 0.045f, 0.38f);
        var up = Sp(g, new Vector3(0, 0, 0.07f), 0.5f, body); up.transform.localScale = new Vector3(0.25f, 0.045f, 0.26f);
        Bx(g, new Vector3(0, 0.014f, 0.46f), new Vector3(0.048f, 0.022f, 0.66f), wood); Bx(g, new Vector3(0, 0.027f, 0.46f), new Vector3(0.044f, 0.004f, 0.64f), dk);
        Bx(g, new Vector3(0, 0.012f, 0.85f), new Vector3(0.075f, 0.018f, 0.14f), dk);
        for (int i = 0; i < 6; i++) Sp(g, new Vector3((i % 2 == 0 ? -1 : 1) * 0.04f, 0.015f, 0.8f + (i / 2) * 0.035f), 0.008f, met);
        Bx(g, new Vector3(0, 0.026f, -0.02f), new Vector3(0.11f, 0.012f, 0.032f), dk); Bx(g, new Vector3(0, 0.026f, -0.12f), new Vector3(0.11f, 0.012f, 0.032f), dk); Bx(g, new Vector3(0, 0.025f, -0.24f), new Vector3(0.1f, 0.01f, 0.02f), met);
        for (int i = 0; i < 2; i++) Cy(g, new Vector3(0.09f, 0.03f, -0.2f - i * 0.05f), 0.014f, 0.016f, met);
        for (int i = 0; i < 4; i++) Bx(g, new Vector3((i - 1.5f) * 0.006f, 0.0305f, 0.45f), new Vector3(0.0018f, 0.002f, 0.88f), met);
        return g;
    }
    static Texture2D pianoKeys;
    static Transform RedKeyboard(Vector3 pos, float yaw)
    {
        var g = G(T, "teclado_rojo", pos, new Vector3(0, yaw, 0));
        Bx(g, new Vector3(0, 0.025f, 0), new Vector3(0.92f, 0.05f, 0.27f), M("#D8243C", 0.8f));
        if (pianoKeys == null) { var t = new Tex(180, 40, C("#FFFFFF")); for (int k = 0; k < 22; k++) { t.Rect(k * 8.2f, 0, k * 8.2f + 0.8f, 40, C("#BBBBC8")); if (k % 7 != 2 && k % 7 != 6) t.Rect(k * 8.2f + 5.5f, 14, k * 8.2f + 10.7f, 40, C("#15101C")); } pianoKeys = t.Make(); }
        Decal(g, new Vector3(0, 0.0512f, -0.045f), new Vector2(0.82f, 0.15f), pianoKeys, Up());
        Bx(g, new Vector3(0, 0.0508f, 0.092f), new Vector3(0.82f, 0.001f, 0.06f), M("#1A1424", 0.4f));
        for (int i = 0; i < 6; i++) Cy(g, new Vector3(-0.3f + i * 0.06f, 0.054f, 0.095f), 0.009f, 0.008f, M("#E6E6EE", 0.8f));
        return g;
    }
    static Transform RecordPlayer(Vector3 pos, float yaw)
    {
        var g = G(T, "tocadiscos", pos, new Vector3(0, yaw, 0)); var pk = M("#F2A6C4", 0.6f); var cr = M("#FFF1E6", 0.5f); var gold = M("#E8C46A", 0.85f);
        Soft(g, new Vector3(0, 0.045f, 0), new Vector3(0.42f, 0.09f, 0.31f), pk, 0.25f, 0.04f); Bx(g, new Vector3(0, 0.091f, 0), new Vector3(0.4f, 0.004f, 0.29f), cr);
        Cy(g, new Vector3(-0.03f, 0.1f, 0), 0.115f, 0.012f, M("#1A1424", 0.7f)); Cy(g, new Vector3(-0.03f, 0.108f, 0), 0.108f, 0.004f, M("#0C0812", 0.9f)); Cy(g, new Vector3(-0.03f, 0.11f, 0), 0.035f, 0.004f, M("#FF5FB8", 0.5f));
        Seg(g, new Vector3(0.15f, 0.1f, 0.1f), new Vector3(0.07f, 0.115f, 0.0f), 0.004f, M("#D9D2E6", 0.9f)); Sp(g, new Vector3(0.15f, 0.1f, 0.1f), 0.014f, gold);
        var lid = G(g, "tapa", new Vector3(0, 0.09f, 0.155f), new Vector3(100, 0, 0)); Soft(lid, new Vector3(0, 0.012f, -0.155f), new Vector3(0.42f, 0.024f, 0.31f), pk, 0.25f, 0.04f);
        foreach (int s in new[] { -1, 1 }) Bx(g, new Vector3(s * 0.12f, 0.045f, -0.158f), new Vector3(0.04f, 0.03f, 0.008f), gold);
        for (int i = 0; i < 6; i++) Cy(g, new Vector3(0.17f, 0.093f, -0.1f + i * 0.02f), 0.006f, 0.004f, M("#9B7BD0", 0.5f));
        return g;
    }
    static Transform Skateboard(Vector3 pos, Vector3 euler)
    {
        var g = G(T, "patineta", pos, euler); var deck = M("#E58FB2", 0.6f); var gr = M("#2A2236", 0.3f); var wh = M("#FFF1F8", 0.6f);
        Soft(g, new Vector3(0, 0, 0), new Vector3(0.8f, 0.018f, 0.21f), deck, 0.95f, 0.05f);
        Bx(g, new Vector3(0, 0.0095f, 0), new Vector3(0.7f, 0.002f, 0.19f), gr);
        Decal(g, new Vector3(0, -0.0105f, 0), new Vector2(0.14f, 0.14f), StarTex(C("#FFD76A"), Color.white), Quaternion.Euler(-90, 0, 0));
        foreach (int sx in new[] { -1, 1 }) { Bx(g, new Vector3(sx * 0.26f, -0.02f, 0), new Vector3(0.06f, 0.016f, 0.12f), M("#C9C0DC", 0.9f)); foreach (int sz in new[] { -1, 1 }) { var w = Cy(g, new Vector3(sx * 0.26f, -0.035f, sz * 0.085f), 0.03f, 0.035f, wh); w.transform.localRotation = Quaternion.Euler(90, 0, 0); } }
        return g;
    }
    static Transform CardboardBox(Vector3 pos, float yaw, string label)
    {
        var g = G(T, "caja_con_ropa", pos, new Vector3(0, yaw, 0)); var cb = M("#C99B6A", 0.12f); var tape = M("#E6C79A", 0.3f);
        Bx(g, new Vector3(0, 0.005f, 0), new Vector3(0.44f, 0.01f, 0.36f), cb);
        Bx(g, new Vector3(0, 0.15f, -0.178f), new Vector3(0.44f, 0.3f, 0.008f), cb); Bx(g, new Vector3(0, 0.15f, 0.178f), new Vector3(0.44f, 0.3f, 0.008f), cb);
        Bx(g, new Vector3(-0.218f, 0.15f, 0), new Vector3(0.008f, 0.3f, 0.36f), cb); Bx(g, new Vector3(0.218f, 0.15f, 0), new Vector3(0.008f, 0.3f, 0.36f), cb);
        var f1 = Bx(g, new Vector3(0, 0.32f, -0.255f), new Vector3(0.44f, 0.008f, 0.18f), cb); f1.transform.localRotation = Quaternion.Euler(-32, 0, 0); var f2 = Bx(g, new Vector3(0.28f, 0.28f, 0), new Vector3(0.18f, 0.008f, 0.36f), cb); f2.transform.localRotation = Quaternion.Euler(0, 0, 50);
        Bx(g, new Vector3(0, 0.298f, -0.182f), new Vector3(0.1f, 0.003f, 0.004f), tape); Txt(g, label, new Vector3(0, 0.12f, -0.1835f), 0.05f, Pal.H("#3A2230"), Quaternion.identity);
        string[] cl = { "#F28DB4", "#B79AFF", "#FFF1F8", "#8FA0E8" };
        for (int i = 0; i < 4; i++) Soft(g, new Vector3(Rn(-0.12f, 0.12f), 0.24f + i * 0.02f, Rn(-0.09f, 0.09f)), new Vector3(0.3f, 0.1f, 0.24f), M(cl[i], 0.1f), 0.7f, 0.5f).transform.localRotation = Quaternion.Euler(Rn(-8, 8), Rn(0, 90), Rn(-8, 8));
        Soft(g, new Vector3(0.2f, 0.22f, -0.2f), new Vector3(0.2f, 0.07f, 0.16f), M("#F28DB4", 0.1f), 0.7f, 0.5f).transform.localRotation = Quaternion.Euler(10, 20, -30);
        return g;
    }
    static Texture2D globeTex;
    static Transform Globe(Vector3 pos)
    {
        var g = G(T, "globo_terraqueo", pos); var gold = M("#E8C46A", 0.85f);
        if (globeTex == null) { var t = new Tex(128, 64, C("#9DC9F2")); for (int k = 0; k < 9; k++) t.Ellipse(Rn(6, 122), Rn(14, 50), Rn(8, 20), Rn(5, 12), k % 2 == 0 ? C("#F6C4D6") : C("#C9B3F0")); globeTex = t.Noise(0.02f, 3).Make(); globeTex.wrapMode = TextureWrapMode.Repeat; }
        Cy(g, new Vector3(0, 0.01f, 0), 0.07f, 0.02f, gold); Cy(g, new Vector3(0, 0.05f, 0), 0.008f, 0.06f, gold);
        var gl = G(g, "esfera", new Vector3(0, 0.17f, 0), new Vector3(0, 0, 23)); var sph = Sp(gl, Vector3.zero, 0.1f, Pal.Textured(globeTex, 0.5f));
        for (int i = 0; i < 18; i++) { float a = i / 18f * Mathf.PI * 2f; Sp(g, new Vector3(Mathf.Cos(a) * 0.115f * 0.4f * 0, 0.17f + Mathf.Sin(a) * 0.115f, Mathf.Cos(a) * 0.115f), 0.004f, gold); }
        return g;
    }
    static Transform Boombox(Vector3 pos, float yaw)
    {
        var g = G(T, "radiocasete", pos, new Vector3(0, yaw, 0)); var body = M("#C9C0DC", 0.85f); var dk = M("#1F1A2A", 0.5f); var gold = M("#E8C46A", 0.85f);
        Soft(g, new Vector3(0, 0.11f, 0), new Vector3(0.52f, 0.22f, 0.17f), body, 0.3f, 0.04f);
        foreach (int s in new[] { -1, 1 }) { var sp = Cy(g, new Vector3(s * 0.17f, 0.105f, -0.087f), 0.065f, 0.012f, dk); sp.transform.localRotation = Quaternion.Euler(90, 0, 0); var co = Cy(g, new Vector3(s * 0.17f, 0.105f, -0.095f), 0.03f, 0.012f, M("#3A2F4A", 0.6f)); co.transform.localRotation = Quaternion.Euler(90, 0, 0); Sp(g, new Vector3(s * 0.17f, 0.105f, -0.1f), 0.008f, gold); }
        Bx(g, new Vector3(0, 0.13f, -0.088f), new Vector3(0.14f, 0.075f, 0.008f), M("#2E2540", 0.8f)); Bx(g, new Vector3(0, 0.185f, -0.088f), new Vector3(0.1f, 0.018f, 0.006f), Pal.Glow(Pal.H("#9DFFD0"), 1.8f));
        for (int i = 0; i < 5; i++) Bx(g, new Vector3(-0.055f + i * 0.0275f, 0.07f, -0.088f), new Vector3(0.02f, 0.015f, 0.008f), i == 2 ? M("#FF5FB8", 0.5f) : dk);
        Seg(g, new Vector3(-0.2f, 0.22f, 0), new Vector3(0.2f, 0.22f, 0), 0.007f, gold); Seg(g, new Vector3(-0.2f, 0.215f, 0), new Vector3(-0.2f, 0.225f, 0), 0.007f, gold);
        Seg(g, new Vector3(0.24f, 0.22f, 0.05f), new Vector3(0.36f, 0.4f, 0.09f), 0.0035f, M("#E6E6EE", 0.9f));
        return g;
    }
    static Transform Sneaker(Vector3 pos, float yaw, bool tipped)
    {
        var g = G(T, "zapatilla", pos, new Vector3(tipped ? 80 : 0, yaw, 0));
        Soft(g, new Vector3(0, 0.014f, 0), new Vector3(0.1f, 0.03f, 0.27f), M("#FFFFFF", 0.4f), 0.5f, 0.1f); Soft(g, new Vector3(0, 0.055f, -0.02f), new Vector3(0.088f, 0.06f, 0.2f), M("#F28DB4", 0.3f), 0.6f, 0.3f);
        Soft(g, new Vector3(0, 0.04f, -0.1f), new Vector3(0.09f, 0.045f, 0.09f), M("#FFFFFF", 0.4f), 0.6f, 0.3f); Soft(g, new Vector3(0, 0.07f, 0.1f), new Vector3(0.085f, 0.07f, 0.06f), M("#F28DB4", 0.3f), 0.6f, 0.3f);
        for (int i = 0; i < 3; i++) Bx(g, new Vector3(0, 0.088f, -0.05f + i * 0.03f), new Vector3(0.05f, 0.004f, 0.006f), M("#FFFFFF", 0.3f));
        return g;
    }

    // ───────────── suelo desordenado + sitio donde se guarda todo ─────────────
    static void Floor()
    {
        // consola baja bajo la ventana (aquí acaban el teclado y los CDs)
        var con = G(T, "consola", new Vector3(-2.0f, 0, 2.88f)); var wh = M("#EFE3F4", 0.5f); var gold = M("#E8C46A", 0.85f);
        Bx(con, new Vector3(0, 0.26f, 0), new Vector3(1.6f, 0.46f, 0.38f), wh); Bx(con, new Vector3(0, 0.495f, 0), new Vector3(1.66f, 0.03f, 0.42f), M("#F7ECF9", 0.6f));
        foreach (int s in new[] { -1, 1 }) { Bx(con, new Vector3(s * 0.4f, 0.26f, -0.195f), new Vector3(0.72f, 0.38f, 0.01f), M("#E4D4EE", 0.5f)); Sp(con, new Vector3(s * 0.4f, 0.28f, -0.205f), 0.014f, gold); }
        foreach (int sx in new[] { -1, 1 }) Cy(con, new Vector3(sx * 0.76f, 0.015f, 0), 0.02f, 0.03f, gold);

        // guitarra eléctrica: tirada → apoyada en la pared
        var eg = ElectricGuitar(new Vector3(-0.9f, 0.035f, -0.95f), 55f); B.AddProp(eg, new Vector3(-1.55f, 0.34f, -2.93f), new Vector3(-86, 180, 0));
        // funda con pegatinas: abierta en el suelo → de pie contra la pared
        var gc = GuitarCase(new Vector3(-1.5f, 0, -2.35f), 12f); B.AddProp(gc, new Vector3(-2.45f, 0.53f, -2.82f), new Vector3(0, 0, -90));
        // patineta boca abajo → colgada de pie
        var sk = Skateboard(new Vector3(1.35f, 0.045f, -0.35f), new Vector3(180, -35, 0)); B.AddProp(sk, new Vector3(-2.0f, 0.41f, -2.9f), new Vector3(0, 0, 90));
        // tocadiscos con la tapa abierta → encima del librero
        var rp = RecordPlayer(new Vector3(-0.1f, 0.0f, 0.95f), 14f); B.AddProp(rp, new Vector3(3.4f, 2.0f, -0.72f), new Vector3(0, 90, 0));
        // teclado rojo → sobre la consola
        var kb = RedKeyboard(new Vector3(0.95f, 0.0f, 1.75f), -28f); B.AddProp(kb, new Vector3(-2.2f, 0.51f, 2.88f), new Vector3(0, 0, 0));
        // radiocasete + CDs → librero / consola
        var bb = Boombox(new Vector3(1.35f, 0.0f, 2.4f), 200f); B.AddProp(bb, new Vector3(3.4f, 2.0f, -1.28f), new Vector3(0, 90, 0));
        for (int i = 0; i < 5; i++)
        {
            var cd = Cy(T, new Vector3(Rn(0.7f, 1.7f), 0.004f + i * 0.0006f, Rn(1.9f, 2.55f)), 0.06f, 0.003f, Pal.Lit(Color.Lerp(Pal.H("#F28DB4"), Pal.H("#9DE3FF"), i / 4f), 0.95f)); cd.transform.localRotation = Quaternion.Euler(0, Rn(0, 360), 0);
            Cy(cd.transform, Vector3.zero, 0.2f, 1.2f, M("#1A1424", 0.5f)).transform.localScale = new Vector3(0.16f, 1.1f, 0.16f);
            B.AddProp(cd.transform, new Vector3(-1.45f + i * 0.0f, 0.515f + i * 0.0035f, 2.84f), new Vector3(0, 12 * i, 0));
        }
        // cajas de cartón con ropa → se guardan en el armario (desaparecen dentro)
        var bx1 = CardboardBox(new Vector3(-0.4f, 0, -2.3f), 30f, "ropa"); B.AddProp(bx1, new Vector3(-3.0f, 0.2f, -2.2f), new Vector3(0, 0, 0), Vector3.zero);
        var bx2 = CardboardBox(new Vector3(0.1f, 0, -1.5f), -22f, "verano"); B.AddProp(bx2, new Vector3(-3.0f, 0.2f, -2.2f), new Vector3(0, 0, 0), Vector3.zero);
        var lacy = U.Quad(T, new Vector3(-0.4f, 0.31f, -2.3f), new Vector2(0.09f, 0.09f), Pal.Sprite(StickyTex(C("#FFFFFF"), 9)), Up(25)); lacy.transform.SetParent(bx1, true); B.extraNotes.Add((lacy.transform, "lacy", "Leer etiqueta de la caja"));
        // ropa suelta
        string[] cl = { "#F5C6DC", "#B79AFF", "#FFFFFF", "#8FA0E8", "#F28DB4", "#2E2540" };
        for (int i = 0; i < 6; i++)
        {
            var t = Soft(T, new Vector3(Rn(-1.2f, 1.6f), 0.015f + i * 0.004f, Rn(-1.9f, 1.6f)), new Vector3(0.42f, 0.03f, 0.34f), M(cl[i], 0.1f), 0.7f, 0.4f); t.transform.localRotation = Quaternion.Euler(0, Rn(0, 360), 0);
            B.AddProp(t.transform, new Vector3(-3.0f, 0.3f, -2.2f), Vector3.zero, Vector3.zero);
        }
        // zapatillas
        var s1 = Sneaker(new Vector3(0.35f, 0.0f, 2.0f), 25f, false); B.AddProp(s1, new Vector3(-2.55f, 0, -2.5f), new Vector3(0, 90, 0));
        var s2 = Sneaker(new Vector3(0.7f, 0.045f, 1.6f), -40f, true); B.AddProp(s2, new Vector3(-2.55f, 0, -2.25f), new Vector3(0, 90, 0));
        // globo terráqueo → librero
        var gl = Globe(new Vector3(-0.35f, 0.0f, 2.25f)); B.AddProp(gl, new Vector3(3.4f, 2.0f, -1.7f), new Vector3(0, 0, 0));
        // libros con títulos: apilados en el suelo → en el librero
        var bs = new[] { ("dear diary", "#F29BBE", 0.22f, 0.32f), ("it's complicated", "#B79AFF", 0.2f, 0.28f), ("poemas", "#8FD3C0", 0.18f, 0.26f), ("photo club", "#FFD76A", 0.2f, 0.27f), ("cartas", "#F28D7A", 0.17f, 0.25f) };
        for (int i = 0; i < bs.Length; i++)
        {
            var bk = Book(T, new Vector3(-0.8f + (i < 3 ? 0 : 1.35f), 0.01f + (i < 3 ? i : i - 3) * 0.032f, 0.35f + (i < 3 ? 0 : 1.9f)), Rn(-40, 40), new Vector3(bs[i].Item3, 0.03f, bs[i].Item4), bs[i].Item2, bs[i].Item1);
            B.AddProp(bk, new Vector3(3.22f, 0.98f + i * 0.032f, -0.6f), new Vector3(0, 90, 0));
        }
        // revistas → banco
        for (int i = 0; i < 2; i++)
        {
            var mg = G(T, "revista", new Vector3(-0.6f + i * 1.8f, 0.012f, 1.4f + i * 0.3f), new Vector3(0, Rn(-50, 50), 0)); Bx(mg, new Vector3(0, 0.003f, 0), new Vector3(0.22f, 0.006f, 0.29f), M("#FFF8F0", 0.3f)); Decal(mg, new Vector3(0, 0.0065f, 0), new Vector2(0.21f, 0.28f), MagazineTex(i), Up());
            B.AddProp(mg, new Vector3(-0.95f, 0.455f + i * 0.007f, 0.4f), new Vector3(0, 90, 0));
        }
        // polaroids sueltas → se cuelgan en la pared del collage
        for (int i = 0; i < 8; i++)
        {
            var ph = U.Quad(T, new Vector3(Rn(-1.2f, 2.0f), 0.007f + i * 0.0008f, Rn(-1.5f, 2.0f)), new Vector2(0.17f, 0.21f), Pal.Sprite(YSPSPhotos.Get(i + 4)), Up(Rn(0, 360)));
            B.AddProp(ph.transform, new Vector3(-2.45f + i * 0.25f, 0.9f + (i % 2) * 0.17f, -3.034f), new Vector3(0, 180, Rn(-10, 10)));
        }
        // hojas escritas → pila en el escritorio
        for (int i = 0; i < 5; i++)
        {
            var sh = U.Quad(T, new Vector3(Rn(-0.8f, 2.0f), 0.01f + i * 0.0007f, Rn(-0.8f, 1.6f)), new Vector2(0.21f, 0.3f), Pal.Sprite(PuzzleArt.Note(i + 1)), Up(Rn(0, 360)));
            B.AddProp(sh.transform, new Vector3(2.78f, 0.85f + i * 0.0035f, 1.1f), new Vector3(90, Rn(-8, 8), 0));
        }
    }

    // ───────────── detalles pequeños ─────────────
    static void Details()
    {
        var plate = M("#FFF8EE", 0.35f); var dk = M("#2A2236", 0.4f);
        // interruptor y enchufe
        var sw = G(T, "interruptor", new Vector3(1.25f, 1.25f, 3.043f)); Bx(sw, Vector3.zero, new Vector3(0.075f, 0.12f, 0.012f), plate); Bx(sw, new Vector3(0, 0.01f, -0.008f), new Vector3(0.02f, 0.04f, 0.012f), M("#E6E6EE", 0.8f));
        var oc = G(T, "enchufe", new Vector3(2.1f, 0.4f, 3.043f)); Bx(oc, Vector3.zero, new Vector3(0.075f, 0.12f, 0.012f), plate); for (int i = 0; i < 2; i++) { Bx(oc, new Vector3(0, 0.025f - i * 0.05f, -0.007f), new Vector3(0.03f, 0.03f, 0.004f), dk); }
        var oc2 = G(T, "enchufe2", new Vector3(3.543f, 0.35f, 1.0f), new Vector3(0, 90, 0)); Bx(oc2, Vector3.zero, new Vector3(0.075f, 0.12f, 0.012f), plate); for (int i = 0; i < 2; i++) Bx(oc2, new Vector3(0, 0.025f - i * 0.05f, -0.007f), new Vector3(0.03f, 0.03f, 0.004f), dk);
        // detector de humo y ventilación
        Cy(T, new Vector3(-0.8f, 3.035f, -0.9f), 0.06f, 0.025f, plate); Sp(T, new Vector3(-0.8f, 3.02f, -0.9f), 0.009f, Pal.Glow(Pal.H("#FF4A5E"), 2f));
        // cable de la lámpara bajando por la pata del escritorio
        Seg(T, new Vector3(3.5f, 0.79f, 0.7f), new Vector3(3.5f, 0.35f, 0.8f), 0.003f, M("#F2E9F5", 0.4f)); Seg(T, new Vector3(3.5f, 0.35f, 0.8f), new Vector3(3.54f, 0.35f, 1.0f), 0.003f, M("#F2E9F5", 0.4f));
        // posavasos con taza en la mesita de noche
        Cy(T, new Vector3(-3.2f, 0.601f, -1.5f), 0.04f, 0.004f, M("#F7B9D6", 0.3f)); YSPSProps.Mug(T, new Vector3(-3.2f, 0.605f, -1.5f), Pal.H("#FFFFFF"));
        // conchas / pulseras en el tocador y velas
        for (int i = 0; i < 3; i++) YSPSProps.CandleJar(T, new Vector3(1.9f + i * 0.1f, 0.79f, -2.95f), true);
    }

    // ───────────── diario "Dear Diary, it's complicated" ─────────────
    static void Diary()
    {
        var d = B.diary; if (d == null) return;
        var back = d.GetChild(0).GetComponent<Renderer>(); if (back != null) back.sharedMaterial = M("#E27DA8", 0.5f);
        var cov = G(d, "portada", new Vector3(-0.15f, 0.073f, 0)); var gold = M("#E8C46A", 0.85f);
        Bx(cov, Vector3.zero, new Vector3(0.31f, 0.012f, 0.44f), M("#F29BBE", 0.55f));
        Decal(cov, new Vector3(0, 0.0065f, 0), new Vector2(0.3f, 0.42f), CoverTex(), Up());
        Txt(cov, "Dear Diary,", new Vector3(0, 0.0072f, 0.05f), 0.04f, Pal.H("#C2306E"), Up());
        Txt(cov, "it's complicated", new Vector3(0, 0.0072f, 0.012f), 0.02f, Pal.H("#5B3A9A"), Up());
        foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) Bx(cov, new Vector3(sx * 0.15f, 0.0035f, sz * 0.215f), new Vector3(0.025f, 0.014f, 0.025f), gold);
        Bx(cov, new Vector3(0.12f, 0.0075f, 0), new Vector3(0.012f, 0.002f, 0.44f), M("#F7E3C8", 0.4f)); Sp(cov, new Vector3(0.12f, 0.009f, 0.0f), 0.014f, gold);
        Bx(cov, new Vector3(0.05f, 0.002f, -0.27f), new Vector3(0.012f, 0.003f, 0.1f), M("#C2306E", 0.4f));   // marcapáginas
        B.pages.Insert(0, cov);
        var pen = G(d, "boli", new Vector3(0.1f, 0.082f, 0.17f), new Vector3(0, 40, 0)); Cy(pen, Vector3.zero, 0.005f, 0.14f, M("#B79AFF", 0.7f)).transform.localRotation = Quaternion.Euler(0, 0, 90);
    }
}
