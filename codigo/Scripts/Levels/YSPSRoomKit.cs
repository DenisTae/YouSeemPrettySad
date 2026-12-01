using System.Collections.Generic;
using UnityEngine;

// ═════════════════════════ Piezas animadas del kit rosa ═════════════════════════
/// <summary>Manecillas que siguen la hora real del sistema.</summary>
public class KitClock : MonoBehaviour
{
    public Transform hour, minute, second;
    void Update()
    {
        var n = System.DateTime.Now; float s = n.Second + n.Millisecond / 1000f, m = n.Minute + s / 60f, h = (n.Hour % 12) + m / 60f;
        if (second) second.localRotation = Quaternion.Euler(0, 0, -s * 6f);
        if (minute) minute.localRotation = Quaternion.Euler(0, 0, -m * 6f);
        if (hour) hour.localRotation = Quaternion.Euler(0, 0, -h * 30f);
    }
}

/// <summary>La portada del diario se esconde cuando empiezan a pasar las páginas.</summary>
public class KitDiaryLid : MonoBehaviour
{
    public List<Transform> pages;
    void Update()
    {
        bool open = false; if (pages != null) foreach (var p in pages) if (p != null && Quaternion.Angle(p.localRotation, Quaternion.identity) > 3f) { open = true; break; }
        foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = !open;
    }
}

/// <summary>
/// Velo morado oscuro a pantalla completa (cuarto triste / de terror) con viñeta y "pantallazos" (destellos) ocasionales.
/// Se retira cuando todo se ordena. No usa post-proceso: funciona en cualquier pipeline.
/// </summary>
public class ScreenGrade : MonoBehaviour
{
    UnityEngine.UI.Image veil, vig, flash; float amount, next = 8f, flashT = -1f, flashMax = 0.6f; bool auto;
    static Texture2D vigTex;
    static Texture2D VigTex()
    {
        if (vigTex != null) return vigTex;
        const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, false); t.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            float dx = (x / (N - 1f) - 0.5f) * 2f, dy = (y / (N - 1f) - 0.5f) * 2f; float r = Mathf.Sqrt(dx * dx + dy * dy) / 1.2f; float a = Mathf.SmoothStep(0.3f, 1f, r);
            t.SetPixel(x, y, new Color(0.02f, 0f, 0.06f, a * 0.95f));
        }
        t.Apply(); vigTex = t; return t;
    }
    static UnityEngine.UI.Image Layer(Transform p, string n, Color c)
    {
        var ch = new GameObject(n); ch.transform.SetParent(p, false);
        var im = ch.AddComponent<UnityEngine.UI.Image>(); im.raycastTarget = false; im.color = c;
        var rt = im.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; return im;
    }
    public static ScreenGrade Create(Transform parent, float start, bool flashes = false)
    {
        var g = new GameObject("VeloTriste"); g.transform.SetParent(parent, false);
        var cv = g.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = -100;
        var sg = g.AddComponent<ScreenGrade>(); sg.veil = Layer(g.transform, "velo", Color.clear); sg.vig = Layer(g.transform, "vineta", Color.clear);
        var vi = sg.vig; vi.sprite = Sprite.Create(VigTex(), new Rect(0, 0, VigTex().width, VigTex().height), new Vector2(0.5f, 0.5f));
        sg.flash = Layer(g.transform, "pantallazo", Color.clear); sg.auto = flashes; sg.Set(start); return sg;
    }
    /// <summary>1 = muy oscuro y apagado, 0 = colores normales.</summary>
    public void Set(float a)
    {
        amount = Mathf.Clamp01(a);
        if (veil) veil.color = new Color(0.10f, 0.03f, 0.19f, amount * 0.84f);
        if (vig) vig.color = new Color(1, 1, 1, amount);
    }
    /// <summary>Pantallazo: doble destello morado-blanco con crujido (más suave si el jugador activó "reducir destellos").</summary>
    public void Flash()
    {
        bool soft = GameController.I != null && GameController.I.ReduceFlash; flashMax = soft ? 0.16f : 0.62f; flashT = 0f;
        if (AudioManager.I != null) AudioManager.I.Sfx("glitch", 0.5f);
    }
    static float Dec(float x) { return x < 0 ? 0 : Mathf.Clamp01(1f - x / 0.2f); }
    void Update()
    {
        if (auto && amount > 0.5f) { next -= Time.unscaledDeltaTime; if (next <= 0) { Flash(); next = Random.Range(12f, 26f); } }
        if (flashT >= 0)
        {
            flashT += Time.unscaledDeltaTime; float a = Mathf.Max(Dec(flashT), 0.7f * Dec(flashT - 0.17f)) * flashMax;
            flash.color = new Color(0.85f, 0.75f, 1f, a); if (flashT > 0.6f) { flashT = -1f; flash.color = Color.clear; }
        }
    }
}

/// <summary>Nieve cayendo al otro lado de la ventana.</summary>
public class KitSnow : MonoBehaviour
{
    Transform[] f; float[] sp, ph;
    public void Init(Material m, int n)
    {
        f = new Transform[n]; sp = new float[n]; ph = new float[n]; var r = new System.Random(5);
        for (int i = 0; i < n; i++)
        {
            float R() => (float)r.NextDouble();
            var s = U.Sph(transform, new Vector3((R() - 0.5f) * 1.5f, (R() - 0.5f) * 1.5f, (R() - 0.5f) * 0.14f), 0.008f + R() * 0.008f, m);
            f[i] = s.transform; sp[i] = 0.05f + R() * 0.08f; ph[i] = R() * 6.28f;
        }
    }
    void Update()
    {
        if (f == null) return;
        for (int i = 0; i < f.Length; i++)
        {
            var p = f[i].localPosition; p.y -= sp[i] * Time.deltaTime; p.x += Mathf.Sin(Time.time * 0.7f + ph[i]) * 0.03f * Time.deltaTime;
            if (p.y < -0.75f) p.y = 0.75f; f[i].localPosition = p;
        }
    }
}

