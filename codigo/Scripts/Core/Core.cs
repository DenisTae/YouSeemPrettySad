using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ───────────────────────── INPUT (funciona con Input System nuevo y con el antiguo) ─────────────────────────
public enum K { W, A, S, D, E, F, J, R, Space, Ctrl, Shift, Esc, Up, Down, Left, Right, Enter, V }

public static class Inp
{
#if ENABLE_INPUT_SYSTEM
    static UnityEngine.InputSystem.Controls.ButtonControl C(K k)
    {
        var b = Keyboard.current; if (b == null) return null;
        switch (k)
        {
            case K.W: return b.wKey; case K.A: return b.aKey; case K.S: return b.sKey; case K.D: return b.dKey;
            case K.E: return b.eKey; case K.F: return b.fKey; case K.J: return b.jKey; case K.R: return b.rKey;
            case K.Space: return b.spaceKey; case K.Ctrl: return b.ctrlKey; case K.Shift: return b.shiftKey;
            case K.Esc: return b.escapeKey; case K.Enter: return b.enterKey; case K.V: return b.vKey;
            case K.Up: return b.upArrowKey; case K.Down: return b.downArrowKey;
            case K.Left: return b.leftArrowKey; case K.Right: return b.rightArrowKey;
        }
        return null;
    }
    public static bool Held(K k) { var c = C(k); return c != null && c.isPressed; }
    public static bool Pressed(K k) { var c = C(k); return c != null && c.wasPressedThisFrame; }
    public static bool Click => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    public static bool ClickHeld => Mouse.current != null && Mouse.current.leftButton.isPressed;
    public static bool ClickUp => Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
    public static Vector2 MousePos => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
    public static Vector2 MouseDelta => Mouse.current != null ? Mouse.current.delta.ReadValue() * 0.1f : Vector2.zero;
#else
    static KeyCode KC(K k)
    {
        switch (k)
        {
            case K.W: return KeyCode.W; case K.A: return KeyCode.A; case K.S: return KeyCode.S; case K.D: return KeyCode.D;
            case K.E: return KeyCode.E; case K.F: return KeyCode.F; case K.J: return KeyCode.J; case K.R: return KeyCode.R;
            case K.Space: return KeyCode.Space; case K.Ctrl: return KeyCode.LeftControl; case K.Shift: return KeyCode.LeftShift;
            case K.Esc: return KeyCode.Escape; case K.Enter: return KeyCode.Return; case K.V: return KeyCode.V;
            case K.Up: return KeyCode.UpArrow; case K.Down: return KeyCode.DownArrow;
            case K.Left: return KeyCode.LeftArrow; default: return KeyCode.RightArrow;
        }
    }
    public static bool Held(K k) => Input.GetKey(KC(k)) || (k == K.Ctrl && Input.GetKey(KeyCode.RightControl)) || (k == K.Shift && Input.GetKey(KeyCode.RightShift));
    public static bool Pressed(K k) => Input.GetKeyDown(KC(k)) || (k == K.Ctrl && Input.GetKeyDown(KeyCode.RightControl));
    public static bool Click => Input.GetMouseButtonDown(0);
    public static bool ClickHeld => Input.GetMouseButton(0);
    public static bool ClickUp => Input.GetMouseButtonUp(0);
    public static Vector2 MousePos => Input.mousePosition;
    public static Vector2 MouseDelta => new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif
    public static Vector2 Move()
    {
        float x = ((Held(K.D) || Held(K.Right)) ? 1 : 0) - ((Held(K.A) || Held(K.Left)) ? 1 : 0);
        float y = ((Held(K.W) || Held(K.Up)) ? 1 : 0) - ((Held(K.S) || Held(K.Down)) ? 1 : 0);
        return new Vector2(x, y);
    }
    public static bool Any => Pressed(K.Enter) || Pressed(K.Space) || Click;
}

