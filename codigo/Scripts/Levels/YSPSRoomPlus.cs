using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Habitación de Arivelle, versión fiel a las fotos de referencia: cama lavanda con máquina de escribir, escritorio con monitor CRT,
/// tocador con espejo de bombillas (que refleja a la protagonista), cortinas rosas con volantes y lazos, guirnalda de polaroids,
/// collage de pared y un montón de cosas tiradas que se ordenan solas en el epílogo (cada una se registra con AddProp).
/// Todo está hecho con primitivas y texturas dibujadas por código.
/// </summary>
public static partial class YSPSRoomPlus
{
    static BedroomBuilder B; static Transform T; static System.Random rnd;

    // ───────────────── ayudas ─────────────────
    static Material M(string hex, float s = 0.35f) => Pal.Lit(Pal.H(hex), s);
    static GameObject Bx(Transform p, Vector3 pos, Vector3 sz, Material m) => U.Box(p, pos, sz, m, false);
    static GameObject Cy(Transform p, Vector3 pos, float r, float h, Material m) => U.Cyl(p, pos, r, h, m, false);
    static GameObject Sp(Transform p, Vector3 pos, float r, Material m) => U.Sph(p, pos, r, m, false);
    static Transform G(Transform p, string n, Vector3 pos, Vector3 euler = default(Vector3)) { var t = U.Empty(p, n, pos).transform; t.localRotation = Quaternion.Euler(euler); return t; }
    static float Rn(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
    static GameObject Soft(Transform p, Vector3 pos, Vector3 sz, Material m, float round = 0.4f, float puff = 0.1f) => YSPSSoft.Make(p, pos, sz, m, round, puff, 0f, false, "blando");
    static void Sec(string n, System.Action a) { try { a(); } catch (System.Exception e) { Debug.LogWarning("YSPS habitación [" + n + "]: " + e.Message + "\n" + e.StackTrace); } }
    static void Hide(Transform t) { if (t == null) return; foreach (var r in t.GetComponentsInChildren<Renderer>(true)) r.enabled = false; }
    static GameObject Seg(Transform p, Vector3 a, Vector3 b, float r, Material m)
    { var g = U.Cyl(p, (a + b) * 0.5f, r, (b - a).magnitude, m, false); g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized); return g; }
    static GameObject Decal(Transform p, Vector3 pos, Vector2 size, Texture2D tex, Quaternion rot) => U.Quad(p, pos, size, Pal.Sprite(tex), rot);
    static Quaternion Back(float roll = 0) => Quaternion.Euler(0, 180, roll);     // mira hacia +z (pared trasera)
    static Quaternion Up(float yaw = 0) => Quaternion.Euler(90, yaw, 0);           // mira hacia arriba
    static TextMesh Txt(Transform p, string s, Vector3 pos, float size, Color c, Quaternion rot) { var tm = U.Label(p, s, pos, size, c); tm.transform.localRotation = rot; return tm; }

    static void Bow(Transform p, Vector3 pos, float s, Material m, float roll = 0f)
    {
        var g = G(p, "lazo", pos, new Vector3(0, 0, roll));
        var l = Sp(g, new Vector3(-s * 0.55f, 0, 0), s * 0.5f, m); l.transform.localScale = new Vector3(s * 1.0f, s * 0.62f, s * 0.35f); l.transform.localRotation = Quaternion.Euler(0, 0, 12);
        var r = Sp(g, new Vector3(s * 0.55f, 0, 0), s * 0.5f, m); r.transform.localScale = new Vector3(s * 1.0f, s * 0.62f, s * 0.35f); r.transform.localRotation = Quaternion.Euler(0, 0, -12);
        Sp(g, Vector3.zero, s * 0.2f, m);
        Bx(g, new Vector3(-s * 0.14f, -s * 0.45f, 0), new Vector3(s * 0.12f, s * 0.6f, s * 0.05f), m).transform.localRotation = Quaternion.Euler(0, 0, 12);
        Bx(g, new Vector3(s * 0.14f, -s * 0.45f, 0), new Vector3(s * 0.12f, s * 0.6f, s * 0.05f), m).transform.localRotation = Quaternion.Euler(0, 0, -12);
    }

    public static void Carpet(GameObject floor)
    {
        var r = floor.GetComponent<Renderer>(); if (r == null || r.sharedMaterial == null) return;
        r.sharedMaterial.mainTexture = CarpetTex(); r.sharedMaterial.mainTextureScale = new Vector2(16, 14);
    }

    // ═════════════════════════ ENTRADA ═════════════════════════
    public static void Dress(BedroomBuilder bb, Transform root)
    {
        B = bb; T = root; rnd = new System.Random(77);
        Sec("limpieza", Cleanup); Sec("ventana", Window); Sec("cama", Bed); Sec("escritorio", Desk); Sec("tocador", Vanity);
        Sec("collage", WallCollage); Sec("guirnaldas", Garlands); Sec("suelo", Floor); Sec("cuadros", Frames); Sec("detalles", Details); Sec("diario", Diary);
    }

    static void Cleanup()
    {
        for (int i = 0; i < 2 && i < B.mirrorT.childCount; i++) B.mirrorT.GetChild(i).gameObject.SetActive(false);   // marco ovalado antiguo
        Hide(B.recordPlayer); Hide(T.Find("acabados/taburete")); Hide(B.chair);
    }