/// <summary>
/// Reforma de la habitación según las fotos de referencia: cama rosa pastel con edredón de volantes y almohada-corazón,
/// mesita crema con cajones de corazón, reloj de corazón, ventana con cielo rosa nevado y el "studyroom kit"
/// (estantería con luces, tablero de corcho, monitor con altavoces rosas, lámpara de pie, silla giratoria, cesta con libros, tote bag).
/// </summary>
public static class YSPSRoomKit
{
    static BedroomBuilder B; static Transform T; static System.Random rnd;
    static Color C(string h) => Pal.H(h);
    static Material M(string hex, float s = 0.35f) => Pal.Lit(Pal.H(hex), s);
    static GameObject Bx(Transform p, Vector3 pos, Vector3 sz, Material m) => U.Box(p, pos, sz, m, false);
    static GameObject Cy(Transform p, Vector3 pos, float r, float h, Material m) => U.Cyl(p, pos, r, h, m, false);
    static GameObject Sp(Transform p, Vector3 pos, float r, Material m) => U.Sph(p, pos, r, m, false);
    static Transform G(Transform p, string n, Vector3 pos, Vector3 euler = default(Vector3)) { var t = U.Empty(p, n, pos).transform; t.localRotation = Quaternion.Euler(euler); return t; }
    static float Rn(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
    static void Sec(string n, System.Action a) { try { a(); } catch (System.Exception e) { Debug.LogWarning("YSPS kit [" + n + "]: " + e.Message + "\n" + e.StackTrace); } }
    static GameObject Seg(Transform p, Vector3 a, Vector3 b, float r, Material m)
    { var g = U.Cyl(p, (a + b) * 0.5f, r, (b - a).magnitude, m, false); g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized); return g; }
    static void HideAll(Transform t) { if (t == null) return; foreach (var r in t.GetComponentsInChildren<Renderer>(true)) r.enabled = false; }

    public static void Dress(BedroomBuilder bb, Transform root)
    {
        B = bb; T = root; rnd = new System.Random(2026);
        Sec("cama", BedKit); Sec("mesita", Nightstand); Sec("ventana", WindowKit); Sec("relojes", Clocks); Sec("estudio", Study); Sec("diario", DiaryKit);
    }