// ───────────────────────── TEXTURAS PROCEDURALES ─────────────────────────
public class Tex
{
    public readonly int w, h; readonly Color[] p;
    public Tex(int w, int h, Color c) { this.w = w; this.h = h; p = new Color[w * h]; for (int i = 0; i < p.Length; i++) p[i] = c; }
    void Put(int x, int y, Color c, float a) { if (x < 0 || y < 0 || x >= w || y >= h || a <= 0) return; int i = y * w + x; p[i] = a >= 1 ? new Color(c.r, c.g, c.b, 1) : Color.Lerp(p[i], new Color(c.r, c.g, c.b, 1), a); }
    public Tex Fill(Color c) { for (int i = 0; i < p.Length; i++) p[i] = c; return this; }
    public Tex Grad(Color top, Color bot) { for (int y = 0; y < h; y++) { var c = Color.Lerp(bot, top, y / (float)(h - 1)); for (int x = 0; x < w; x++) p[y * w + x] = c; } return this; }
    public Tex Rect(float x0, float y0, float x1, float y1, Color c, float a = 1) { for (int y = Mathf.Max(0, (int)y0); y < Mathf.Min(h, (int)y1); y++) for (int x = Mathf.Max(0, (int)x0); x < Mathf.Min(w, (int)x1); x++) Put(x, y, c, a); return this; }
    public Tex Disc(float cx, float cy, float r, Color c, float soft = 1.2f, float a = 1)
    {
        for (int y = (int)(cy - r - 2); y <= cy + r + 2; y++) for (int x = (int)(cx - r - 2); x <= cx + r + 2; x++)
        { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); Put(x, y, c, Mathf.Clamp01((r - d) / soft + 0.5f) * a); }
        return this;
    }
    public Tex Ellipse(float cx, float cy, float rx, float ry, Color c, float a = 1)
    {
        for (int y = (int)(cy - ry - 2); y <= cy + ry + 2; y++) for (int x = (int)(cx - rx - 2); x <= cx + rx + 2; x++)
        { float k = Mathf.Sqrt((x - cx) * (x - cx) / (rx * rx) + (y - cy) * (y - cy) / (ry * ry)); Put(x, y, c, Mathf.Clamp01((1f - k) * Mathf.Min(rx, ry) + 0.5f) * a); }
        return this;
    }
    public Tex Ring(float cx, float cy, float r, float th, Color c)
    {
        for (int y = (int)(cy - r - th); y <= cy + r + th; y++) for (int x = (int)(cx - r - th); x <= cx + r + th; x++)
        { float d = Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r); Put(x, y, c, Mathf.Clamp01(th * 0.5f - d + 0.5f)); }
        return this;
    }
    public Tex Line(float x0, float y0, float x1, float y1, float th, Color c, float a = 1)
    {
        float len = Mathf.Max(1, Vector2.Distance(new Vector2(x0, y0), new Vector2(x1, y1)));
        for (float t = 0; t <= len; t += 0.7f) { float k = t / len; Disc(Mathf.Lerp(x0, x1, k), Mathf.Lerp(y0, y1, k), th * 0.5f, c, 1f, a); }
        return this;
    }
    public Tex Tri(float x0, float y0, float x1, float y1, float x2, float y2, Color c)
    {
        int minx = (int)Mathf.Min(x0, Mathf.Min(x1, x2)), maxx = (int)Mathf.Max(x0, Mathf.Max(x1, x2)), miny = (int)Mathf.Min(y0, Mathf.Min(y1, y2)), maxy = (int)Mathf.Max(y0, Mathf.Max(y1, y2));
        float d = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2); if (Mathf.Abs(d) < 0.001f) return this;
        for (int y = miny; y <= maxy; y++) for (int x = minx; x <= maxx; x++)
        { float a = ((y1 - y2) * (x - x2) + (x2 - x1) * (y - y2)) / d, b = ((y2 - y0) * (x - x2) + (x0 - x2) * (y - y2)) / d, g = 1 - a - b; if (a >= 0 && b >= 0 && g >= 0) Put(x, y, c, 1); }
        return this;
    }
    public Tex Heart(float cx, float cy, float s, Color c)
    {
        for (int y = (int)(cy - s * 1.2f); y <= cy + s * 1.5f; y++) for (int x = (int)(cx - s * 1.3f); x <= cx + s * 1.3f; x++)
        { float X = (x - cx) / s, Y = (y - cy) / s; float f = Mathf.Pow(X * X + Y * Y - 1, 3) - X * X * Y * Y * Y; if (f <= 0) Put(x, y, c, 1); }
        return this;
    }
    static readonly string[] DG = { "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001", "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111" };
    public Tex Digits(string s, float cx, float cy, float cell, Color c)
    {
        float tw = s.Length * 4 * cell - cell; float x0 = cx - tw / 2f;
        for (int n = 0; n < s.Length; n++) { int d = s[n] - '0'; if (d < 0 || d > 9) continue; for (int r = 0; r < 5; r++) for (int q = 0; q < 3; q++) if (DG[d][r * 3 + q] == '1') Rect(x0 + (n * 4 + q) * cell, cy + (2 - r) * cell - cell * 0.5f, x0 + (n * 4 + q + 1) * cell, cy + (3 - r) * cell - cell * 0.5f, c); }
        return this;
    }
    public Tex Noise(float amt, int seed) { var r = new System.Random(seed); for (int i = 0; i < p.Length; i++) { float n = (float)(r.NextDouble() * 2 - 1) * amt; p[i] = new Color(Mathf.Clamp01(p[i].r + n), Mathf.Clamp01(p[i].g + n), Mathf.Clamp01(p[i].b + n), p[i].a); } return this; }
    public Tex Vignette(float strength) { for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { float dx = (x / (float)w - 0.5f) * 2, dy = (y / (float)h - 0.5f) * 2; float v = Mathf.Clamp01((dx * dx + dy * dy) * 0.5f * strength); int i = y * w + x; p[i] = Color.Lerp(p[i], Color.black, v); } return this; }
    public Texture2D Make(bool point = false) { var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels(p); t.Apply(); t.wrapMode = TextureWrapMode.Clamp; t.filterMode = point ? FilterMode.Point : FilterMode.Bilinear; return t; }
    public static Texture2D SoftDot()
    {
        var t = new Texture2D(64, 64, TextureFormat.RGBA32, false); var px = new Color[64 * 64];
        for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 32f; px[y * 64 + x] = new Color(1, 1, 1, Mathf.Clamp01(1 - d) * Mathf.Clamp01(1 - d)); }
        t.SetPixels(px); t.Apply(); return t;
    }
    public static Texture2D Checker(Color a, Color b, int n = 8, int px = 16) { var t = new Tex(n * px, n * px, a); for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) if ((x + y) % 2 == 1) t.Rect(x * px, y * px, (x + 1) * px, (y + 1) * px, b); var tx = t.Noise(0.02f, 3).Make(); tx.wrapMode = TextureWrapMode.Repeat; return tx; }
    public static Texture2D Windows(int seed, Color wall, Color lit1, Color lit2)
    {
        var r = new System.Random(seed); var t = new Tex(128, 256, wall);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 8; x++) { double q = r.NextDouble(); if (q < 0.45) t.Rect(x * 16 + 3, y * 16 + 4, x * 16 + 13, y * 16 + 13, q < 0.2 ? lit1 : lit2); else t.Rect(x * 16 + 3, y * 16 + 4, x * 16 + 13, y * 16 + 13, wall * 0.55f); }
        var tx = t.Make(); tx.wrapMode = TextureWrapMode.Repeat; return tx;
    }
}

