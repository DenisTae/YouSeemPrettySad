using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Objetos pequeños con forma real (vasos, tazas, jarrones con flores, velas, libros, relojes, pantuflas, cuadros).
/// Se usan mallas de revolución (torno) en vez de cilindros, así los objetos se leen como lo que son.
/// </summary>
public static class YSPSProps
{
    static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

    public static Mesh Lathe(string key, Vector2[] prof, int seg = 24)
    {
        if (cache.TryGetValue(key, out var cm) && cm != null) return cm;
        var pos = new List<Vector3>(); var nor = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        for (int i = 0; i < prof.Length; i++)
        {
            Vector2 d = (i < prof.Length - 1 ? prof[i + 1] : prof[i]) - (i > 0 ? prof[i - 1] : prof[i]); Vector2 n2 = new Vector2(d.y, -d.x).normalized;
            for (int j = 0; j <= seg; j++)
            {
                float a = j / (float)seg * Mathf.PI * 2f; float c = Mathf.Cos(a), s = Mathf.Sin(a);
                pos.Add(new Vector3(c * prof[i].x, prof[i].y, s * prof[i].x)); nor.Add(new Vector3(c * n2.x, n2.y, s * n2.x).normalized); uv.Add(new Vector2(j / (float)seg, i / (float)(prof.Length - 1)));
            }
        }
        for (int i = 0; i < prof.Length - 1; i++) for (int j = 0; j < seg; j++)
        {
            int a0 = i * (seg + 1) + j, b0 = a0 + 1, c0 = a0 + seg + 1, d0 = c0 + 1;
            tri.Add(a0); tri.Add(c0); tri.Add(b0); tri.Add(b0); tri.Add(c0); tri.Add(d0); tri.Add(a0); tri.Add(b0); tri.Add(c0); tri.Add(b0); tri.Add(d0); tri.Add(c0);
        }
        var m = new Mesh { name = key }; m.SetVertices(pos); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds(); cache[key] = m; return m;
    }
    public static GameObject Turn(Transform p, string key, Vector2[] prof, Material mat, Vector3 pos, int seg = 24)
    {
        var g = new GameObject(key); g.transform.SetParent(p, false); g.transform.localPosition = pos;
        g.AddComponent<MeshFilter>().sharedMesh = Lathe(key, prof, seg); g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g;
    }
    static GameObject B(Transform p, Vector3 pos, Vector3 size, Material m) => U.Box(p, pos, size, m, false);
    static Material Gl(float a = 0.3f) => Pal.Glass(new Color(0.88f, 0.92f, 1f, a));
    static Material Water() => Pal.Glass(new Color(0.62f, 0.82f, 1f, 0.45f));