    // ═════════════════════════ corazones ═════════════════════════
    static readonly Dictionary<int, Mesh> heartCache = new Dictionary<int, Mesh>();
    /// <summary>Contorno del corazón, centrado y de ancho 2 (x∈[-1,1]).</summary>
    static Vector2 HeartPt(float t)
    {
        float x = 16f * Mathf.Pow(Mathf.Sin(t), 3), y = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2 * t) - 2f * Mathf.Cos(3 * t) - Mathf.Cos(4 * t) + 3.2f;
        return new Vector2(x, y) / 8f;
    }
    /// <summary>Radio del contorno en el ángulo ang (rad, en sentido horario desde arriba).</summary>
    static float HeartRad(float ang)
    {
        float best = 9f, rad = 1f;
        for (int i = 0; i < 360; i++)
        {
            var p = HeartPt(i / 360f * Mathf.PI * 2f); float a = Mathf.Atan2(p.x, p.y), d = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, ang * Mathf.Rad2Deg));
            if (d < best) { best = d; rad = p.magnitude; }
        }
        return rad;
    }
    /// <summary>Cúpula doble (delante y detrás) con forma de corazón; la cara frontal mira a −Z. puff = grosor relativo.</summary>
    static Mesh HeartMesh(float puff)
    {
        int key = Mathf.RoundToInt(puff * 1000); if (heartCache.TryGetValue(key, out var cm) && cm != null) return cm;
        const int rings = 9, seg = 56; var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        for (int side = 0; side < 2; side++)
            for (int i = 0; i <= rings; i++)
                for (int j = 0; j <= seg; j++)
                {
                    float r = i / (float)rings; var p = HeartPt(j / (float)seg * Mathf.PI * 2f) * r; float z = puff * Mathf.Sqrt(Mathf.Max(0f, 1f - r * r));
                    v.Add(new Vector3(p.x, p.y, side == 0 ? -z : z)); uv.Add(new Vector2(p.x * 0.5f + 0.5f, p.y * 0.5f + 0.5f));
                }
        int per = (rings + 1) * (seg + 1);
        for (int side = 0; side < 2; side++)
            for (int i = 0; i < rings; i++)
                for (int j = 0; j < seg; j++)
                {
                    int a = side * per + i * (seg + 1) + j, b = a + 1, c = a + seg + 1, d = c + 1;
                    if (side == 0) { tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(b); tri.Add(c); tri.Add(d); }
                    else { tri.Add(a); tri.Add(b); tri.Add(c); tri.Add(b); tri.Add(d); tri.Add(c); }
                }
        var m = new Mesh { name = "kit_corazon" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds();
        heartCache[key] = m; return m;
    }
    static GameObject Heart(Transform p, Vector3 pos, float w, float puff, Material m, Vector3 euler = default(Vector3))
    {
        var g = new GameObject("corazon"); g.transform.SetParent(p, false); g.transform.localPosition = pos; g.transform.localRotation = Quaternion.Euler(euler); g.transform.localScale = Vector3.one * (w * 0.5f);
        g.AddComponent<MeshFilter>().sharedMesh = HeartMesh(puff); g.AddComponent<MeshRenderer>().sharedMaterial = m; return g;
    }

    // ═════════════════════════ CAMA ═════════════════════════
    static void BedKit()
    {
        var bl = B.blanket != null ? B.blanket.t : null;
        if (bl != null)
        {
            var r1 = M("#FAC4D7", 0.35f); var r2 = M("#FFE5EE", 0.35f);
            for (int i = 0; i < 31; i++) Sp(bl, new Vector3(0.69f, -0.05f, -1.12f + i * 0.075f), 0.05f, i % 2 == 0 ? r1 : r2).transform.localScale = new Vector3(0.11f, 0.075f, 0.09f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 19; i++) Sp(bl, new Vector3(-0.66f + i * 0.0733f, -0.05f, s * 1.14f), 0.05f, i % 2 == 0 ? r1 : r2).transform.localScale = new Vector3(0.09f, 0.075f, 0.11f);
            // lazos y botones en el edredón
            for (int i = 0; i < 3; i++) Heart(bl, new Vector3(-0.35f + i * 0.34f, 0.095f, Rn(-0.5f, 0.5f)), 0.1f, 0.3f, M("#F78FB1", 0.4f), new Vector3(90, 0, 0)).transform.localRotation = Quaternion.Euler(90, Rn(-30, 30), 0);
        }
        // corazones acolchados en la cabecera
        var pk = M("#F78FB1", 0.5f);
        Heart(T, new Vector3(-3.355f, 1.46f, 0.45f), 0.22f, 0.3f, pk, new Vector3(0, -90, 0)); Heart(T, new Vector3(-3.355f, 1.46f, 1.35f), 0.22f, 0.3f, pk, new Vector3(0, -90, 0));
        // almohada en forma de corazón (mullida)
        var pil = G(T, "almohada_corazon", new Vector3(-2.3f, 0.97f, 1.65f)); pil.localRotation = Quaternion.Euler(90, -35, 0);
        Heart(pil, Vector3.zero, 0.62f, 0.38f, M("#FFC7DA", 0.2f));
        B.AddProp(pil, new Vector3(-2.78f, 1.0f, 1.05f), new Vector3(90, -80, 0));
        // alfombrilla rosa junto a la cama
        var mat = Cy(T, new Vector3(-0.85f, 0.016f, 1.9f), 0.45f, 0.012f, M("#FBD3E1", 0.1f)); mat.transform.localScale = new Vector3(0.9f, 0.006f, 0.6f);
    }

    // ═════════════════════════ MESITA ═════════════════════════
    static void Nightstand()
    {
        var cream = M("#FFF2F5", 0.5f); var pink = M("#F8B6CB", 0.5f); var gold = M("#E8C46A", 0.85f);
        Bx(T, new Vector3(-3.2f, 0.612f, -1.15f), new Vector3(0.56f, 0.028f, 0.84f), pink);
        for (int sx = -1; sx <= 1; sx += 2) for (int sz = -1; sz <= 1; sz += 2) Cy(T, new Vector3(-3.2f + sx * 0.2f, 0.02f, -1.15f + sz * 0.34f), 0.025f, 0.04f, pink);
        float[] ys = { 0.44f, 0.17f };
        foreach (float y in ys)
        {
            Bx(T, new Vector3(-2.948f, y, -1.15f), new Vector3(0.012f, 0.245f, 0.74f), cream);
            Bx(T, new Vector3(-2.94f, y, -1.15f), new Vector3(0.012f, 0.205f, 0.7f), pink);
            Heart(T, new Vector3(-2.925f, y, -1.15f), 0.075f, 0.45f, gold, new Vector3(0, -90, 0));
        }
        float top = 0.626f;
        // marco rosa de la foto (la foto interactiva ya está en photoT)
        if (B.photoT != null)
        {
            var fr = G(T, "marco_foto", B.photoT.localPosition); fr.localRotation = B.photoT.localRotation; var fm = M("#F78FB1", 0.5f);
            Bx(fr, new Vector3(0, 0.1f, 0), new Vector3(0.18f, 0.022f, 0.026f), fm); Bx(fr, new Vector3(0, -0.1f, 0), new Vector3(0.18f, 0.022f, 0.026f), fm);
            Bx(fr, new Vector3(0.082f, 0, 0), new Vector3(0.022f, 0.2f, 0.026f), fm); Bx(fr, new Vector3(-0.082f, 0, 0), new Vector3(0.022f, 0.2f, 0.026f), fm);
            Heart(fr, new Vector3(0, 0.125f, 0), 0.05f, 0.4f, M("#FFFFFF", 0.4f));
        }
        // caja de joyas de madera, abierta
        var jb = G(T, "joyero", new Vector3(-3.27f, top, -1.07f), new Vector3(0, 8, 0)); var wood = M("#B97A4E", 0.45f); var vel = M("#E8618F", 0.4f);
        Bx(jb, new Vector3(0, 0.035f, 0), new Vector3(0.2f, 0.07f, 0.14f), wood); Bx(jb, new Vector3(0, 0.068f, 0), new Vector3(0.17f, 0.012f, 0.11f), vel);
        var lid = G(jb, "tapa", new Vector3(-0.1f, 0.07f, 0), new Vector3(0, 0, -75)); Bx(lid, new Vector3(0.1f, 0.006f, 0), new Vector3(0.2f, 0.012f, 0.14f), wood); Bx(lid, new Vector3(0.1f, 0.0f, 0), new Vector3(0.17f, 0.006f, 0.11f), vel);
        Sp(jb, new Vector3(0.03f, 0.08f, 0.02f), 0.018f, M("#FFF6EA", 0.9f)); Sp(jb, new Vector3(-0.03f, 0.076f, -0.02f), 0.014f, M("#E8C46A", 0.9f));
        for (int i = 0; i < 12; i++) { float a = i / 12f * Mathf.PI; Sp(jb, new Vector3(0.0f + Mathf.Cos(a) * 0.05f, 0.075f + Mathf.Sin(a) * 0.012f, 0.0f + Mathf.Sin(a * 2) * 0.02f), 0.006f, M(i % 2 == 0 ? "#FFFFFF" : "#F5A6C2", 0.9f)); }
        // vela rosa
        var cd = G(T, "vela_rosa", new Vector3(-3.0f, top, -1.32f)); Cy(cd, new Vector3(0, 0.003f, 0), 0.05f, 0.006f, M("#FFF2F5", 0.7f)); Cy(cd, new Vector3(0, 0.05f, 0), 0.03f, 0.09f, M("#F59DBB", 0.4f));
        Bx(cd, new Vector3(0, 0.097f, 0), new Vector3(0.002f, 0.012f, 0.002f), M("#3A2A2A")); var fl = Sp(cd, new Vector3(0, 0.113f, 0), 0.009f, Pal.Glow(Pal.H("#FFC070"), 3f)); fl.transform.localScale = new Vector3(0.016f, 0.03f, 0.016f);
        // florero con una flor
        YSPSProps.FlowerVase(T, new Vector3(-3.03f, top, -0.98f), 3, 0.17f, 51);
    }

    // ═════════════════════════ VENTANA ═════════════════════════
    static Texture2D SkyTex()
    {
        const int W = 128, H = 96; var t = new Tex(W, H, C("#F7C6D8"));
        for (int y = 0; y < H; y++) t.Rect(0, y, W, y + 1, Color.Lerp(C("#FCE6EE"), C("#EE8DB2"), Mathf.Pow(y / (H - 1f), 0.8f)));
        t.Ellipse(96, 70, 18, 7, C("#FFF1F6"), 0.5f); t.Ellipse(24, 78, 22, 6, C("#FFE9F1"), 0.45f);
        t.Ellipse(20, 6, 70, 26, C("#FFF4F8")); t.Ellipse(104, 4, 80, 30, C("#FBD7E4")); t.Ellipse(64, -4, 90, 20, C("#FFFFFF"));
        var rn = new System.Random(8);
        for (int i = 0; i < 9; i++) { float x = 10 + i * 13 + rn.Next(-3, 4), h = 10 + rn.Next(0, 9); t.Ellipse(x, 22 + h * 0.4f, 3.2f, h, C("#D98FAA")); t.Ellipse(x, 18, 1.2f, 4, C("#A86F86")); t.Ellipse(x, 30 + h * 0.4f, 2.2f, 4, C("#FFFFFF")); }
        for (int i = 0; i < 90; i++) t.Disc(rn.Next(0, W), rn.Next(8, H), 0.8f + (float)rn.NextDouble() * 0.9f, Color.white, 1f, 0.9f);
        return t.Noise(0.012f, 4).Make();
    }
    static void WindowKit()
    {
        var wc = G(T, "vista_ventana", new Vector3(0, 1.65f, 3.2f));
        U.Quad(wc, Vector3.zero, new Vector2(2.6f, 1.95f), Pal.Sprite(SkyTex()), Quaternion.identity);
        var sn = G(wc, "nieve", new Vector3(0, 0, -0.06f)); sn.gameObject.AddComponent<KitSnow>().Init(Pal.Glow(Color.white, 1.4f), 46);
        // pestañas (tab-top) de las cortinas rosas
        var tab = M("#F58FB4", 0.4f); var tab2 = M("#FFC3D7", 0.4f);
        foreach (var c in new[] { B.curtL, B.curtR })
        {
            if (c == null) continue;
            var h = new GameObject("tabs").transform; h.SetParent(c, false); h.localPosition = Vector3.zero; h.localRotation = Quaternion.identity;
            h.localScale = new Vector3(1f / c.localScale.x, 1f / c.localScale.y, 1f / c.localScale.z);
            float w = c.localScale.x; int n = Mathf.RoundToInt(w / 0.14f);
            for (int i = 0; i < n; i++)
            {
                float x = -w * 0.5f + (i + 0.5f) * w / n;
                Bx(h, new Vector3(x, 1.27f, -0.06f), new Vector3(0.05f, 0.24f, 0.012f), i % 2 == 0 ? tab : tab2);
                Sp(h, new Vector3(x, 1.2f, -0.07f), 0.012f, M("#FFF6EA", 0.8f));
            }
        }
        // planta con maceta blanca y rosa en el alféizar
        Plant(T, new Vector3(-0.2f, 0.89f, 2.88f), 1.15f, 4, false);
        // cenefa blanca sobre la ventana
        var val = Pal.Glass(new Color(1f, 0.97f, 0.99f, 0.45f)); Bx(T, new Vector3(0, 2.68f, 2.93f), new Vector3(1.9f, 0.14f, 0.02f), val);
        for (int i = 0; i < 12; i++) Sp(T, new Vector3(-0.85f + i * 0.155f, 2.6f, 2.92f), 0.045f, M("#FFF6FA", 0.3f)).transform.localScale = new Vector3(0.1f, 0.07f, 0.03f);
    }
    static void Plant(Transform p, Vector3 pos, float s, int seed, bool flowers)
    {
        var g = G(p, "planta", pos); var r = new System.Random(seed);
        var pot = YSPSProps.Turn(g, "kit_maceta", new[] { new Vector2(0.001f, 0f), new Vector2(0.05f, 0f), new Vector2(0.075f, 0.12f), new Vector2(0.08f, 0.14f), new Vector2(0.07f, 0.14f), new Vector2(0.001f, 0.012f) }, M("#FFF4F7", 0.6f), Vector3.zero);
        pot.transform.localScale = Vector3.one * s;
        Cy(g, new Vector3(0, 0.1f * s, 0), 0.0765f * s, 0.022f * s, M("#F59DBB", 0.6f)); Cy(g, new Vector3(0, 0.126f * s, 0), 0.068f * s, 0.012f * s, M("#3B2A24", 0.1f));
        var l1 = M("#4E9A63", 0.4f); var l2 = M("#6DB77C", 0.4f);
        for (int i = 0; i < 12; i++)
        {
            var pv = G(g, "hoja", new Vector3(0, 0.13f * s, 0)); pv.localRotation = Quaternion.Euler(-(35f + (float)r.NextDouble() * 40f), i * 30f + (float)r.NextDouble() * 20f, 0);
            float len = (0.1f + (float)r.NextDouble() * 0.09f) * s;
            var lf = Sp(pv, new Vector3(0, 0, len * 0.5f), 0.5f, i % 2 == 0 ? l1 : l2); lf.transform.localScale = new Vector3(0.05f * s, 0.01f * s, len);
            if (flowers && i % 3 == 0) Sp(pv, new Vector3(0, 0.01f, len), 0.022f * s, M("#FFB3CF", 0.3f));
        }
    }

    // ═════════════════════════ RELOJES ═════════════════════════
    static Transform Hands(Transform face, float zf, float len, string hex, bool withSecond)
    {
        var kc = face.gameObject.AddComponent<KitClock>(); var dark = M(hex, 0.5f);
        Transform Hand(string n, float l, float wd, Material m, float dz)
        { var pv = G(face, n, new Vector3(0, 0, zf + dz)); Bx(pv, new Vector3(0, l * 0.45f, 0), new Vector3(wd, l, 0.004f), m); return pv; }
        kc.hour = Hand("hora", len * 0.6f, 0.014f, dark, -0.002f); kc.minute = Hand("minuto", len * 0.85f, 0.01f, dark, -0.004f);
        if (withSecond) kc.second = Hand("segundero", len * 0.95f, 0.004f, M("#E8305F", 0.5f), -0.006f);
        Sp(face, new Vector3(0, 0, zf - 0.008f), 0.014f, dark); return face;
    }
    static void Clocks()
    {
        // ── reloj de pared en forma de corazón (rosa y blanco, con puntos y números) ──
        float w = 0.62f, half = w * 0.5f; var g = G(T, "reloj_corazon", new Vector3(-2.0f, 2.52f, 3.02f));
        Heart(g, Vector3.zero, w, 0.12f, M("#F58FB4", 0.55f));
        float fz = -(0.07f + 0.02f * 0.84f) * half - 0.001f;
        Heart(g, new Vector3(0, 0, -0.07f * half), w * 0.84f, 0.02f, M("#FFF9FB", 0.45f));
        var dot = M("#F58FB4", 0.5f);
        for (int i = 0; i < 30; i++) { var q = HeartPt(i / 30f * Mathf.PI * 2f) * half * 0.9f; Sp(g, new Vector3(q.x, q.y, fz), 0.009f, dot).transform.localScale = new Vector3(0.018f, 0.018f, 0.006f); }
        var num = Pal.H("#D94F83");
        for (int h = 1; h <= 12; h++)
        {
            float ang = h * 30f * Mathf.Deg2Rad; float rr = HeartRad(ang) * half * 0.62f;
            U.Label(g, h.ToString(), new Vector3(Mathf.Sin(ang) * rr, Mathf.Cos(ang) * rr, fz - 0.003f), h % 3 == 0 ? 0.05f : 0.036f, num);
        }
        Hands(g, fz - 0.003f, half * 0.62f, "#D94F83", true);
        // ── reloj redondo pequeño del studyroom ──
        var c = G(T, "reloj_redondo", new Vector3(3.57f, 2.42f, 1.55f), new Vector3(0, 90, 0));
        var rim = Cy(c, new Vector3(0, 0, 0.01f), 0.15f, 0.03f, M("#F6B8CE", 0.6f)); rim.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var fc = Cy(c, new Vector3(0, 0, -0.006f), 0.128f, 0.02f, M("#FFF7EC", 0.3f)); fc.transform.localRotation = Quaternion.Euler(90, 0, 0);
        for (int i = 0; i < 12; i++) { float a = i * 30f * Mathf.Deg2Rad; Sp(c, new Vector3(Mathf.Sin(a) * 0.105f, Mathf.Cos(a) * 0.105f, -0.018f), i % 3 == 0 ? 0.008f : 0.005f, M("#B96B86", 0.5f)); }
        Hands(c, -0.018f, 0.1f, "#7A3E58", true);
    }

    // ═════════════════════════ STUDYROOM KIT ═════════════════════════
    static void BookRow(Transform p, Vector3 start, int n, float maxH = 0.27f)
    {
        string[] cols = { "#F4A6C0", "#FFF1F5", "#B9A6E0", "#F7D7A8", "#9FD3C7", "#E58FB2", "#FFE0A8", "#8FB6E8" }; float x = 0;
        for (int i = 0; i < n; i++)
        {
            float wd = Rn(0.026f, 0.05f), h = Rn(maxH * 0.65f, maxH), d = Rn(0.17f, 0.22f); bool lean = i == n - 1 && n > 4;
            var b = Bx(p, start + new Vector3(x + wd * 0.5f, h * 0.5f, 0), new Vector3(wd, h, d), M(cols[rnd.Next(cols.Length)], 0.45f));
            if (lean) { b.transform.localRotation = Quaternion.Euler(0, 0, -14); b.transform.localPosition += new Vector3(0.02f, -0.012f, 0); }
            x += wd + 0.003f;
        }
    }
    static void ShelfUnit(Vector3 pos)
    {
        var s = G(T, "estanteria_kit", pos); var wood = M("#E9D8BE", 0.4f); var back = M("#DCC7A8", 0.3f);
        float W = 1.3f, Hh = 1.9f, D = 0.3f;
        Bx(s, new Vector3(-W * 0.5f + 0.015f, Hh * 0.5f, 0), new Vector3(0.03f, Hh, D), wood); Bx(s, new Vector3(W * 0.5f - 0.015f, Hh * 0.5f, 0), new Vector3(0.03f, Hh, D), wood);
        Bx(s, new Vector3(0, Hh * 0.5f, D * 0.5f - 0.008f), new Vector3(W - 0.06f, Hh, 0.012f), back);
        float[] sh = { 0.05f, 0.5f, 0.95f, 1.4f, 1.9f };
        foreach (float y in sh) Bx(s, new Vector3(0, y, 0), new Vector3(W, 0.03f, D), wood);
        float x0 = -W * 0.5f + 0.06f;
        // balda 0.5: libros + caja
        BookRow(s, new Vector3(x0, 0.515f, 0.02f), 9); Bx(s, new Vector3(0.12f, 0.6f, 0), new Vector3(0.26f, 0.2f, 0.22f), M("#F7BFD1", 0.4f));
        Bx(s, new Vector3(0.12f, 0.71f, 0), new Vector3(0.28f, 0.02f, 0.24f), M("#FFF2F5", 0.4f));
        // balda 0.95: cajas, portarretratos y peluche de lazo
        Bx(s, new Vector3(-0.35f, 1.04f, 0), new Vector3(0.28f, 0.16f, 0.2f), M("#FFF1E4", 0.4f)); Bx(s, new Vector3(-0.35f, 1.04f, -0.105f), new Vector3(0.1f, 0.05f, 0.004f), M("#F58FB4", 0.4f));
        Bx(s, new Vector3(0.05f, 1.075f, -0.02f), new Vector3(0.2f, 0.25f, 0.015f), M("#F58FB4", 0.5f)); Bx(s, new Vector3(0.05f, 1.075f, -0.03f), new Vector3(0.16f, 0.2f, 0.004f), M("#FFF7EC", 0.2f));
        Heart(s, new Vector3(0.05f, 1.075f, -0.036f), 0.09f, 0.1f, M("#F58FB4", 0.4f));
        BookRow(s, new Vector3(0.28f, 0.965f, 0.02f), 7, 0.24f);
        // balda 1.4: libros y cactus
        BookRow(s, new Vector3(x0, 1.415f, 0.02f), 6, 0.25f); Plant(s, new Vector3(-0.05f, 1.415f, 0), 0.8f, 9, false);
        Bx(s, new Vector3(0.3f, 1.5f, 0), new Vector3(0.16f, 0.16f, 0.16f), M("#FFE9F0", 0.4f)); Bx(s, new Vector3(0.3f, 1.59f, 0), new Vector3(0.17f, 0.02f, 0.17f), M("#F58FB4", 0.4f));
        BookRow(s, new Vector3(0.42f, 1.415f, 0.02f), 5, 0.22f);
        // balda superior: maceta grande con flores
        Plant(s, new Vector3(-0.38f, 1.915f, 0), 1.7f, 12, true); YSPSProps.FlowerVase(s, new Vector3(0.1f, 1.915f, 0), 5, 0.22f, 61);
        Bx(s, new Vector3(0.42f, 1.99f, 0), new Vector3(0.28f, 0.16f, 0.2f), M("#FFF1E4", 0.4f));
        // balda inferior: cestas
        for (int i = 0; i < 3; i++) { var bk = Bx(s, new Vector3(-0.38f + i * 0.38f, 0.2f, 0), new Vector3(0.32f, 0.3f, 0.24f), M(i == 1 ? "#F7BFD1" : "#E2C79B", 0.3f)); for (int k = 0; k < 4; k++) Bx(s, new Vector3(-0.38f + i * 0.38f, 0.1f + k * 0.07f, -0.122f), new Vector3(0.3f, 0.012f, 0.004f), M("#B8946A", 0.2f)); }
        // luces de hadas alrededor del marco
        var wire = M("#E8B6C6", 0.2f); var bulb = Pal.Glow(Pal.H("#FFE6A8"), 3f); var bulb2 = Pal.Glow(Pal.H("#FFB8D4"), 3f);
        System.Action<Vector3, Vector3, float> strand = (a, b, sag) =>
        {
            Vector3 prev = a;
            for (int i = 1; i <= 20; i++) { float t = i / 20f; var q = Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * sag; Seg(s, prev, q, 0.003f, wire); if (i % 2 == 0 && i < 20) Sp(s, q + Vector3.down * 0.012f, 0.014f, i % 4 == 0 ? bulb2 : bulb); prev = q; }
        };
        strand(new Vector3(-W * 0.5f, Hh + 0.07f, -0.16f), new Vector3(W * 0.5f, Hh + 0.07f, -0.16f), 0.1f);
        strand(new Vector3(-W * 0.5f, 1.4f, -0.16f), new Vector3(W * 0.5f, 1.4f, -0.16f), 0.12f);
        strand(new Vector3(-W * 0.5f, 0.95f, -0.16f), new Vector3(W * 0.5f, 0.95f, -0.16f), 0.12f);
        U.Lamp(s, new Vector3(0, 1.5f, -0.5f), Pal.H("#FFD7A8"), 0.5f, 2.4f);
        var bc = s.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0, Hh * 0.5f, 0); bc.size = new Vector3(W, Hh, D);
    }
    static void Pinboard()
    {
        var g = G(T, "tablero_corcho", new Vector3(3.55f, 1.55f, 0.15f), new Vector3(0, 90, 0));
        var cork = M("#D9B58A", 0.15f); var fr = M("#FFF2F5", 0.4f);
        Bx(g, Vector3.zero, new Vector3(0.84f, 0.62f, 0.02f), cork);
        Bx(g, new Vector3(0, 0.32f, 0), new Vector3(0.9f, 0.04f, 0.04f), fr); Bx(g, new Vector3(0, -0.32f, 0), new Vector3(0.9f, 0.04f, 0.04f), fr);
        Bx(g, new Vector3(0.44f, 0, 0), new Vector3(0.04f, 0.68f, 0.04f), fr); Bx(g, new Vector3(-0.44f, 0, 0), new Vector3(0.04f, 0.68f, 0.04f), fr);
        string[] cols = { "#FFE08A", "#FFB6CF", "#BFE9D6", "#FFFFFF", "#C9B3F0", "#FFD0B0" }; string[] txt = { "don't\nforget!", "sing\nsoftly", "call\nmom", "you got\nthis", "buy\ntea", "be\nbrave" };
        for (int i = 0; i < 6; i++)
        {
            float x = -0.3f + (i % 3) * 0.3f + Rn(-0.02f, 0.02f), y = 0.14f - (i / 3) * 0.26f + Rn(-0.02f, 0.02f);
            var n = G(g, "nota", new Vector3(x, y, -0.014f), new Vector3(0, 0, Rn(-9, 9)));
            Bx(n, Vector3.zero, new Vector3(0.2f, 0.2f, 0.004f), M(cols[i], 0.2f));
            var tm = U.Label(n, txt[i], new Vector3(0, -0.01f, -0.004f), 0.03f, Pal.H("#5A3A4A"));
            Sp(n, new Vector3(0, 0.085f, -0.006f), 0.012f, M(i % 2 == 0 ? "#E8305F" : "#8F7BC4", 0.7f));
        }
        // polaroid, cinta y entrada
        var pol = G(g, "polaroid", new Vector3(0.0f, 0.26f, -0.014f), new Vector3(0, 0, 8)); Bx(pol, Vector3.zero, new Vector3(0.11f, 0.13f, 0.004f), M("#FFFFFF", 0.3f)); Bx(pol, new Vector3(0, 0.012f, -0.003f), new Vector3(0.09f, 0.09f, 0.002f), M("#F7A6C4", 0.3f));
        Heart(pol, new Vector3(0, 0.012f, -0.006f), 0.045f, 0.2f, M("#FFFFFF", 0.4f));
        var tk = G(g, "entrada", new Vector3(-0.36f, 0.25f, -0.014f), new Vector3(0, 0, -12)); Bx(tk, Vector3.zero, new Vector3(0.14f, 0.06f, 0.003f), M("#F58FB4", 0.3f));
        var rib = M("#E8305F", 0.4f); Seg(g, new Vector3(-0.4f, 0.28f, -0.02f), new Vector3(0.4f, 0.27f, -0.02f), 0.003f, rib);
    }
    static void Study()
    {
        ShelfUnit(new Vector3(-2.0f, 0, 2.9f));
        Pinboard();
        // monitor con altavoces rosas
        foreach (float z in new[] { 1.76f, 2.33f })
        {
            var sp = G(T, "altavoz_rosa", new Vector3(3.38f, 0.79f, z));
            YSPSSoft.Make(sp, new Vector3(0, 0.1f, 0), new Vector3(0.11f, 0.2f, 0.1f), M("#F58FB4", 0.6f), 0.4f, 0.15f, 0f, false, "altavoz");
            foreach (float yy in new[] { 0.045f, 0.13f })
            {
                var cone = Cy(sp, new Vector3(-0.056f, yy + (yy > 0.1f ? 0.025f : 0f), 0), yy > 0.1f ? 0.032f : 0.04f, 0.006f, M("#3A2A3A", 0.3f)); cone.transform.localRotation = Quaternion.Euler(0, 0, 90);
                var ring = Cy(sp, new Vector3(-0.0535f, cone.transform.localPosition.y, 0), yy > 0.1f ? 0.037f : 0.045f, 0.004f, M("#FFF2F5", 0.5f)); ring.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
        }
        // lámpara de pie rosa
        var fl = G(T, "lampara_pie_rosa", new Vector3(3.3f, 0, 2.86f));
        Cy(fl, new Vector3(0, 0.01f, 0), 0.13f, 0.02f, M("#F58FB4", 0.6f)); Cy(fl, new Vector3(0, 0.78f, 0), 0.012f, 1.5f, M("#F8C3D3", 0.7f));
        YSPSProps.Turn(fl, "kit_pantalla", new[] { new Vector2(0.08f, 1.64f), new Vector2(0.16f, 1.43f), new Vector2(0.155f, 1.425f), new Vector2(0.075f, 1.635f) }, Pal.Glow(Pal.H("#FFB8D2"), 1.5f), Vector3.zero);
        Sp(fl, new Vector3(0, 1.5f, 0), 0.02f, Pal.Glow(Pal.H("#FFF0C8"), 3f)); U.Lamp(fl, new Vector3(0, 1.35f, 0), Pal.H("#FFB8D2"), 0.55f, 2.6f);
        // silla giratoria rosa con agujeros
        SwivelChair();
        // cesta con libros
        var bs = G(T, "cesta_libros", new Vector3(3.12f, 0, 0.12f));
        var wv = new Tex(64, 32, C("#D9B27C")); for (int y = 0; y < 32; y += 4) for (int x = 0; x < 64; x += 8) wv.Rect(x + (y / 4 % 2) * 4, y, x + (y / 4 % 2) * 4 + 7, y + 3, C("#EBC993")); var wt = wv.Noise(0.03f, 6).Make(); wt.wrapMode = TextureWrapMode.Repeat;
        var bsk = YSPSProps.Turn(bs, "kit_cesta", new[] { new Vector2(0.001f, 0f), new Vector2(0.16f, 0f), new Vector2(0.2f, 0.3f), new Vector2(0.19f, 0.3f), new Vector2(0.001f, 0.025f) }, Pal.Textured(wt, 0.15f, new Vector2(5, 2)), Vector3.zero);
        string[] bcs = { "#F58FB4", "#FFF1F5", "#B9A6E0", "#F7D7A8", "#9FD3C7" };
        for (int i = 0; i < 5; i++) { var bk = Bx(bs, new Vector3(Rn(-0.07f, 0.07f), 0.28f + i * 0.004f, Rn(-0.07f, 0.07f)), new Vector3(0.05f, 0.26f, 0.18f), M(bcs[i], 0.45f)); bk.transform.localRotation = Quaternion.Euler(Rn(-8, 8), Rn(0, 180), Rn(-12, 12)); }
        // tote bag
        var tb = G(T, "tote_bag", new Vector3(2.78f, 0, -0.18f), new Vector3(0, 55, 0));
        YSPSSoft.Make(tb, new Vector3(0, 0.2f, 0), new Vector3(0.3f, 0.36f, 0.09f), M("#FFF4E4", 0.15f), 0.35f, 0.35f, 0f, false, "tote");
        var sa = M("#F58FB4", 0.4f); Seg(tb, new Vector3(-0.08f, 0.38f, -0.02f), new Vector3(-0.04f, 0.55f, -0.04f), 0.008f, sa); Seg(tb, new Vector3(-0.04f, 0.55f, -0.04f), new Vector3(0.04f, 0.55f, -0.04f), 0.008f, sa); Seg(tb, new Vector3(0.04f, 0.55f, -0.04f), new Vector3(0.08f, 0.38f, -0.02f), 0.008f, sa);
        Heart(tb, new Vector3(0, 0.22f, -0.07f), 0.13f, 0.15f, M("#F58FB4", 0.4f)); U.Label(tb, "soft", new Vector3(0, 0.1f, -0.062f), 0.03f, Pal.H("#D94F83"));
    }
    static void SwivelChair()
    {
        var ch = B.chair; if (ch == null) return;
        HideAll(ch);
        ch.localPosition = new Vector3(2.25f, 0, 1.55f);   // la silla se acerca al escritorio: Arivelle queda sentada sobre el asiento
        var pink = M("#F58FB4", 0.55f); var light = M("#FFC3D7", 0.5f); var metal = M("#E8E0E4", 0.8f); var hole = new Tex(64, 64, new Color(0, 0, 0, 0));
        for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) hole.Disc(6 + x * 7.6f + (y % 2) * 3.8f, 6 + y * 7.6f, 2.1f, C("#7A2E4E"), 1f, 0.9f);
        var ht = hole.Make();
        Cy(ch, new Vector3(0, 0.41f, 0), 0.23f, 0.05f, pink);
        U.Quad(ch, new Vector3(0, 0.4355f, 0), new Vector2(0.4f, 0.4f), Pal.Sprite(ht), Quaternion.Euler(90, 0, 0));
        var back = YSPSSoft.Make(ch, new Vector3(-0.3f, 0.7f, 0), new Vector3(0.05f, 0.34f, 0.42f), pink, 0.45f, 0.2f, 0f, false, "respaldo"); back.transform.localRotation = Quaternion.Euler(0, 0, -7);
        U.Quad(ch, new Vector3(-0.272f, 0.71f, 0), new Vector2(0.3f, 0.26f), Pal.Sprite(ht), Quaternion.Euler(0, -90, -7));
        Seg(ch, new Vector3(-0.2f, 0.37f, 0), new Vector3(-0.3f, 0.55f, 0), 0.012f, metal);
        Cy(ch, new Vector3(0, 0.23f, 0), 0.022f, 0.3f, metal); Cy(ch, new Vector3(0, 0.1f, 0), 0.04f, 0.04f, metal);
        for (int i = 0; i < 5; i++)
        {
            float a = i * 72f * Mathf.Deg2Rad + 0.4f; var e = new Vector3(Mathf.Cos(a) * 0.26f, 0.045f, Mathf.Sin(a) * 0.26f);
            Seg(ch, new Vector3(0, 0.09f, 0), e, 0.014f, metal); Sp(ch, e + Vector3.down * 0.01f, 0.03f, M("#3A2A3A", 0.3f));
        }
        // cojín corazón en el asiento
    }

    // ═════════════════════════ DIARIO (morado oscuro, con listones y lazos como la referencia) ═════════════════════════
    static void Bow(Transform p, Vector3 pos, float sz, Material m, float roll)
    {
        var g = G(p, "lazo", pos, new Vector3(0, 0, roll));
        var l = Sp(g, new Vector3(-sz * 0.55f, 0, 0), sz * 0.5f, m); l.transform.localScale = new Vector3(sz, sz * 0.35f, sz * 0.62f); l.transform.localRotation = Quaternion.Euler(0, 12, 0);
        var r = Sp(g, new Vector3(sz * 0.55f, 0, 0), sz * 0.5f, m); r.transform.localScale = new Vector3(sz, sz * 0.35f, sz * 0.62f); r.transform.localRotation = Quaternion.Euler(0, -12, 0);
        Sp(g, Vector3.zero, sz * 0.2f, m);
        Bx(g, new Vector3(-sz * 0.14f, 0, sz * 0.5f), new Vector3(sz * 0.12f, sz * 0.05f, sz * 0.6f), m).transform.localRotation = Quaternion.Euler(0, -12, 0);
        Bx(g, new Vector3(sz * 0.14f, 0, sz * 0.5f), new Vector3(sz * 0.12f, sz * 0.05f, sz * 0.6f), m).transform.localRotation = Quaternion.Euler(0, 12, 0);
    }
    static void DiaryKit()
    {
        var d = B.diary; if (d == null) return;
        var keep = new HashSet<Transform>(B.pages);
        foreach (var r in d.GetComponentsInChildren<Renderer>(true)) if (!keep.Contains(r.transform)) r.enabled = false;
        var cover = M("#2C1646", 0.5f); var cream = M("#F3E4D4", 0.2f); var rib = M("#C0243F", 0.45f); var pgs = M("#EFE2D0", 0.15f);
        Bx(d, new Vector3(0, 0.0f, 0), new Vector3(0.35f, 0.04f, 0.47f), cover);                         // tapa trasera
        Bx(d, new Vector3(0.006f, 0.026f, 0), new Vector3(0.31f, 0.035f, 0.44f), pgs);                     // bloque de páginas
        for (int i = 0; i < 4; i++) Bx(d, new Vector3(0.006f, 0.014f + i * 0.0075f, 0.222f), new Vector3(0.305f, 0.0015f, 0.002f), M("#CDBBA2", 0.1f));
        var lid = G(d, "tapa_delantera", new Vector3(0, 0.07f, 0)); var kd = lid.gameObject.AddComponent<KitDiaryLid>(); kd.pages = B.pages;
        Bx(lid, Vector3.zero, new Vector3(0.355f, 0.03f, 0.475f), cover);                                // portada
        Bx(lid, new Vector3(-0.172f, -0.005f, 0), new Vector3(0.02f, 0.05f, 0.475f), M("#1E0D33", 0.5f)); // lomo
        Bx(lid, new Vector3(0.0f, 0.0175f, 0), new Vector3(0.235f, 0.004f, 0.33f), cream);                // etiqueta crema
        // listón que enmarca la etiqueta (con ondas) + moños en las esquinas, como en la referencia
        float zx = 0.172f, xx = 0.125f; float y = 0.0215f;
        for (int i = 0; i <= 12; i++) { float t = i / 12f; float z = Mathf.Lerp(-zx, zx, t); float w = Mathf.Sin(t * 14f) * 0.004f; Bx(lid, new Vector3(xx + w, y, z), new Vector3(0.007f, 0.0035f, 0.03f), rib); Bx(lid, new Vector3(-xx + w, y, z), new Vector3(0.007f, 0.0035f, 0.03f), rib); }
        for (int i = 0; i <= 8; i++) { float t = i / 8f; float x = Mathf.Lerp(-xx, xx, t); float w = Mathf.Sin(t * 10f) * 0.004f; Bx(lid, new Vector3(x, y, zx + w), new Vector3(0.03f, 0.0035f, 0.007f), rib); Bx(lid, new Vector3(x, y, -zx + w), new Vector3(0.03f, 0.0035f, 0.007f), rib); }
        Bow(lid, new Vector3(-0.125f, 0.026f, -0.172f), 0.05f, rib, 25f); Bow(lid, new Vector3(0.125f, 0.026f, 0.172f), 0.05f, rib, -25f);
        Bow(lid, new Vector3(-0.13f, 0.012f, 0.05f), 0.055f, rib, 0f);
        Heart(lid, new Vector3(0.1f, 0.0225f, -0.15f), 0.035f, 0.25f, rib, new Vector3(90, 0, 0)); Heart(lid, new Vector3(-0.1f, 0.0225f, 0.15f), 0.035f, 0.25f, rib, new Vector3(90, 0, 0));
        Heart(lid, new Vector3(0.0f, 0.0225f, 0.0f), 0.05f, 0.25f, M("#7A1F3A", 0.4f), new Vector3(90, 0, 0));
        U.Label(lid, "mi diario", new Vector3(0, 0.0235f, -0.075f), 0.035f, Pal.H("#5B2A6E")).transform.localRotation = Quaternion.Euler(90, 0, 0);
    }
}