// ───────────────────────── PALETA Y MATERIALES (URP, con alternativa a Standard) ─────────────────────────
public static class Pal
{
    public static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
    public static readonly Color Pink = H("#F7B9D6"), PinkDust = H("#D98BA6"), PinkHot = H("#FF5FB8"), Lav = H("#C9B3F0"), LavSoft = H("#E6D8F8"), Mauve = H("#9A7BB5"),
        Violet = H("#6B3FA0"), VioletDeep = H("#2A1240"), Plum = H("#3B2350"), Black = H("#120A1A"), Grey = H("#8D8A9E"), Cream = H("#FFF1E0"),
        Wood = H("#4A3030"), WoodLight = H("#D9B48F"), Skin = H("#F1C8AC"), Hair = H("#7B1E19"), Navy = H("#1C2048"), Gold = H("#E8C77A"), Red = H("#D8365E"), Paper = H("#F3E6D2");

    static readonly Dictionary<(Color, float, float), Material> cache = new Dictionary<(Color, float, float), Material>();
    static readonly Dictionary<string, Material> bases = new Dictionary<string, Material>();

    public static Shader LitShader()
    {
        // Shader.Find(URP/Lit) puede devolver un shader aunque el proyecto
        // renderice con Built-in. En ese caso todo se ve magenta.
        var active = QualitySettings.renderPipeline != null
            ? QualitySettings.renderPipeline : UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
        bool urp = active != null && active.GetType().FullName.Contains("UniversalRenderPipelineAsset");
        Shader shader = urp ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
        if (shader == null) shader = Shader.Find(urp ? "Universal Render Pipeline/Simple Lit" : "Legacy Shaders/Diffuse");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        return shader;
    }
    public static Material Base(string n)
    {
        if (bases.TryGetValue(n, out var b) && b != null) return b;
        b = Resources.Load<Material>("Mats/" + n);
        Shader correct = LitShader();
        // Autorrecuperación para instalaciones antiguas con materiales URP
        // pero sin URP activo (o al revés). No reescribe el asset en disco.
        if (b == null || b.shader != correct)
        {
            b = new Material(correct);
            if (n == "_emit") { b.EnableKeyword("_EMISSION"); b.SetColor("_EmissionColor", Color.black); }
            if (n == "_glass") MakeTransparent(b);
        }
        bases[n] = b; return b;
    }
    public static void MakeTransparent(Material m)
    {
        if (m.shader.name == "Standard") { m.SetFloat("_Mode", 3); m.SetInt("_SrcBlend", 5); m.SetInt("_DstBlend", 10); m.SetInt("_ZWrite", 0); m.EnableKeyword("_ALPHABLEND_ON"); }
        else { m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 10); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); }
        m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 3000;
    }
    public static Material NewLit(Color c, float smooth = 0.2f, float emis = 0f)
    {
        var m = new Material(Base(emis > 0 ? "_emit" : "_base")); m.color = c;
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth); if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        if (emis > 0) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * emis); }
        return m;
    }
    public static Material Lit(Color c, float smooth = 0.2f, float emis = 0f)
    {
        var k = (c, smooth, emis); if (cache.TryGetValue(k, out var m) && m != null) return m;
        m = NewLit(c, smooth, emis); cache[k] = m; return m;
    }
    public static Material Glow(Color c, float k = 2.2f) => Lit(c, 0.1f, k);
    public static Material Glass(Color c) { var m = new Material(Base("_glass")); m.color = c; return m; }
    public static Material Sprite(Texture t, Color? tint = null) { var m = new Material(Shader.Find("Sprites/Default")); m.mainTexture = t; m.color = tint ?? Color.white; return m; }
    public static void TwoSided(Material m) { if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0); }
    static Material vertexMat;
    public static Material VertexMat()
    {
        if (vertexMat == null)
        {
            var sh = Shader.Find("YSPS/VertexLit"); bool urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null;
            if (sh == null || !urp) sh = Shader.Find("Sprites/Default");
            vertexMat = new Material(sh);
        }
        return vertexMat;
    }
    public static Material Textured(Texture2D t, float smooth = 0.3f, Vector2? tile = null, float emis = 0f)
    {
        var m = NewLit(Color.white, smooth, 0f); m.mainTexture = t; if (tile.HasValue) m.mainTextureScale = tile.Value;
        if (emis > 0) { m.EnableKeyword("_EMISSION"); m.SetTexture("_EmissionMap", t); m.SetColor("_EmissionColor", Color.white * emis); }
        return m;
    }
}