    // ─── vaso de agua ───
    public static Transform Glass(Transform p, Vector3 pos, float fill = 0.75f)
    {
        var g = U.Empty(p, "vaso", pos).transform;
        Turn(g, "glass_outer", new[] { new Vector2(0.001f, 0.002f), new Vector2(0.03f, 0.002f), new Vector2(0.034f, 0.012f), new Vector2(0.042f, 0.11f), new Vector2(0.044f, 0.12f) }, Gl(), Vector3.zero);
        Turn(g, "glass_water", new[] { new Vector2(0.001f, 0.012f), new Vector2(0.028f, 0.012f), new Vector2(0.040f, 0.012f + 0.1f * fill), new Vector2(0.001f, 0.012f + 0.1f * fill) }, Water(), Vector3.zero);
        return g;
    }
    // ─── taza con asa y té ───
    public static Transform Mug(Transform p, Vector3 pos, Color c)
    {
        var g = U.Empty(p, "taza", pos).transform; var m = Pal.Lit(c, 0.75f);
        Turn(g, "mug", new[] { new Vector2(0.001f, 0f), new Vector2(0.035f, 0f), new Vector2(0.042f, 0.012f), new Vector2(0.045f, 0.09f), new Vector2(0.044f, 0.095f), new Vector2(0.039f, 0.092f), new Vector2(0.001f, 0.01f) }, m, Vector3.zero);
        Turn(g, "tea", new[] { new Vector2(0.001f, 0.08f), new Vector2(0.040f, 0.08f) }, Pal.Lit(Pal.H("#7A4A2A"), 0.9f), Vector3.zero);
        for (int k = 0; k < 7; k++) { float a = Mathf.Lerp(-1.2f, 1.2f, k / 6f); U.Sph(g, new Vector3(0.048f + Mathf.Cos(a) * 0.026f, 0.05f + Mathf.Sin(a) * 0.027f, 0), 0.006f, m); }
        return g;
    }
    // ─── flor (rosa o margarita) ───
    public static void Flower(Transform p, Vector3 pos, Color petal, float size, bool rose, Quaternion? rot = null)
    {
        var g = U.Empty(p, rose ? "rosa" : "margarita", pos).transform; if (rot.HasValue) g.localRotation = rot.Value;
        if (rose)
        {
            for (int k = 0; k < 4; k++) { var b = U.Sph(g, new Vector3(0, k * 0.004f * size, 0), (0.026f - k * 0.0045f) * size, Pal.Lit(Color.Lerp(petal, Color.black, 0.18f - k * 0.05f), 0.35f)); b.transform.localScale = new Vector3(1, 0.8f, 1) * (0.052f - k * 0.009f) * size; }
            for (int k = 0; k < 5; k++) { float a = k * 1.2566f; var pt = U.Sph(g, new Vector3(Mathf.Cos(a) * 0.022f, -0.004f, Mathf.Sin(a) * 0.022f) * size, 0.014f, Pal.Lit(petal, 0.35f)); pt.transform.localScale = new Vector3(0.03f, 0.02f, 0.034f) * size; pt.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 25); }
        }
        else
        {
            for (int k = 0; k < 8; k++) { float a = k / 8f * Mathf.PI * 2f; var pt = U.Sph(g, new Vector3(Mathf.Cos(a) * 0.022f, 0, Mathf.Sin(a) * 0.022f) * size, 0.01f, Pal.Lit(petal, 0.3f)); pt.transform.localScale = new Vector3(0.034f, 0.006f, 0.014f) * size; pt.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0); }
            U.Sph(g, Vector3.zero, 0.011f * size, Pal.Lit(Pal.H("#FFC93C"), 0.4f));
        }
    }
    // ─── jarrón de cristal con flores y agua ───
    public static Transform FlowerVase(Transform p, Vector3 pos, int n = 7, float h = 0.24f, int seed = 1)
    {
        var g = U.Empty(p, "florero", pos).transform; var rnd = new System.Random(seed); var stem = Pal.Lit(Pal.H("#3F7A52"), 0.3f);
        Turn(g, "vase_glass", new[] { new Vector2(0.001f, 0.002f), new Vector2(0.045f, 0.002f), new Vector2(0.05f, 0.02f), new Vector2(0.065f, 0.08f), new Vector2(0.05f, 0.14f), new Vector2(0.036f, 0.17f), new Vector2(0.042f, 0.185f) }, Gl(0.32f), Vector3.zero);
        Turn(g, "vase_water", new[] { new Vector2(0.001f, 0.012f), new Vector2(0.044f, 0.012f), new Vector2(0.06f, 0.07f), new Vector2(0.001f, 0.11f) }, Water(), Vector3.zero);
        Color[] cols = { Pal.H("#D8365E"), Pal.H("#F28DB4"), Pal.H("#FFF1F8"), Pal.H("#E8A3C4") };
        for (int i = 0; i < n; i++)
        {
            float a = i / (float)n * Mathf.PI * 2f + (float)rnd.NextDouble() * 0.5f; float lean = 0.12f + (float)rnd.NextDouble() * 0.28f; float len = h * (0.8f + (float)rnd.NextDouble() * 0.5f);
            Vector3 dir = new Vector3(Mathf.Cos(a) * lean, 1f, Mathf.Sin(a) * lean).normalized; Vector3 b0 = new Vector3(0, 0.05f, 0), tip = b0 + dir * (len + 0.1f);
            var st = U.Cyl(g, (b0 + tip) * 0.5f, 0.0035f, (tip - b0).magnitude, stem); st.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir);
            bool rose = i % 3 != 2; Flower(g, tip, cols[i % cols.Length], rose ? 1.1f : 0.9f, rose, Quaternion.FromToRotation(Vector3.up, dir));
            if (i % 2 == 0) { var lf = U.Sph(g, b0 + dir * (len * 0.55f) + new Vector3(0.02f, 0, 0), 0.01f, stem); lf.transform.localScale = new Vector3(0.05f, 0.012f, 0.022f); lf.transform.localRotation = Quaternion.Euler(0, a * 57f, 20); }
        }
        return g;
    }
    // ─── vela en frasco con llama ───
    public static Transform CandleJar(Transform p, Vector3 pos, bool lit = true)
    {
        var g = U.Empty(p, "vela", pos).transform;
        Turn(g, "jar", new[] { new Vector2(0.001f, 0.001f), new Vector2(0.04f, 0.001f), new Vector2(0.042f, 0.01f), new Vector2(0.042f, 0.085f), new Vector2(0.04f, 0.09f) }, Gl(0.35f), Vector3.zero);
        Turn(g, "wax", new[] { new Vector2(0.001f, 0.004f), new Vector2(0.037f, 0.004f), new Vector2(0.037f, 0.06f), new Vector2(0.001f, 0.06f) }, Pal.Lit(Pal.H("#F7E3D2"), 0.3f), Vector3.zero);
        U.Cyl(g, new Vector3(0, 0.067f, 0), 0.0015f, 0.014f, Pal.Lit(Color.black, 0.2f));
        if (lit) { var f = U.Sph(g, new Vector3(0, 0.082f, 0), 0.008f, Pal.Glow(Pal.H("#FFB45C"), 3f)); f.transform.localScale = new Vector3(0.014f, 0.026f, 0.014f); U.Lamp(g, new Vector3(0, 0.1f, 0), Pal.H("#FFB060"), 0.35f, 1.6f); }
        return g;
    }
    // ─── pila de libros ───
    public static Transform Books(Transform p, Vector3 pos, int n, float yaw, bool standing = false)
    {
        var g = U.Empty(p, "libros", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        Color[] cs = { Pal.H("#7A2C5C"), Pal.H("#C98AB2"), Pal.H("#3F5A8C"), Pal.H("#E8C77A"), Pal.H("#8E4FD6") }; float y = 0;
        for (int i = 0; i < n; i++)
        {
            float t = 0.032f + 0.01f * (i % 3), w = 0.15f - 0.008f * i, l = 0.21f - 0.006f * i; var cover = Pal.Lit(cs[i % cs.Length], 0.35f);
            var bk = U.Empty(g, "libro", new Vector3((i % 2 == 0 ? 0.004f : -0.006f), y + t / 2, 0)).transform; bk.localRotation = Quaternion.Euler(0, i * 9 - 8, 0);
            B(bk, Vector3.zero, new Vector3(w, t, l), cover); B(bk, new Vector3(0, 0, 0.004f), new Vector3(w - 0.012f, t - 0.008f, l), Pal.Lit(Pal.Paper, 0.1f));
            B(bk, new Vector3(-w / 2 + 0.002f, 0, 0), new Vector3(0.006f, t + 0.002f, l + 0.004f), cover); B(bk, new Vector3(0, t / 2 + 0.0005f, -l * 0.25f), new Vector3(w * 0.5f, 0.001f, 0.012f), Pal.Lit(Pal.Gold, 0.8f));
            y += t;
        }
        return g;
    }
    // ─── despertador de campanas ───
    public static Transform Clock(Transform p, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "reloj", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0); var gold = Pal.Lit(Pal.Gold, 0.8f);
        var body = U.Cyl(g, new Vector3(0, 0.06f, 0), 0.055f, 0.045f, Pal.Lit(Pal.H("#F4B6D2"), 0.6f)); body.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var face = U.Cyl(g, new Vector3(0, 0.06f, -0.024f), 0.046f, 0.004f, Pal.Lit(Pal.H("#FFF8F0"), 0.5f)); face.transform.localRotation = Quaternion.Euler(90, 0, 0);
        for (int k = 0; k < 12; k++) { float a = k / 12f * Mathf.PI * 2f; B(g, new Vector3(Mathf.Sin(a) * 0.038f, 0.06f + Mathf.Cos(a) * 0.038f, -0.027f), new Vector3(0.004f, 0.004f, 0.002f), Pal.Lit(Color.black, 0.3f)); }
        var h1 = B(g, new Vector3(0, 0.07f, -0.029f), new Vector3(0.003f, 0.028f, 0.002f), Pal.Lit(Color.black, 0.3f)); h1.transform.localPosition = new Vector3(0, 0.074f, -0.029f);
        var h2 = B(g, new Vector3(0.012f, 0.06f, -0.029f), new Vector3(0.022f, 0.003f, 0.002f), Pal.Lit(Color.black, 0.3f));
        foreach (int s in new[] { -1, 1 }) { var bell = U.Sph(g, new Vector3(s * 0.038f, 0.12f, 0), 0.02f, gold); bell.transform.localScale = new Vector3(0.04f, 0.026f, 0.04f); U.Cyl(g, new Vector3(s * 0.03f, 0.01f, 0), 0.004f, 0.02f, gold).transform.localRotation = Quaternion.Euler(0, 0, s * 25); }
        return g;
    }
    // ─── pantuflas esponjosas ───
    public static Transform Slippers(Transform p, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "pantuflas", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        for (int s = -1; s <= 1; s += 2)
        {
            var sl = U.Empty(g, "pantufla", new Vector3(s * 0.09f, 0, 0)).transform;
            YSPSSoft.Make(sl, new Vector3(0, 0.025f, 0), new Vector3(0.1f, 0.05f, 0.26f), Pal.Lit(Pal.H("#F4B6D2"), 0.15f), 0.7f, 0.2f, 0f);
            YSPSSoft.Make(sl, new Vector3(0, 0.055f, 0.05f), new Vector3(0.1f, 0.05f, 0.14f), Pal.Lit(Pal.H("#FFE3EF"), 0.1f), 0.8f, 0.35f, 0f);
            var bow = U.Sph(sl, new Vector3(0, 0.085f, 0.07f), 0.02f, Pal.Lit(Pal.H("#C2689A"), 0.4f)); bow.transform.localScale = new Vector3(0.05f, 0.025f, 0.03f);
        }
        return g;
    }
    // ─── cuadro con soporte ───
    public static Transform FramedPhoto(Transform p, Vector3 pos, Texture2D tex, float yaw, float h = 0.2f)
    {
        var g = U.Empty(p, "portarretrato", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        float w = tex != null ? h * tex.width / tex.height : h * 0.8f; var fr = Pal.Lit(Pal.Gold, 0.8f);
        var stand = U.Empty(g, "inclinado", new Vector3(0, h / 2 + 0.01f, 0)).transform; stand.localRotation = Quaternion.Euler(-12, 0, 0);
        B(stand, new Vector3(0, 0, 0.008f), new Vector3(w + 0.03f, h + 0.03f, 0.012f), fr);
        if (tex != null) U.Quad(stand, new Vector3(0, 0, -0.0f), new Vector2(w, h), Pal.Sprite(tex), Quaternion.identity);
        B(g, new Vector3(0, h * 0.4f, 0.06f), new Vector3(0.012f, h * 0.8f, 0.012f), fr).transform.localRotation = Quaternion.Euler(28, 0, 0);
        return g;
    }
    // ─── cepillo, joyero, pañuelos ───
    public static Transform Brush(Transform p, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "cepillo", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        var pad = YSPSSoft.Make(g, new Vector3(0, 0.02f, 0.06f), new Vector3(0.06f, 0.025f, 0.09f), Pal.Lit(Pal.H("#E8A3C4"), 0.5f), 0.6f, 0.2f, 0f);
        for (int i = 0; i < 12; i++) U.Cyl(g, new Vector3(-0.02f + (i % 3) * 0.02f, 0.04f, 0.025f + (i / 3) * 0.022f), 0.0025f, 0.012f, Pal.Lit(Pal.H("#FFF1F8"), 0.3f));
        U.Cyl(g, new Vector3(0, 0.02f, -0.05f), 0.014f, 0.1f, Pal.Lit(Pal.H("#C2689A"), 0.6f)).transform.localRotation = Quaternion.Euler(90, 0, 0);
        return g;
    }
    public static Transform JewelBox(Transform p, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "joyero", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        YSPSSoft.Make(g, new Vector3(0, 0.03f, 0), new Vector3(0.18f, 0.06f, 0.12f), Pal.Lit(Pal.H("#F0C6DA"), 0.5f), 0.3f, 0f, 0f);
        var lid = U.Empty(g, "tapa", new Vector3(0, 0.06f, 0.06f)).transform; lid.localRotation = Quaternion.Euler(-48, 0, 0);
        YSPSSoft.Make(lid, new Vector3(0, 0.012f, -0.06f), new Vector3(0.18f, 0.024f, 0.12f), Pal.Lit(Pal.H("#E8A3C4"), 0.5f), 0.3f, 0f, 0f);
        U.Sph(g, new Vector3(0, 0.062f, -0.03f), 0.012f, Pal.Glow(Pal.H("#FF9BD2"), 1.4f)); B(g, new Vector3(0, 0.05f, -0.062f), new Vector3(0.025f, 0.015f, 0.004f), Pal.Lit(Pal.Gold, 0.8f));
        for (int i = 0; i < 6; i++) U.Sph(g, new Vector3(-0.05f + i * 0.02f, 0.062f, 0.01f), 0.005f, Pal.Lit(Pal.H("#FFF8F0"), 0.9f));
        return g;
    }
    public static Transform Tissues(Transform p, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "panuelos", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        B(g, new Vector3(0, 0.04f, 0), new Vector3(0.22f, 0.08f, 0.11f), Pal.Lit(Pal.H("#C9B3F0"), 0.4f));
        var t = YSPSSoft.Make(g, new Vector3(0, 0.09f, 0), new Vector3(0.1f, 0.06f, 0.012f), Pal.Lit(Pal.H("#FFF8F8"), 0.1f), 0.9f, 0.3f, 0f); t.transform.localRotation = Quaternion.Euler(0, 0, 8);
        return g;
    }
    public static Transform Headphones(Transform p, Vector3 pos, float yaw)
    {
        var g = U.Empty(p, "audifonos", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0); var m = Pal.Lit(Pal.H("#F4B6D2"), 0.6f);
        for (int k = 0; k <= 12; k++) { float a = Mathf.Lerp(0, Mathf.PI, k / 12f); U.Sph(g, new Vector3(Mathf.Cos(a) * 0.075f, 0.01f + Mathf.Sin(a) * 0.08f, 0), 0.006f, m); }
        foreach (int s in new[] { -1, 1 }) { var cup = U.Cyl(g, new Vector3(s * 0.078f, 0.016f, 0), 0.03f, 0.022f, Pal.Lit(Pal.H("#E8A3C4"), 0.5f)); cup.transform.localRotation = Quaternion.Euler(0, 0, 90); }
        return g;
    }
    public static void LeanPhotos(Transform p, Vector3 pos, float yaw, int n, int seed)
    {
        var rnd = new System.Random(seed); var g = U.Empty(p, "fotos", pos).transform; g.localRotation = Quaternion.Euler(0, yaw, 0);
        for (int i = 0; i < n; i++) { var q = B(g, new Vector3(i * 0.008f, 0.04f, i * 0.03f), new Vector3(0.1f, 0.003f, 0.12f), Pal.Lit(Pal.H("#F4ECE4"), 0.2f)); q.transform.localRotation = Quaternion.Euler(0, (float)rnd.NextDouble() * 50 - 25, 0); q.transform.localPosition = new Vector3((float)rnd.NextDouble() * 0.05f, 0.002f + i * 0.004f, (float)rnd.NextDouble() * 0.05f); }
    }
}