    // ═════════════════════════ VENTANA: cortinas rosas con volantes + visillo con lacitos ═════════════════════════
    static void Window()
    {
        var pink = M("#E58FB2"); var deep = M("#C45C8C"); var white = M("#FFF3F8", 0.4f); var rib = M("#F9C7DA", 0.45f); var gold = M("#E8C46A", 0.8f);
        foreach (var c in new[] { B.curtL, B.curtR })
        {
            if (c == null) continue; float side = c == B.curtL ? 1f : -1f;
            var h = new GameObject("mundo").transform; h.SetParent(c, false); h.localPosition = Vector3.zero; h.localRotation = Quaternion.identity;
            h.localScale = new Vector3(1f / c.localScale.x, 1f / c.localScale.y, 1f / c.localScale.z);   // dentro de "mundo" las unidades son metros
            float w = c.localScale.x;
            int n = Mathf.RoundToInt(w / 0.1f);
            for (int i = 0; i < n; i++) { var s = Sp(h, new Vector3(-w * 0.5f + (i + 0.5f) * w / n, 1.17f, -0.12f), 0.075f, i % 2 == 0 ? pink : deep); s.transform.localScale = new Vector3(w / n * 1.5f, 0.2f, 0.12f); }
            for (int i = 0; i < n * 2; i++) { var s = Sp(h, new Vector3(-w * 0.5f + (i + 0.5f) * w / (n * 2), -1.23f, -0.1f), 0.03f, white); s.transform.localScale = new Vector3(0.055f, 0.06f, 0.05f); }
            for (int i = 0; i < n; i++) { var s = Sp(h, new Vector3(-w * 0.5f + (i + 0.5f) * w / n, 0.99f, -0.14f), 0.04f, white); s.transform.localScale = new Vector3(0.09f, 0.04f, 0.04f); }
            Bow(h, new Vector3(side * w * 0.38f, -0.1f, -0.17f), 0.15f, rib);
            Bow(h, new Vector3(-side * w * 0.3f, 0.78f, -0.17f), 0.08f, rib);
            for (int i = 0; i < 4; i++) { var ring = Sp(h, new Vector3(-w * 0.4f + i * w * 0.27f, 1.28f, -0.02f), 0.025f, gold); ring.transform.localScale = new Vector3(0.05f, 0.07f, 0.03f); }
        }
        // visillo transparente con lacitos (se ve cuando se abren las cortinas)
        var sh = Pal.Glass(new Color(1f, 0.93f, 0.97f, 0.22f));
        for (int s = -1; s <= 1; s += 2)
        {
            var pan = G(T, "visillo", new Vector3(s * 0.43f, 1.6f, 2.99f));
            Bx(pan, Vector3.zero, new Vector3(0.88f, 2.3f, 0.006f), sh);
            for (int r = 0; r < 6; r++) for (int cc = 0; cc < 2; cc++) Bow(pan, new Vector3((cc - 0.5f) * 0.4f + (r % 2) * 0.06f, 1.0f - r * 0.4f, -0.008f), 0.06f, rib);
            for (int k = 0; k < 9; k++) Sp(pan, new Vector3(-0.42f + k * 0.105f, -1.15f, -0.006f), 0.022f, white);
        }
        // anillas y mensaje en el riel
        U.Lamp(T, new Vector3(0, 2.0f, 2.0f), Pal.H("#FFC0DC"), 0.5f, 3.5f);
    }

    // ═════════════════════════ CAMA ═════════════════════════
    static Transform Typewriter(Transform p, Vector3 pos, float yaw)
    {
        var g = G(p, "maquina_de_escribir", pos, new Vector3(0, yaw, 0)); var body = M("#8FC9BF", 0.6f); var key = M("#FFF6EA", 0.5f); var dark = M("#2A2236", 0.5f);
        Soft(g, new Vector3(0, 0.06f, 0), new Vector3(0.30f, 0.11f, 0.27f), body, 0.45f, 0.12f);
        Soft(g, new Vector3(0, 0.12f, 0.09f), new Vector3(0.28f, 0.09f, 0.1f), body, 0.4f, 0.1f);
        var pl = Cy(g, new Vector3(0, 0.185f, 0.07f), 0.022f, 0.34f, dark); pl.transform.localRotation = Quaternion.Euler(0, 0, 90);
        foreach (int sx in new[] { -1, 1 }) Sp(g, new Vector3(sx * 0.18f, 0.185f, 0.07f), 0.018f, M("#E8C46A", 0.8f));
        var paper = Bx(g, new Vector3(0, 0.27f, 0.10f), new Vector3(0.2f, 0.2f, 0.004f), M("#FFF8F0", 0.15f)); paper.transform.localRotation = Quaternion.Euler(-8, 0, 0);
        var wr = Decal(g, new Vector3(0, 0.27f, 0.096f), new Vector2(0.17f, 0.17f), PuzzleArt.Note(2), Quaternion.Euler(-8, 0, 0));
        for (int r = 0; r < 3; r++) for (int k = 0; k < 9; k++) { var kk = Cy(g, new Vector3((k - 4) * 0.027f + r * 0.008f, 0.118f + r * 0.012f, -0.1f + r * 0.035f), 0.0105f, 0.009f, key); kk.transform.localRotation = Quaternion.Euler(-10, 0, 0); }
        Bx(g, new Vector3(0, 0.12f, -0.115f), new Vector3(0.18f, 0.008f, 0.02f), key);
        return g;
    }

    static Transform Book(Transform p, Vector3 pos, float yaw, Vector3 sz, string hex, string title, float tilt = 0f, string foil = "#FFF1B8", string sub = null)
    {
        var g = G(p, "libro", pos, new Vector3(tilt, yaw, 0)); var cov = M(hex, 0.5f); var pg = M("#F6EEDD", 0.15f);
        float w = sz.x, t = sz.y, d = sz.z;
        Bx(g, new Vector3(0, 0.003f, 0), new Vector3(w, 0.006f, d), cov);
        Bx(g, new Vector3(0, t - 0.003f, 0), new Vector3(w, 0.006f, d), cov);
        Bx(g, new Vector3(-w * 0.5f + 0.004f, t * 0.5f, 0), new Vector3(0.008f, t, d), cov);
        Bx(g, new Vector3(0.004f, t * 0.5f, 0), new Vector3(w - 0.016f, t - 0.012f, d - 0.008f), pg);
        if (!string.IsNullOrEmpty(title)) Txt(g, title, new Vector3(0.003f, t + 0.001f, d * 0.12f), Mathf.Min(0.03f, w * 0.17f), Pal.H(foil), Up());
        if (!string.IsNullOrEmpty(sub)) Txt(g, sub, new Vector3(0.003f, t + 0.001f, -d * 0.22f), Mathf.Min(0.016f, w * 0.09f), Pal.H(foil), Up());
        return g;
    }