// ───────────────────────── UTILIDADES ─────────────────────────
public static class U
{
    static Font font;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { font = null; }
    public static Font UIFont { get {
        if (font == null)
        {
            // Letra manuscrita rizada (estilo "Olivia Rodrigo letters"): primera fuente cursiva instalada en el sistema
            // En el navegador (WebGL) no hay fuentes del sistema: se usa una letra desenfadada incluida en el juego (Comic Relief, licencia OFL)
            if (Application.platform == RuntimePlatform.WebGLPlayer) font = Resources.Load<Font>("Fonts/ComicRelief-Bold");
            if (font == null) try
            {
                var names = Font.GetOSInstalledFontNames(); string pick = null;
                foreach (var want in new[] { "ink free", "segoe print", "segoe script", "bradley hand", "lucida handwriting", "mistral", "kristen", "comic sans", "script", "hand" })
                { foreach (var n in names) if (n.ToLowerInvariant().Contains(want)) { pick = n; break; } if (pick != null) break; }
                if (pick != null) { font = Font.CreateDynamicFontFromOSFont(pick, 32); Debug.Log("YSPS fuente: " + pick); }
                else Debug.Log("YSPS: sin fuente manuscrita instalada (" + names.Length + " fuentes)");
            }
            catch (System.Exception e) { Debug.LogWarning("YSPS fuente: " + e.Message); }
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }
        return font; } }

    public static GameObject Prim(PrimitiveType t, Transform p, Vector3 pos, Vector3 scale, Material m, bool col = true, string n = null)
    {
        var g = GameObject.CreatePrimitive(t); if (n != null) g.name = n;
        g.transform.SetParent(p, false); g.transform.localPosition = pos; g.transform.localScale = scale;
        if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        YSPSVisuals.Enhance(g, t, scale, m);
        if (!col) { var c = g.GetComponent<Collider>(); if (c) Object.Destroy(c); }
        return g;
    }
    public static GameObject Box(Transform p, Vector3 pos, Vector3 size, Material m, bool col = true) => Prim(PrimitiveType.Cube, p, pos, size, m, col);
    public static GameObject Sph(Transform p, Vector3 pos, float r, Material m, bool col = false) => Prim(PrimitiveType.Sphere, p, pos, Vector3.one * r * 2, m, col);
    public static GameObject Cyl(Transform p, Vector3 pos, float r, float h, Material m, bool col = false) => Prim(PrimitiveType.Cylinder, p, pos, new Vector3(r * 2, h / 2, r * 2), m, col);
    public static GameObject Quad(Transform p, Vector3 pos, Vector2 size, Material m, Quaternion? rot = null)
    { var g = Prim(PrimitiveType.Quad, p, pos, new Vector3(size.x, size.y, 1), m, false); if (rot.HasValue) g.transform.localRotation = rot.Value; return g; }
    public static GameObject Empty(Transform p, string n, Vector3 pos) { var g = new GameObject(n); g.transform.SetParent(p, false); g.transform.localPosition = pos; return g; }
    public static Light Lamp(Transform p, Vector3 pos, Color c, float intensity, float range, LightType type = LightType.Point)
    {
        var g = new GameObject("Light"); g.transform.SetParent(p, false); g.transform.localPosition = pos; var l = g.AddComponent<Light>();
        l.type = type; l.color = c; l.intensity = intensity; l.range = range; l.shadows = LightShadows.None; return l;
    }
    public static TextMesh Label(Transform p, string txt, Vector3 pos, float size, Color c)
    {
        var g = new GameObject("Label"); g.transform.SetParent(p, false); g.transform.localPosition = pos;
        var tm = g.AddComponent<TextMesh>(); tm.text = txt; tm.fontSize = 64; tm.characterSize = size * 0.1f; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center; tm.color = c; tm.font = UIFont;
        g.AddComponent<WorldTextMaterial>().Init(tm); return tm;
    }
    public static void SetLayer(GameObject g, int layer) { g.layer = layer; foreach (Transform t in g.transform) SetLayer(t.gameObject, layer); }
    public static Camera MakeCamera(Color bg, float fov = 60, float far = 600)
    {
        var old = Camera.main;
        if (old != null)
        {
            old.gameObject.SetActive(false); old.tag = "Untagged";
            Object.Destroy(old.gameObject);
        }
        var g = new GameObject("Main Camera"); g.tag = "MainCamera"; var c = g.AddComponent<Camera>();   // el AudioListener es único y permanente (AudioManager), así el sonido nunca se corta al cambiar de cámara
        c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = bg; c.fieldOfView = fov; c.nearClipPlane = 0.1f; c.farClipPlane = far;
        return c;
    }
    public static void Ambient(Color c, Color fog, float fogDensity) { RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = Color.Lerp(c, new Color(1f, 0.86f, 0.95f), 0.32f); RenderSettings.fog = fogDensity > 0; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = fog; RenderSettings.fogDensity = fogDensity * 0.6f; RenderSettings.skybox = null; }
    public static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
    public static IEnumerator Tween(float dur, System.Action<float> f) { float t = 0; while (t < dur) { t += Time.deltaTime; f(Ease(t / dur)); yield return null; } f(1); }
    public static IEnumerator Wait(float s) { float t = 0; while (t < s) { t += Time.deltaTime; yield return null; } }
    public static float Shake => (GameController.I != null && GameController.I.ReduceShake) ? 0.25f : 1f;
    public static void Static(GameObject root) { if (root == null) return; foreach (var r in root.GetComponentsInChildren<Renderer>()) r.gameObject.isStatic = true; try { StaticBatchingUtility.Combine(root); } catch { } }
}