    static void Bed()
    {
        // almohadas lavanda (las blancas ya existen: se re-tiñen en BedroomBuilder)
        var p1 = B.Tinted(YSPSSoft.Pillow(T, new Vector3(-2.72f, 0.9f, 0.5f), 0.46f, 0.72f, null), "#F7BFD1", "#FFDDE8").transform; p1.localRotation = Quaternion.Euler(0, 20, 6);
        B.AddProp(p1, new Vector3(-2.72f, 0.9f, 0.5f), new Vector3(0, -4, 6));
        var p2 = B.Tinted(YSPSSoft.Pillow(T, new Vector3(-0.95f, 0.1f, 2.05f), 0.46f, 0.72f, null), "#F7BFD1", "#FFDDE8").transform; p2.localRotation = Quaternion.Euler(4, 48, 0);
        B.AddProp(p2, new Vector3(-2.72f, 0.9f, 1.4f), new Vector3(0, 3, 6));
        var p3 = B.Tinted(YSPSSoft.Pillow(T, new Vector3(-1.85f, 0.9f, 1.95f), 0.4f, 0.6f, null), "#FFF0F4", "#FFFFFF").transform; p3.localRotation = Quaternion.Euler(10, 70, 12);
        B.AddProp(p3, new Vector3(-2.65f, 0.93f, 0.95f), new Vector3(0, 0, 10));

        // banco al pie de la cama
        var bench = G(T, "banco", new Vector3(-0.95f, 0, 0.9f)); var velv = M("#F2A6C4", 0.55f); var leg = M("#E8C46A", 0.8f);
        Soft(bench, new Vector3(0, 0.4f, 0), new Vector3(0.42f, 0.1f, 1.05f), velv, 0.5f, 0.35f);
        foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) Cy(bench, new Vector3(sx * 0.17f, 0.17f, sz * 0.45f), 0.018f, 0.34f, leg);
        for (int k = 0; k < 4; k++) foreach (int sz in new[] { -1, 1 }) Sp(bench, new Vector3(-0.17f + k * 0.113f, 0.43f, sz * 0.5f), 0.012f, leg);