// Pequeño flotador para decoración ingrávida
public class Floaty : MonoBehaviour
{
    public float amp = 0.4f, speed = 0.5f, spin = 10f; Vector3 p0; float ph;
    void Start() { p0 = transform.position; ph = Random.value * 6.28f; }
    void Update() { transform.position = p0 + Vector3.up * Mathf.Sin(Time.time * speed + ph) * amp; transform.Rotate(0, spin * Time.deltaTime, 0, Space.World); }
}

// ───────────────────────── POSTPROCESO (solo si URP está instalado) ─────────────────────────
public static class Fx
{
#if UNITY_RENDER_PIPELINE_UNIVERSAL
    static UnityEngine.Rendering.Universal.ChromaticAberration chroma; static UnityEngine.Rendering.Universal.Vignette vig; static UnityEngine.Rendering.Universal.ColorAdjustments col;
#endif
    static float gSat, gExp = 0.2f; static Color gTint = Color.white;
    public static void Setup(Camera cam, float bloom = 1.1f, float vignette = 0.32f, Color? tint = null, float sat = 0f)
    {
        gSat = sat; gExp = 0.2f; gTint = tint ?? Color.white;
#if UNITY_RENDER_PIPELINE_UNIVERSAL
        var data = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam); data.renderPostProcessing = true;
        foreach (var ov in Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsSortMode.None)) if (ov != null && ov.gameObject.name == "PostFx") { ov.enabled = false; Object.Destroy(ov.gameObject); }   // un solo PostFx: el de la escena anterior no debe mezclarse
        var go = new GameObject("PostFx"); var vol = go.AddComponent<UnityEngine.Rendering.Volume>(); vol.isGlobal = true; vol.priority = 50;
        var pr = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>(); vol.profile = pr;
        var b = pr.Add<UnityEngine.Rendering.Universal.Bloom>(true); b.intensity.Override(bloom); b.threshold.Override(0.85f); b.scatter.Override(0.72f);
        vig = pr.Add<UnityEngine.Rendering.Universal.Vignette>(true); vig.intensity.Override(vignette); vig.smoothness.Override(0.5f);
        col = pr.Add<UnityEngine.Rendering.Universal.ColorAdjustments>(true); col.colorFilter.Override(tint ?? Color.white); col.saturation.Override(sat); col.postExposure.Override(0.2f); col.contrast.Override(6f);
        chroma = pr.Add<UnityEngine.Rendering.Universal.ChromaticAberration>(true); chroma.intensity.Override(0f);
        Debug.Log("YSPS Fx.Setup sat=" + sat + " volumes=" + Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsSortMode.None).Length);
#endif
    }
    /// <summary>Ajusta al vuelo el color del juego (saturación -100..100, exposición y filtro de color).</summary>
    public static void Grade(float sat, float exposure, Color tint)
    {
#if UNITY_RENDER_PIPELINE_UNIVERSAL
        Debug.Log("YSPS Fx.Grade sat=" + sat + " exp=" + exposure + " col=" + (col != null));
        if (col != null) { col.saturation.value = sat; col.postExposure.value = exposure; col.colorFilter.value = tint; }
#endif
        gSat = sat; gExp = exposure; gTint = tint;
    }
    /// <summary>Flashback de terror: sube la saturación y el brillo de toda la imagen hacia un rojo/rosa chillón (k de 0 a 1).</summary>
    public static void FlashbackGrade(float k)
    {
#if UNITY_RENDER_PIPELINE_UNIVERSAL
        if (col != null) { k = Mathf.Clamp01(k); col.saturation.value = Mathf.Lerp(gSat, 100f, k); col.postExposure.value = gExp + 0.8f * k; col.colorFilter.value = Color.Lerp(gTint, new Color(1f, 0.6f, 0.75f), 0.55f * k); }
#endif
    }
    public static void FlashbackEnd()
    {
#if UNITY_RENDER_PIPELINE_UNIVERSAL
        if (col != null) { col.saturation.value = gSat; col.postExposure.value = gExp; col.colorFilter.value = gTint; }
#endif
        Chroma(0);
    }
    public static void Chroma(float v)
    {
#if UNITY_RENDER_PIPELINE_UNIVERSAL
        if (chroma != null) chroma.intensity.value = (GameController.I != null && GameController.I.ReduceFlash) ? v * 0.3f : v;
#endif
    }
    public static IEnumerator Glitch(float dur)
    {
        float t = 0; while (t < dur) { t += Time.deltaTime; Chroma(Mathf.Sin(t / dur * Mathf.PI) * 1f); yield return null; }
        Chroma(0);
    }
}