        // máquina de escribir y libro "photo club" sobre la cama → en el banco
        var tw = Typewriter(T, new Vector3(-1.95f, 0.9f, 1.35f), 25f); B.AddProp(tw, new Vector3(-0.95f, 0.45f, 0.78f), new Vector3(0, 90, 0));
        var pc = Book(T, new Vector3(-2.4f, 0.87f, 1.78f), -35f, new Vector3(0.2f, 0.03f, 0.27f), "#E58FB2", "PHOTO CLUB", 0f, "#FFF6C8", "club de fotografía"); B.AddProp(pc, new Vector3(-0.95f, 0.46f, 1.28f), new Vector3(0, 90, 0));
        // lazo de pelo en el poste
        // calendario sobre la cama
        var cal = G(T, "calendario", new Vector3(-3.52f, 1.5f, -0.75f), new Vector3(0, -90, 0));
        Bx(cal, new Vector3(0, 0, 0.008f), new Vector3(0.32f, 0.42f, 0.01f), M("#FFF8F2", 0.2f)); Decal(cal, Vector3.zero, new Vector2(0.3f, 0.38f), CalendarTex(), Quaternion.identity);
        Txt(cal, "noviembre", new Vector3(0, 0.145f, -0.002f), 0.03f, Pal.H("#FFFFFF"), Quaternion.identity);
        Sp(cal, new Vector3(0, 0.22f, 0), 0.012f, M("#C45C8C"));
    }

    // ═════════════════════════ ESCRITORIO ═════════════════════════
    static Transform CRT(Transform p, Vector3 pos)
    {
        var g = G(p, "monitor", pos, new Vector3(0, 90, 0)); var shell = M("#F6B8CF", 0.8f); var cream = M("#FFF1F5", 0.5f);
        Cy(g, new Vector3(0, 0.02f, 0.05f), 0.1f, 0.03f, cream);
        Soft(g, new Vector3(0, 0.225f, 0.05f), new Vector3(0.40f, 0.36f, 0.36f), shell, 0.45f, 0.25f);
        Soft(g, new Vector3(0, 0.2f, 0.25f), new Vector3(0.26f, 0.25f, 0.22f), shell, 0.5f, 0.2f);
        Bx(g, new Vector3(0, 0.235f, -0.1305f), new Vector3(0.335f, 0.275f, 0.006f), M("#2A2236", 0.35f));
        Decal(g, new Vector3(0, 0.235f, -0.1345f), new Vector2(0.295f, 0.225f), ScreenTex(), Quaternion.identity);
        Txt(g, "welcome to\nmy desktop", new Vector3(0, 0.255f, -0.136f), 0.034f, Pal.H("#5B3A9A"), Quaternion.identity);
        Bx(g, new Vector3(0.12f, 0.07f, -0.131f), new Vector3(0.06f, 0.012f, 0.004f), M("#2A2236", 0.3f)); Sp(g, new Vector3(0.15f, 0.07f, -0.132f), 0.006f, Pal.Glow(Pal.H("#B7FFD0"), 2f));
        var gl = U.Lamp(g, new Vector3(0, 0.23f, -0.35f), Pal.H("#C9A0FF"), 0.55f, 1.6f);
        return g;
    }
    static Transform Keyboard(Transform p, Vector3 pos, float yaw)
    {
        var g = G(p, "teclado", pos, new Vector3(0, yaw, 0));
        Bx(g, new Vector3(0, 0.008f, 0), new Vector3(0.37f, 0.016f, 0.13f), M("#F2E9F5", 0.5f)); Decal(g, new Vector3(0, 0.0165f, 0), new Vector2(0.35f, 0.115f), KeysTex(), Up());
        return g;
    }
    static void LavaLamp(Transform p, Vector3 pos)
    {
        var g = G(p, "lampara_de_lava", pos); var metal = M("#D9B45A", 0.8f);
        YSPSProps.Turn(g, "lava_base", new[] { new Vector2(0.001f, 0f), new Vector2(0.05f, 0f), new Vector2(0.046f, 0.02f), new Vector2(0.03f, 0.08f), new Vector2(0.022f, 0.1f) }, metal, Vector3.zero);
        YSPSProps.Turn(g, "lava_vidrio", new[] { new Vector2(0.022f, 0.1f), new Vector2(0.034f, 0.18f), new Vector2(0.03f, 0.27f), new Vector2(0.014f, 0.34f) }, Pal.Glass(new Color(1f, 0.55f, 0.82f, 0.5f)), Vector3.zero);
        YSPSProps.Turn(g, "lava_tapa", new[] { new Vector2(0.014f, 0.34f), new Vector2(0.018f, 0.355f), new Vector2(0.008f, 0.39f), new Vector2(0.001f, 0.395f) }, metal, Vector3.zero);
        var glow = Pal.Glow(Pal.H("#FF6FB5"), 2.2f);
        float[] ys = { 0.14f, 0.2f, 0.26f, 0.17f }; float[] rs = { 0.017f, 0.013f, 0.011f, 0.009f };
        for (int i = 0; i < 4; i++) Sp(g, new Vector3((i % 2 - 0.5f) * 0.014f, ys[i], (i % 3 - 1) * 0.006f), rs[i], glow);
        U.Lamp(g, new Vector3(0, 0.2f, 0), Pal.H("#FF7FC0"), 0.7f, 1.8f);
    }
    static void Gooseneck(Transform p, Vector3 pos)
    {
        var g = G(p, "flexo", pos); var metal = M("#C9A74B", 0.8f); var shade = M("#F4A6C8", 0.6f);
        Cy(g, new Vector3(0, 0.01f, 0), 0.06f, 0.02f, metal);
        Vector3 prev = new Vector3(0, 0.02f, 0);
        for (int i = 1; i <= 10; i++)
        {
            float t = i / 10f; Vector3 q = new Vector3(-Mathf.Sin(t * 2.3f) * 0.16f, 0.02f + Mathf.Sin(t * Mathf.PI * 0.78f) * 0.34f, 0);
            Seg(g, prev, q, 0.0065f, metal); Sp(g, q, 0.0075f, metal); prev = q;
        }
        var head = G(g, "cabeza", prev, new Vector3(0, 0, 70)); var hood = Cy(head, new Vector3(0, -0.03f, 0), 0.045f, 0.07f, shade); hood.transform.localScale = new Vector3(0.1f, 0.035f, 0.1f);
        Sp(head, new Vector3(0, -0.075f, 0), 0.016f, Pal.Glow(Pal.H("#FFE0B0"), 2.6f));
        U.Lamp(g, prev + new Vector3(-0.04f, -0.08f, 0), Pal.H("#FFD9A8"), 0.75f, 1.6f);
    }
    static void PenCup(Transform p, Vector3 pos)
    {
        var g = G(p, "portalapices", pos);
        YSPSProps.Turn(g, "cup_morado", new[] { new Vector2(0.001f, 0f), new Vector2(0.04f, 0f), new Vector2(0.046f, 0.1f), new Vector2(0.043f, 0.104f), new Vector2(0.038f, 0.1f), new Vector2(0.001f, 0.008f) }, M("#9B7BD0", 0.7f), Vector3.zero);
        Decal(g, new Vector3(-0.0475f, 0.055f, 0), new Vector2(0.06f, 0.06f), StarTex(C("#FFD76A"), Color.white), Quaternion.Euler(0, 90, 0));
        Color[] cs = { Pal.PinkHot, Pal.Lav, Pal.Gold, Pal.Navy, Pal.H("#B7FFD0") };
        for (int k = 0; k < 5; k++) { var pen = Cy(g, new Vector3((k - 2) * 0.012f, 0.14f, ((k * 5) % 3 - 1) * 0.01f), 0.0045f, 0.17f, Pal.Lit(cs[k], 0.5f)); pen.transform.localRotation = Quaternion.Euler(((k * 7) % 5 - 2) * 4, 0, (k - 2) * 6); }
        var sp = G(g, "pluma_estrella", new Vector3(0.012f, 0.235f, 0.005f), new Vector3(0, 90, 0)); Decal(sp, Vector3.zero, new Vector2(0.05f, 0.05f), StarTex(C("#FF8FC6"), Color.white), Quaternion.identity);
    }
    static void Notebook(Transform p, Vector3 pos, float yaw)
    {
        var g = G(p, "cuaderno", pos, new Vector3(0, yaw, 0));
        Soft(g, new Vector3(0, 0.012f, 0), new Vector3(0.2f, 0.024f, 0.28f), M("#F29BBE", 0.5f), 0.25f, 0.05f);
        for (int i = 0; i < 9; i++) Cy(g, new Vector3(-0.1f, 0.016f, -0.12f + i * 0.03f), 0.006f, 0.034f, M("#CFCFD8", 0.8f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        Decal(g, new Vector3(0.01f, 0.0252f, 0), new Vector2(0.15f, 0.2f), StickyTex(C("#FFF3C8"), 31), Up());
        Decal(g, new Vector3(0.05f, 0.026f, -0.09f), new Vector2(0.05f, 0.05f), StarTex(C("#B79AFF"), Color.white), Up(20));
    }
    static Transform Phone(Transform p, Vector3 pos, float yaw)
    {
        var g = G(p, "telefono", pos, new Vector3(0, yaw, 0));
        Soft(g, new Vector3(0, 0.007f, 0), new Vector3(0.072f, 0.014f, 0.15f), M("#C9B3F0", 0.7f), 0.5f, 0.05f);
        Decal(g, new Vector3(0, 0.0145f, 0), new Vector2(0.062f, 0.138f), PhoneTex(), Up());
        Sp(g, new Vector3(-0.022f, 0.011f, 0.055f), 0.012f, M("#2A2236", 0.8f));
        return g;
    }
    static void Bracelet(Transform p, Vector3 pos)
    {
        var g = G(p, "pulsera", pos); Color[] cs = { Pal.PinkHot, Color.white, Pal.Gold, Pal.Lav };
        for (int i = 0; i < 16; i++) { float a = i / 16f * Mathf.PI * 2f; Sp(g, new Vector3(Mathf.Cos(a) * 0.034f, 0.007f, Mathf.Sin(a) * 0.034f), 0.0072f, Pal.Lit(cs[i % 4], 0.7f)); }
    }

    static void Desk()
    {
        var cream = M("#F2E9F5", 0.5f);
        // el escritorio ya tiene diario (3.05, .82, 1.3), notas y carta; aquí va todo lo demás
        Gooseneck(T, new Vector3(3.42f, 0.79f, 0.7f));
        Notebook(T, new Vector3(2.78f, 0.79f, 0.8f), 14f);
        LavaLamp(T, new Vector3(3.42f, 0.79f, 1.02f));
        PenCup(T, new Vector3(3.42f, 0.79f, 1.6f));
        CRT(T, new Vector3(3.26f, 0.79f, 2.05f));
        Keyboard(T, new Vector3(2.88f, 0.79f, 2.05f), 90f);
        // ratón y cables
        var mouse = G(T, "raton", new Vector3(2.9f, 0.79f, 1.76f), new Vector3(0, 8, 0)); Soft(mouse, new Vector3(0, 0.012f, 0), new Vector3(0.05f, 0.024f, 0.08f), M("#F5C6DC", 0.7f), 0.8f, 0.5f);
        var cab = M("#D9D2E6", 0.4f);
        Seg(T, new Vector3(2.9f, 0.797f, 1.72f), new Vector3(3.0f, 0.797f, 1.7f), 0.0025f, cab); Seg(T, new Vector3(3.0f, 0.797f, 1.7f), new Vector3(3.14f, 0.797f, 1.85f), 0.0025f, cab);
        Seg(T, new Vector3(2.88f, 0.797f, 2.23f), new Vector3(3.0f, 0.797f, 2.3f), 0.0025f, cab); Seg(T, new Vector3(3.0f, 0.797f, 2.3f), new Vector3(3.1f, 0.797f, 2.22f), 0.0025f, cab);
        B.extraNotes.Add((Phone(T, new Vector3(2.8f, 0.79f, 2.42f), -20f), "begged", "Leer mensaje del teléfono"));
        Bracelet(T, new Vector3(3.06f, 0.795f, 2.44f));
        // cartel pequeño con frase
        var sign = G(T, "cartel", new Vector3(3.42f, 0.79f, 2.44f), new Vector3(0, 90, 0));
        Bx(sign, new Vector3(0, 0.055f, 0), new Vector3(0.17f, 0.11f, 0.012f), M("#E8C9A6", 0.4f)); Bx(sign, new Vector3(0, 0.055f, -0.007f), new Vector3(0.155f, 0.095f, 0.003f), M("#FFF8F2", 0.2f));
        Txt(sign, "be soft.\nbe brave.", new Vector3(0, 0.056f, -0.0095f), 0.024f, Pal.H("#C2306E"), Quaternion.identity);
        // tira de fotomatón en la pared
        var strip = G(T, "fotomaton", new Vector3(3.537f, 1.32f, 2.42f), new Vector3(0, 90, 0)); Decal(strip, Vector3.zero, new Vector2(0.11f, 0.42f), BoothStrip(), Quaternion.identity);

        // silla acrílica morada con cojín peludo
        var ch = B.chair; var acr = Pal.Glass(new Color(0.62f, 0.4f, 0.95f, 0.6f)); var cush = M("#F4ECFB", 0.15f);
        Bx(ch, new Vector3(0, 0.44f, 0), new Vector3(0.5f, 0.035f, 0.5f), acr);
        var back = Bx(ch, new Vector3(-0.22f, 0.76f, 0), new Vector3(0.04f, 0.5f, 0.46f), acr); back.transform.localRotation = Quaternion.Euler(0, 0, -8);
        foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) Cy(ch, new Vector3(sx * 0.2f, 0.21f, sz * 0.2f), 0.016f, 0.42f, acr);
        Seg(ch, new Vector3(-0.2f, 0.4f, -0.2f), new Vector3(0.2f, 0.4f, 0.2f), 0.008f, acr); Seg(ch, new Vector3(-0.2f, 0.4f, 0.2f), new Vector3(0.2f, 0.4f, -0.2f), 0.008f, acr);
        var cs = Soft(ch, new Vector3(0, 0.485f, 0), new Vector3(0.46f, 0.07f, 0.46f), cush, 0.7f, 0.7f);
        for (int i = 0; i < 40; i++) { var f = Sp(ch, new Vector3(Rn(-0.2f, 0.2f), 0.515f + Rn(0, 0.02f), Rn(-0.2f, 0.2f)), 0.02f, cush); f.transform.localScale = Vector3.one * 0.05f; }
        // sudadera sobre el respaldo (se guarda en el armario)
        var hood = G(T, "sudadera", new Vector3(1.83f, 0.84f, 1.55f)); Soft(hood, Vector3.zero, new Vector3(0.12f, 0.5f, 0.52f), M("#B7A6C9", 0.1f), 0.6f, 0.4f);
        Soft(hood, new Vector3(0.03f, -0.26f, 0.12f), new Vector3(0.1f, 0.22f, 0.12f), M("#B7A6C9", 0.1f), 0.6f, 0.4f);
        B.AddProp(hood, new Vector3(-3.0f, 0.5f, -2.2f), Vector3.zero, Vector3.zero);
        // papelera con bolas de papel
        var bin = G(T, "papelera", new Vector3(2.3f, 0, 0.62f));
        YSPSProps.Turn(bin, "papelera_rosa", new[] { new Vector2(0.001f, 0f), new Vector2(0.1f, 0f), new Vector2(0.13f, 0.28f), new Vector2(0.125f, 0.285f), new Vector2(0.095f, 0.01f) }, Pal.Glass(new Color(1f, 0.6f, 0.8f, 0.7f)), Vector3.zero);
        for (int i = 0; i < 6; i++)
        {
            var ball = Sp(T, new Vector3(Rn(1.5f, 2.2f), 0.045f, Rn(-0.3f, 0.5f)), 0.045f, M("#FFF8F0", 0.1f)); ball.transform.localScale = new Vector3(0.09f, 0.085f, 0.095f);
            B.AddProp(ball.transform, new Vector3(2.3f, 0.2f, 0.62f), Vector3.zero, Vector3.zero);
        }
    }

    // ═════════════════════════ TOCADOR + ESPEJO ═════════════════════════
    static void Vanity()
    {
        // panel morado con estrellas y ojos
        var pan = B.Tinted(U.Box(T, new Vector3(1.6f, 1.5f, -3.047f), new Vector3(2.5f, 2.9f, 0.006f), null, false), "#7C58A8", "#C9A6EC", false, 0.3f);
        var decals = new (float x, float y, float s, int k, float roll)[] { (0.6f, 2.55f, 0.24f, 0, 12), (2.62f, 2.6f, 0.17f, 4, -10), (0.58f, 1.05f, 0.18f, 7, 8), (2.66f, 0.95f, 0.2f, 0, -14), (2.5f, 1.95f, 0.13f, 1, 6), (0.7f, 1.9f, 0.14f, 4, -8), (1.1f, 2.7f, 0.1f, 7, 20), (2.2f, 2.72f, 0.1f, 0, 0) };
        foreach (var d in decals) Decal(T, new Vector3(d.x, d.y, -3.04f), new Vector2(d.s, d.s), Sticker(d.k), Back(d.roll));
        Decal(T, new Vector3(0.68f, 1.5f, -3.04f), new Vector2(0.3f, 0.17f), EyeTex(C("#8E4FD6")), Back(8)); Decal(T, new Vector3(2.58f, 1.4f, -3.04f), new Vector2(0.26f, 0.146f), EyeTex(C("#FF5FB8")), Back(-6));

        // marco rectangular con bombillas
        var fr = M("#FBEAF2", 0.7f); float mx = 1.6f, my = 1.5f, z = -3.016f;
        Bx(T, new Vector3(mx - 0.475f, my, z), new Vector3(0.09f, 1.54f, 0.04f), fr); Bx(T, new Vector3(mx + 0.475f, my, z), new Vector3(0.09f, 1.54f, 0.04f), fr);
        Bx(T, new Vector3(mx, my + 0.725f, z), new Vector3(1.04f, 0.09f, 0.04f), fr); Bx(T, new Vector3(mx, my - 0.725f, z), new Vector3(1.04f, 0.09f, 0.04f), fr);
        var bulb = Pal.Glow(Pal.H("#FFF0CE"), 3.2f);
        for (int i = 0; i < 8; i++) { float y = my - 0.72f + i * 0.205f; Sp(T, new Vector3(mx - 0.475f, y, z + 0.03f), 0.026f, bulb); Sp(T, new Vector3(mx + 0.475f, y, z + 0.03f), 0.026f, bulb); }
        for (int i = 1; i < 5; i++) { float x = mx - 0.475f + i * 0.19f; Sp(T, new Vector3(x, my + 0.725f, z + 0.03f), 0.026f, bulb); Sp(T, new Vector3(x, my - 0.725f, z + 0.03f), 0.026f, bulb); }
        U.Lamp(T, new Vector3(mx, 1.9f, -2.45f), Pal.H("#FFE3C4"), 0.9f, 3.6f);
        var lip = G(T, "labial", new Vector3(1.38f, 0.79f, -2.62f), new Vector3(0, 0, 90)); Cy(lip, new Vector3(0, 0.03f, 0), 0.009f, 0.06f, M("#E8C46A", 0.85f)); Cy(lip, new Vector3(0, 0.07f, 0), 0.0075f, 0.03f, M("#E0245E", 0.5f));
        // gomas del pelo, pinzas
        for (int i = 0; i < 10; i++) { float a = i / 10f * Mathf.PI * 2f; Sp(T, new Vector3(1.05f + Mathf.Cos(a) * 0.035f, 0.795f, -2.6f + Mathf.Sin(a) * 0.035f), 0.011f, M("#B79AFF", 0.2f)); }
        for (int i = 0; i < 3; i++) { var cl = Bx(T, new Vector3(2.0f + i * 0.045f, 0.792f, -2.58f), new Vector3(0.012f, 0.006f, 0.05f), M(i % 2 == 0 ? "#FF8FC6" : "#FFD76A", 0.7f)); cl.transform.localRotation = Quaternion.Euler(0, 20 * i, 0); }

        // silla de director (se aleja y se tuerce cuando todo está tirado)
        var dc = G(T, "silla_director", new Vector3(1.2f, 0, -1.7f), new Vector3(0, 28, 0)); var wood = M("#6B4A3A", 0.5f); var canvas = M("#F59BC0", 0.15f);
        foreach (int s in new[] { -1, 1 }) { Seg(dc, new Vector3(s * 0.23f, 0, -0.2f), new Vector3(s * 0.23f, 0.46f, 0.2f), 0.012f, wood); Seg(dc, new Vector3(s * 0.23f, 0, 0.2f), new Vector3(s * 0.23f, 0.46f, -0.2f), 0.012f, wood); Seg(dc, new Vector3(s * 0.23f, 0.46f, -0.22f), new Vector3(s * 0.23f, 0.46f, 0.22f), 0.014f, wood); Seg(dc, new Vector3(s * 0.23f, 0.46f, 0.2f), new Vector3(s * 0.23f, 0.86f, 0.2f), 0.014f, wood); Seg(dc, new Vector3(s * 0.23f, 0.7f, 0.2f), new Vector3(s * 0.26f, 0.7f, -0.1f), 0.012f, wood); }
        Bx(dc, new Vector3(0, 0.475f, 0), new Vector3(0.44f, 0.012f, 0.4f), canvas); Bx(dc, new Vector3(0, 0.78f, 0.205f), new Vector3(0.44f, 0.15f, 0.012f), canvas);
        Txt(dc, "ARI", new Vector3(0, 0.78f, 0.213f), 0.065f, Pal.H("#FFFFFF"), Quaternion.Euler(0, 180, 0));
        B.AddProp(dc, new Vector3(1.6f, 0, -2.3f), new Vector3(0, 0, 0));

        // mesita auxiliar: pasteles, latas y flores
        var tb = G(T, "mesita", new Vector3(0.55f, 0, -2.62f)); var pe = M("#FBEAF2", 0.6f);
        Cy(tb, new Vector3(0, 0.55f, 0), 0.24f, 0.03f, pe); Cy(tb, new Vector3(0, 0.27f, 0), 0.035f, 0.54f, M("#E8C46A", 0.8f)); Cy(tb, new Vector3(0, 0.01f, 0), 0.16f, 0.02f, M("#E8C46A", 0.8f));
        for (int k = 0; k < 2; k++)
        {
            var cake = G(tb, "pastel", new Vector3(-0.1f + k * 0.12f, 0.565f, 0.06f));
            Cy(cake, new Vector3(0, 0.02f, 0), 0.052f, 0.04f, M(k == 0 ? "#FFE3EE" : "#E8D8FF", 0.3f)); Cy(cake, new Vector3(0, 0.045f, 0), 0.054f, 0.012f, M(k == 0 ? "#F26B95" : "#9B7BD0", 0.35f)); Sp(cake, new Vector3(0, 0.07f, 0), 0.013f, M("#D8143E", 0.8f));
        }
        for (int k = 0; k < 2; k++) { var can = G(tb, "lata", new Vector3(0.1f + k * 0.07f, 0.565f, -0.06f)); Cy(can, new Vector3(0, 0.055f, 0), 0.03f, 0.11f, M(k == 0 ? "#F5A8CB" : "#C9B3F0", 0.9f)); Cy(can, new Vector3(0, 0.112f, 0), 0.028f, 0.004f, M("#E6E6EE", 0.9f)); Txt(can, "soda", new Vector3(0, 0.06f, -0.031f), 0.018f, Color.white, Quaternion.identity); }
        YSPSProps.FlowerVase(tb, new Vector3(-0.08f, 0.565f, -0.1f), 6, 0.2f, 44);
        // nota "jealousy, jealousy" bajo las flores
        var jn = U.Quad(T, new Vector3(0.55f, 0.58f, -2.54f), new Vector2(0.11f, 0.11f), Pal.Sprite(StickyTex(C("#FFE08A"), 12)), Up(15)); B.extraNotes.Add((jn.transform, "jealousy", "Leer nota pegada"));
    }

    // ═════════════════════════ PARED ROSA CON COLLAGE ═════════════════════════
    static void WallCollage()
    {
        float z = -3.04f;
        // vinilos, con una funda detrás
        Decal(T, new Vector3(-0.55f, 1.55f, z - 0.002f), new Vector2(0.4f, 0.4f), PaperSleeve(), Back(-6));
        Decal(T, new Vector3(-0.3f, 1.62f, z), new Vector2(0.36f, 0.36f), VinylTex(C("#FF5FB8")), Back());
        Decal(T, new Vector3(-1.15f, 1.3f, z + 0.002f), new Vector2(0.3f, 0.3f), VinylTex(C("#9B7BD0")), Back());
        Decal(T, new Vector3(0.18f, 1.2f, z + 0.002f), new Vector2(0.28f, 0.28f), VinylTex(C("#FFD76A")), Back());
        // guitarra pixelada enmarcada
        Bx(T, new Vector3(-1.85f, 1.65f, z + 0.012f), new Vector3(0.34f, 0.34f, 0.018f), M("#FFFFFF", 0.4f)); Decal(T, new Vector3(-1.85f, 1.65f, z + 0.004f), new Vector2(0.28f, 0.28f), PixelGuitar(), Back());
        // post-its (uno de ellos es una nota que se puede leer)
        string[] sc = { "#FF9BC8", "#FFE08A", "#B7FFD0", "#C9B3F0", "#FFB6A0", "#9DE3FF", "#FFE08A", "#FF9BC8" };
        Vector3[] sp = { new Vector3(-2.3f, 1.75f, 0), new Vector3(-2.1f, 1.3f, 0), new Vector3(-0.75f, 2.0f, 0), new Vector3(-1.5f, 1.0f, 0), new Vector3(0.35f, 1.75f, 0), new Vector3(-2.45f, 1.1f, 0), new Vector3(0.05f, 1.0f, 0), new Vector3(-0.2f, 1.2f, 0) };
        for (int i = 0; i < sp.Length; i++)
        {
            var q = U.Quad(T, new Vector3(sp[i].x, sp[i].y, z + 0.005f), new Vector2(0.11f + (i % 2) * 0.02f, 0.11f + (i % 2) * 0.02f), Pal.Sprite(StickyTex(C(sc[i]), 40 + i)), Back(Rn(-14, 14)));
            if (i == 2) B.extraNotes.Add((q.transform, "brutal", "Leer nota de la pared"));
            if (i == 4) B.extraNotes.Add((q.transform, "wrong", "Leer nota de la pared"));
        }
        // estrellas de fieltro y corazones
        for (int i = 0; i < 9; i++) Decal(T, new Vector3(Rn(-2.5f, 0.4f), Rn(0.95f, 2.1f), z + 0.003f), new Vector2(0.1f, 0.1f), Sticker(i * 3 + 1), Back(Rn(-25, 25)));
    }
    static Texture2D sleeve;
    static Texture2D PaperSleeve() { if (sleeve == null) { var t = new Tex(64, 64, C("#E8D8FF")); t.Rect(4, 4, 60, 60, C("#C9B3F0")); t.Disc(32, 34, 14, C("#FFE0EE"), 1.4f); sleeve = t.Noise(0.03f, 2).Make(); } return sleeve; }

    // ═════════════════════════ GUIRNALDAS DE POLAROIDS CON ESTRELLAS ═════════════════════════
    static void Garland(Vector3 a, Vector3 b, float sag, int n, Quaternion face, int photoOffset)
    {
        var cord = M("#F7E3C8", 0.2f); Vector3 prev = a;
        for (int i = 1; i <= 24; i++) { float t = i / 24f; Vector3 q = Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * sag; Seg(T, prev, q, 0.0035f, cord); prev = q; }
        for (int i = 0; i < n; i++)
        {
            float t = (i + 0.7f) / (n + 0.4f); Vector3 q = Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * sag; float roll = Rn(-8, 8);
            if (i % 2 == 0) { var g = G(T, "polaroid", q + Vector3.down * 0.11f); g.localRotation = face * Quaternion.Euler(0, 0, roll); Decal(g, Vector3.zero, new Vector2(0.17f, 0.21f), YSPSPhotos.Get(photoOffset + i), Quaternion.identity); Bx(g, new Vector3(0, 0.115f, 0.004f), new Vector3(0.012f, 0.03f, 0.006f), M("#E8C9A6", 0.3f)); }
            else { var g = G(T, "estrella", q + Vector3.down * 0.07f); g.localRotation = face * Quaternion.Euler(0, 0, roll); Decal(g, Vector3.zero, new Vector2(0.14f, 0.14f), Sticker(i * 5 + photoOffset), Quaternion.identity); }
        }
    }
    static void Garlands()
    {
        Garland(new Vector3(-2.5f, 2.88f, -3.03f), new Vector3(0.45f, 2.88f, -3.03f), 0.16f, 9, Quaternion.Euler(0, 180, 0), 0);
        Garland(new Vector3(-3.52f, 2.88f, -0.1f), new Vector3(-3.52f, 2.88f, 2.3f), 0.18f, 8, Quaternion.Euler(0, -90, 0), 3);
    }

    // ═════════════════════════ CUADROS REALISTAS ═════════════════════════
    static void Frame(Vector3 pos, float w, float h, Texture2D tex, int side, string frameHex, bool light)
    {
        var rot = side == 0 ? Quaternion.identity : (side == 1 ? Quaternion.Euler(0, 90, 0) : (side == 2 ? Quaternion.Euler(0, -90, 0) : Quaternion.Euler(0, 180, 0)));
        var g = G(T, "cuadro", pos); g.localRotation = rot; var fm = M(frameHex, 0.55f); float bw = 0.045f, d = 0.03f;
        Bx(g, new Vector3(0, h * 0.5f + bw * 0.5f, d * 0.5f), new Vector3(w + bw * 2, bw, d), fm); Bx(g, new Vector3(0, -h * 0.5f - bw * 0.5f, d * 0.5f), new Vector3(w + bw * 2, bw, d), fm);
        Bx(g, new Vector3(-w * 0.5f - bw * 0.5f, 0, d * 0.5f), new Vector3(bw, h, d), fm); Bx(g, new Vector3(w * 0.5f + bw * 0.5f, 0, d * 0.5f), new Vector3(bw, h, d), fm);
        Bx(g, new Vector3(0, 0, d * 0.8f), new Vector3(w + 0.012f, h + 0.012f, 0.004f), M("#FFF8F0", 0.1f));
        Decal(g, new Vector3(0, 0, d * 0.5f - 0.002f), new Vector2(w * 0.8f, h * 0.8f), tex, Quaternion.identity);
        Bx(g, new Vector3(0, 0, 0.004f), new Vector3(w + 0.01f, h + 0.01f, 0.003f), Pal.Glass(new Color(0.9f, 0.95f, 1f, 0.07f)));
        Sp(g, new Vector3(0, h * 0.5f + bw + 0.05f, 0.006f), 0.007f, M("#C9A74B", 0.8f));
        if (light) { Bx(g, new Vector3(0, h * 0.5f + bw + 0.09f, -0.04f), new Vector3(w * 0.5f, 0.018f, 0.045f), M("#C9A74B", 0.85f)); Bx(g, new Vector3(0, h * 0.5f + bw + 0.05f, -0.01f), new Vector3(0.01f, 0.07f, 0.04f), M("#C9A74B", 0.85f)); Bx(g, new Vector3(0, h * 0.5f + bw + 0.08f, -0.04f), new Vector3(w * 0.42f, 0.006f, 0.03f), Pal.Glow(Pal.H("#FFE6BC"), 2.4f)); }
    }
    static void Frames()
    {
        Frame(new Vector3(2.3f, 1.95f, 3.02f), 0.38f, 0.5f, PaintingMoon(), 0, "#E8C46A", true);
        Frame(new Vector3(2.9f, 1.78f, 3.02f), 0.3f, 0.4f, PaintingFlowers(), 0, "#6B4A3A", false);
        Frame(new Vector3(3.15f, 1.75f, -3.02f), 0.26f, 0.34f, PaintingFlowers(), 3, "#FBEAF2", false);
    }
}
