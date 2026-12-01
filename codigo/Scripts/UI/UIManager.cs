using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Canvas persistente (Canvas + RectTransform + EventSystem, 16:9). Todo el HUD se construye con estos ayudantes.</summary>
public class UIManager : MonoBehaviour
{
    public static UIManager I;
    public Canvas canvas; public RectTransform hudRoot;
    Image fade, damage, memBg; RawImage memImg, chromR, chromC, redVig, scanL; Text memText; int memIdx; RectTransform subBox; Text subName, subText, prompt, hint;
    GameObject notePanel, journalPanel, pausePanel, settingsPanel, gameOverPanel, instrPanel, creditsPanel, titleCard;
    Text noteTitle, noteBody, journalBody, goReason; RawImage notePhoto; GameObject settingsReturn;
    float hintT; Coroutine subCo, dmgCo;
    public Sprite heartSprite, keySprite;
    public bool ExtraModal;   // lo usan los rompecabezas y menús propios

    public bool Modal => ExtraModal || Active(notePanel) || Active(journalPanel) || Active(pausePanel) || Active(settingsPanel) || Active(gameOverPanel) || Active(instrPanel) || Active(creditsPanel);
    static bool Active(GameObject g) => g != null && g.activeSelf;
    public static readonly Color Panel = new Color(0.12f, 0.06f, 0.2f, 0.92f);

    // ───────── Fábricas de UI ─────────
    public static RectTransform R(GameObject g, Vector4 a) { var r = g.GetComponent<RectTransform>(); if (r == null) r = g.AddComponent<RectTransform>(); r.anchorMin = new Vector2(a.x, a.y); r.anchorMax = new Vector2(a.z, a.w); r.offsetMin = r.offsetMax = Vector2.zero; return r; }
    public static Image Img(Transform p, Color c, Vector4 a, string n = "img") { var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(p, false); R(g, a); var i = g.AddComponent<Image>(); i.color = c; return i; }
    public static Text Txt(Transform p, string s, int size, Color c, TextAnchor al, Vector4 a, bool outline = true)
    {
        var g = new GameObject("txt", typeof(RectTransform)); g.transform.SetParent(p, false); R(g, a); var t = g.AddComponent<Text>();
        t.font = U.UIFont; t.text = s; t.fontSize = size; t.color = c; t.alignment = al; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        if (outline) { var o = g.AddComponent<Outline>(); o.effectColor = new Color(0.08f, 0.01f, 0.16f, 0.92f); o.effectDistance = new Vector2(2.2f, -2.2f); var o2 = g.AddComponent<Outline>(); o2.effectColor = new Color(0.08f, 0.01f, 0.16f, 0.6f); o2.effectDistance = new Vector2(-1.6f, 1.6f); }
        return t;
    }
    static Sprite patchSprite;
    // Parche bordado rosa pastel con borde de fieltro y puntada (estilo "the cure")
    static Sprite MakePatch()
    {
        if (patchSprite != null) return patchSprite;
        const int W = 160, H = 80; const float rad = 20f;
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var felt = new Color(0.72f, 0.77f, 0.92f); var pink = new Color(0.96f, 0.66f, 0.74f); var pink2 = new Color(0.93f, 0.58f, 0.68f); var thread = new Color(0.80f, 0.42f, 0.55f);
        var px = new Color[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            float qx = Mathf.Abs(x + .5f - W / 2f) - (W / 2f - rad), qy = Mathf.Abs(y + .5f - H / 2f) - (H / 2f - rad);
            float d = Mathf.Min(Mathf.Max(qx, qy), 0f) + new Vector2(Mathf.Max(qx, 0), Mathf.Max(qy, 0)).magnitude - rad; // <0 dentro
            Color c;
            if (d > 0.5f) c = new Color(0, 0, 0, 0);
            else if (d > -5f) { c = felt; if (d > -0.5f) c.a = Mathf.Clamp01(0.5f - d); }
            else
            {
                c = ((x + y) / 3) % 2 == 0 ? pink : pink2;            // sarga diagonal
                if (d < -8.5f && d > -10.5f && ((x + y) / 5) % 2 == 0) c = thread; // puntada
            }
            px[y * W + x] = c;
        }
        tex.SetPixels(px); tex.Apply();
        patchSprite = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(30, 30, 30, 30));
        return patchSprite;
    }
    static Sprite cardSprite;
    // Tarjeta de interfaz: fondo ciruela, borde rosa y puntada lavanda (mismo estilo que los parches de los botones)
    static Sprite MakeCard()
    {
        if (cardSprite != null) return cardSprite;
        const int W = 96, H = 96; const float rad = 22f;
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var fill = new Color(0.13f, 0.05f, 0.21f, 0.94f); var edge = new Color(1f, 0.58f, 0.80f, 1f); var stitch = new Color(0.82f, 0.72f, 0.99f, 0.7f); var px = new Color[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            float qx = Mathf.Abs(x + .5f - W / 2f) - (W / 2f - rad), qy = Mathf.Abs(y + .5f - H / 2f) - (H / 2f - rad);
            float d = Mathf.Min(Mathf.Max(qx, qy), 0f) + new Vector2(Mathf.Max(qx, 0), Mathf.Max(qy, 0)).magnitude - rad;
            Color c;
            if (d > 0.5f) c = new Color(0, 0, 0, 0);
            else if (d > -4f) { c = edge; if (d > -0.5f) c.a = Mathf.Clamp01(0.5f - d); }
            else { c = fill; if (d < -8.5f && d > -10.5f && ((x + y) / 4) % 2 == 0) c = stitch; }
            px[y * W + x] = c;
        }
        tex.SetPixels(px); tex.Apply();
        cardSprite = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(30, 30, 30, 30));
        return cardSprite;
    }
    /// <summary>Panel con marco (tarjeta) para menús y HUD. No recibe clics.</summary>
    public static Image Card(Transform p, Vector4 a, string n = "tarjeta", float alpha = 1f)
    {
        var im = Img(p, new Color(1, 1, 1, alpha), a, n); im.sprite = MakeCard(); im.type = Image.Type.Sliced; im.raycastTarget = false; return im;
    }
    /// <summary>Título de panel con una línea rosa debajo.</summary>
    public static Text PanelTitle(Transform p, string s, int size, Vector4 a)
    {
        var t = Txt(p, s, size, Pal.Pink, TextAnchor.MiddleCenter, a); var ln = Img(p, new Color(1f, 0.55f, 0.78f, 0.9f), new Vector4(a.x + (a.z - a.x) * 0.3f, a.y - 0.008f, a.z - (a.z - a.x) * 0.3f, a.y - 0.004f), "linea"); ln.raycastTarget = false; return t;
    }
    static int animIdx;
    public static Button Btn(Transform p, string label, Vector4 a, System.Action onClick, int size = 34)
    {
        var im = Img(p, Color.white, a, "btn_" + label); im.sprite = MakePatch(); im.type = Image.Type.Sliced; var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im;
        var cb = b.colors; cb.normalColor = Color.white; cb.highlightedColor = new Color(1f, 0.88f, 0.95f); cb.pressedColor = new Color(0.85f, 0.7f, 0.8f); cb.selectedColor = Color.white; b.colors = cb;
        var ink = new Color(0.30f, 0.05f, 0.22f);   // ciruela oscuro: se lee limpio sobre el parche rosa
        var t = Txt(im.transform, label, Mathf.RoundToInt(size * 1.45f), ink, TextAnchor.MiddleCenter, new Vector4(0.06f, 0.04f, 0.94f, 0.96f), false);
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 16; t.resizeTextMaxSize = Mathf.RoundToInt(size * 1.45f); t.fontStyle = FontStyle.Bold;
        var ol = t.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(1f, 0.9f, 0.95f, 0.55f); ol.effectDistance = new Vector2(1.2f, -1.2f);   // halo claro fino, sin borde grueso
        b.onClick.AddListener(() => { if (AudioManager.I) AudioManager.I.Sfx("click", 0.8f); onClick?.Invoke(); });
        var an = im.gameObject.AddComponent<PatchAnim>(); an.delay = (animIdx++ % 7) * 0.09f;
        return b;
    }
    public static Slider Sld(Transform p, Vector4 a, float v, System.Action<float> cb)
    {
        var g = new GameObject("slider", typeof(RectTransform)); g.transform.SetParent(p, false); R(g, a); var s = g.AddComponent<Slider>();
        Img(g.transform, new Color(0.2f, 0.1f, 0.3f), new Vector4(0, 0.35f, 1, 0.65f), "bg");
        var fa = new GameObject("fillArea", typeof(RectTransform)); fa.transform.SetParent(g.transform, false); R(fa, new Vector4(0, 0.35f, 1, 0.65f));
        var fill = Img(fa.transform, Pal.PinkHot, new Vector4(0, 0, 1, 1), "fill");
        var ha = new GameObject("handleArea", typeof(RectTransform)); ha.transform.SetParent(g.transform, false); R(ha, new Vector4(0, 0, 1, 1));
        var h = Img(ha.transform, Color.white, new Vector4(0, 0, 0, 1), "handle"); h.rectTransform.sizeDelta = new Vector2(26, 0);
        s.fillRect = fill.rectTransform; s.handleRect = h.rectTransform; s.targetGraphic = h; s.direction = Slider.Direction.LeftToRight; s.minValue = 0; s.maxValue = 1; s.value = v;
        s.onValueChanged.AddListener(x => cb(x)); return s;
    }
    static Sprite ToSprite(Texture2D t) => Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));

    // ───────── Construcción ─────────
    void Awake()
    {
        if (I != null) { Destroy(this); return; }
        I = this;
        var cg = new GameObject("Canvas"); cg.transform.SetParent(transform, false); canvas = cg.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
        var sc = cg.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
        cg.AddComponent<GraphicRaycaster>();
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem)); es.transform.SetParent(transform, false);
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }
        heartSprite = ToSprite(new Tex(64, 64, new Color(0, 0, 0, 0)).Heart(32, 26, 18, Color.white).Make());
        keySprite = ToSprite(new Tex(64, 64, new Color(0, 0, 0, 0)).Ring(18, 44, 12, 6, Color.white).Rect(26, 40, 56, 46, Color.white).Rect(46, 28, 52, 42, Color.white).Rect(36, 30, 41, 42, Color.white).Make());
        var hg = new GameObject("HUD", typeof(RectTransform)); hg.transform.SetParent(cg.transform, false); hudRoot = R(hg, new Vector4(0, 0, 1, 1));
        fade = Img(cg.transform, Color.black, new Vector4(0, 0, 1, 1), "fade"); fade.raycastTarget = false; fade.color = new Color(0, 0, 0, 1);
        damage = Img(cg.transform, new Color(0.7f, 0.1f, 0.5f, 0), new Vector4(0, 0, 1, 1), "damage"); damage.raycastTarget = false;
        memBg = Img(cg.transform, new Color(0.14f, 0.03f, 0.2f, 0), new Vector4(0, 0, 1, 1), "memBg"); memBg.raycastTarget = false;
        var mg = new GameObject("memory", typeof(RectTransform)); mg.transform.SetParent(cg.transform, false); R(mg, new Vector4(-0.03f, -0.03f, 1.03f, 1.03f)); memImg = mg.AddComponent<RawImage>(); memImg.raycastTarget = false; memImg.color = new Color(1, 1, 1, 0);
        chromR = MemChild(mg.transform, "cromaR"); chromC = MemChild(mg.transform, "cromaC");
        memText = Txt(mg.transform, "", 58, Color.white, TextAnchor.LowerCenter, new Vector4(0.08f, 0.07f, 0.92f, 0.3f)); memText.color = new Color(1, 1, 1, 0);
        redVig = new GameObject("viñetaRoja", typeof(RectTransform)).AddComponent<RawImage>(); redVig.transform.SetParent(cg.transform, false); R(redVig.gameObject, new Vector4(0, 0, 1, 1)); redVig.texture = RadialTex(); redVig.raycastTarget = false; redVig.color = new Color(0.8f, 0.02f, 0.1f, 0);
        scanL = new GameObject("lineasTV", typeof(RectTransform)).AddComponent<RawImage>(); scanL.transform.SetParent(cg.transform, false); R(scanL.gameObject, new Vector4(0, 0, 1, 1)); scanL.texture = ScanTex(); scanL.uvRect = new Rect(0, 0, 1, 90); scanL.raycastTarget = false; scanL.color = new Color(1, 1, 1, 0);
        prompt = Txt(cg.transform, "", 34, Color.white, TextAnchor.MiddleCenter, new Vector4(0.3f, 0.2f, 0.7f, 0.28f));
        BuildSubtitles(cg.transform);
        hint = Txt(cg.transform, "", 30, Pal.Pink, TextAnchor.MiddleCenter, new Vector4(0.33f, 0.79f, 0.78f, 0.885f));
        BuildNote(cg.transform); BuildJournal(cg.transform); BuildPause(cg.transform); BuildSettings(cg.transform); BuildGameOver(cg.transform); BuildInstructions(cg.transform); BuildCredits(cg.transform);
    }

    RawImage MemChild(Transform p, string n) { var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(p, false); R(g, new Vector4(0, 0, 1, 1)); var r = g.AddComponent<RawImage>(); r.raycastTarget = false; r.color = new Color(1, 1, 1, 0); return r; }
    static Texture2D radialTex, scanTex;
    static Texture2D RadialTex()
    {
        if (radialTex != null) return radialTex;
        var t = new Texture2D(64, 36, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < 36; y++) for (int x = 0; x < 64; x++) { float dx = x / 63f * 2 - 1, dy = y / 35f * 2 - 1; t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((dx * dx + dy * dy) * 0.95f - 0.08f))); }
        t.Apply(); return radialTex = t;
    }
    static Texture2D ScanTex()
    {
        if (scanTex != null) return scanTex;
        var t = new Texture2D(2, 4, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
        for (int y = 0; y < 4; y++) for (int x = 0; x < 2; x++) t.SetPixel(x, y, y < 2 ? new Color(0, 0, 0, 0.55f) : new Color(0, 0, 0, 0));
        t.Apply(); return scanTex = t;
    }
    /// <summary>Coloca el recuerdo a pantalla casi completa respetando la proporción de la imagen.</summary>
    void LayoutMem(Texture tx)
    {
        float ta = tx.width / (float)tx.height, sa = Screen.width / (float)Mathf.Max(1, Screen.height); float hf = 0.94f, wf = hf * ta / sa; if (wf > 0.96f) { wf = 0.96f; hf = wf * sa / ta; }
        R(memImg.gameObject, new Vector4(0.5f - wf / 2, 0.5f - hf / 2, 0.5f + wf / 2, 0.5f + hf / 2));
    }

    void BuildSubtitles(Transform p)
    {
        var im = Img(p, new Color(0.07f, 0.02f, 0.13f, 0.85f), new Vector4(0.12f, 0.05f, 0.88f, 0.2f), "subs"); subBox = im.rectTransform; im.raycastTarget = false;
        subName = Txt(subBox, "", 32, Pal.Pink, TextAnchor.UpperLeft, new Vector4(0.02f, 0.62f, 0.5f, 0.98f));
        subText = Txt(subBox, "", 40, Color.white, TextAnchor.MiddleCenter, new Vector4(0.02f, 0.02f, 0.98f, 0.68f));
        subBox.gameObject.SetActive(false);
    }
    GameObject Overlay(Transform p, string n, Color c) { var im = Img(p, c, new Vector4(0, 0, 1, 1), n); var g = im.gameObject; g.SetActive(false); return g; }
    void BuildNote(Transform p)
    {
        notePanel = Overlay(p, "note", new Color(0, 0, 0, 0.75f)); var paper = Img(notePanel.transform, Pal.Paper, new Vector4(0.28f, 0.1f, 0.72f, 0.9f), "paper"); paper.raycastTarget = false;
        noteTitle = Txt(paper.transform, "", 40, Pal.Violet, TextAnchor.MiddleCenter, new Vector4(0.05f, 0.88f, 0.95f, 0.98f), false);
        var ph = new GameObject("photo", typeof(RectTransform)); ph.transform.SetParent(paper.transform, false); R(ph, new Vector4(0.2f, 0.55f, 0.8f, 0.87f)); notePhoto = ph.AddComponent<RawImage>(); notePhoto.gameObject.SetActive(false);
        noteBody = Txt(paper.transform, "", 34, new Color(0.18f, 0.1f, 0.25f), TextAnchor.UpperLeft, new Vector4(0.08f, 0.1f, 0.92f, 0.86f), false);
        Txt(paper.transform, "[Esc] o clic para cerrar", 24, new Color(0.4f, 0.3f, 0.5f), TextAnchor.LowerCenter, new Vector4(0, 0.01f, 1, 0.08f), false);
        Btn(notePanel.transform, "Cerrar", new Vector4(0.44f, 0.02f, 0.56f, 0.08f), CloseNote, 28);
    }
    void BuildJournal(Transform p)
    {
        journalPanel = Overlay(p, "journal", new Color(0.04f, 0.01f, 0.09f, 0.9f)); Card(journalPanel.transform, new Vector4(0.07f, 0.02f, 0.93f, 0.99f));
        PanelTitle(journalPanel.transform, "REGISTRO DE RECUERDOS", 48, new Vector4(0.1f, 0.88f, 0.9f, 0.98f));
        journalBody = Txt(journalPanel.transform, "", 28, Color.white, TextAnchor.UpperLeft, new Vector4(0.1f, 0.12f, 0.9f, 0.86f), false);
        Btn(journalPanel.transform, "Cerrar (J)", new Vector4(0.42f, 0.03f, 0.58f, 0.09f), () => journalPanel.SetActive(false), 28);
    }
    void BuildPause(Transform p)
    {
        pausePanel = Overlay(p, "pause", new Color(0.03f, 0.01f, 0.08f, 0.8f)); var t = pausePanel.transform; Card(t, new Vector4(0.29f, 0.15f, 0.71f, 0.93f));
        PanelTitle(t, "PAUSA", 70, new Vector4(0.3f, 0.75f, 0.7f, 0.9f));
        Btn(t, "Reanudar", new Vector4(0.38f, 0.6f, 0.62f, 0.7f), () => GameController.I.SetPaused(false));
        Btn(t, "Reiniciar capítulo", new Vector4(0.38f, 0.47f, 0.62f, 0.57f), () => GameController.I.RestartChapter());
        Btn(t, "Ajustes", new Vector4(0.38f, 0.34f, 0.62f, 0.44f), () => ShowSettings(pausePanel));
        Btn(t, "Volver al menú", new Vector4(0.38f, 0.21f, 0.62f, 0.31f), () => GameController.I.ToMenu());
    }
    void BuildSettings(Transform p)
    {
        settingsPanel = Overlay(p, "settings", new Color(0.04f, 0.01f, 0.09f, 0.9f)); var t = settingsPanel.transform; var gc = GameController.I; Card(t, new Vector4(0.13f, 0.03f, 0.87f, 0.98f));
        PanelTitle(t, "AJUSTES", 60, new Vector4(0.3f, 0.84f, 0.7f, 0.96f));
        string[] names = { "Música", "Efectos", "Voces" }; System.Action<float>[] cbs = { v => { gc.VolMusic = v; gc.SaveSettings(); }, v => { gc.VolSfx = v; gc.SaveSettings(); }, v => { gc.VolVoice = v; gc.SaveSettings(); } };
        float[] vals = { gc.VolMusic, gc.VolSfx, gc.VolVoice };
        for (int i = 0; i < 3; i++) { float y = 0.74f - i * 0.1f; Txt(t, names[i], 34, Color.white, TextAnchor.MiddleRight, new Vector4(0.2f, y, 0.4f, y + 0.07f)); Sld(t, new Vector4(0.42f, y, 0.8f, y + 0.07f), vals[i], cbs[i]); }
        ToggleBtn(t, "Reducir destellos", 0.42f, () => gc.ReduceFlash, v => { gc.ReduceFlash = v; gc.SaveSettings(); });
        ToggleBtn(t, "Reducir vibración de cámara", 0.32f, () => gc.ReduceShake, v => { gc.ReduceShake = v; gc.SaveSettings(); });
        ToggleBtn(t, "Subtítulos", 0.22f, () => gc.Subtitles, v => { gc.Subtitles = v; gc.SaveSettings(); });
        Btn(t, "Volver", new Vector4(0.4f, 0.06f, 0.6f, 0.14f), () => { settingsPanel.SetActive(false); if (settingsReturn) settingsReturn.SetActive(true); });
    }
    void ToggleBtn(Transform t, string label, float y, System.Func<bool> get, System.Action<bool> set)
    {
        Button b = null; Text tx = null;
        System.Action refresh = () => tx.text = label + ": " + (get() ? "Sí" : "No");
        b = Btn(t, label, new Vector4(0.3f, y, 0.7f, y + 0.08f), () => { set(!get()); refresh(); }, 30); tx = b.GetComponentInChildren<Text>(); refresh();
    }
    void BuildGameOver(Transform p)
    {
        gameOverPanel = Overlay(p, "gameover", new Color(0.08f, 0, 0.12f, 0.85f)); var t = gameOverPanel.transform; Card(t, new Vector4(0.2f, 0.2f, 0.8f, 0.9f));
        PanelTitle(t, "GAME OVER", 90, new Vector4(0.2f, 0.65f, 0.8f, 0.85f));
        goReason = Txt(t, "", 34, Color.white, TextAnchor.MiddleCenter, new Vector4(0.2f, 0.55f, 0.8f, 0.65f));
        Btn(t, "Reintentar capítulo", new Vector4(0.36f, 0.4f, 0.64f, 0.5f), () => GameController.I.RestartChapter());
        Btn(t, "Volver al menú", new Vector4(0.36f, 0.27f, 0.64f, 0.37f), () => GameController.I.ToMenu());
    }
    void BuildInstructions(Transform p)
    {
        instrPanel = Overlay(p, "instr", new Color(0.04f, 0.01f, 0.09f, 0.92f)); var t = instrPanel.transform; Card(t, new Vector4(0.06f, 0.03f, 0.94f, 0.98f));
        PanelTitle(t, "INSTRUCCIONES", 56, new Vector4(0.2f, 0.87f, 0.8f, 0.98f));
        string s = "WASD / Flechas ... Mover · Mouse ... Mirar, seleccionar\nE ... Interactuar (diario, notas, puertas, mecanismos)   ·   J ... Registro de recuerdos\nClic izquierdo ... Lanzar el dado (Nivel 1) y arrastrar piezas\nF ... Linterna (Nivel 2)   ·   Shift ... Correr (Nivel 2)\nA / D ... Cambiar de carril (Nivel 3)   ·   Espacio / ↑ ... Saltar   ·   Ctrl / ↓ ... Deslizarse\nW / ↑ ... Acelerar (Nivel 4)   ·   S / ↓ ... Frenar   ·   A / D ... Girar   ·   Espacio ... Derrapar\nEsc ... Pausar o reanudar\n\nCada capítulo empieza con 3 vidas. Si las pierdes, el capítulo se reinicia.";
        Txt(t, s, 31, Color.white, TextAnchor.UpperLeft, new Vector4(0.1f, 0.18f, 0.9f, 0.85f), false);
        Btn(t, "Volver", new Vector4(0.4f, 0.05f, 0.6f, 0.13f), () => instrPanel.SetActive(false));
    }
    void BuildCredits(Transform p)
    {
        creditsPanel = Overlay(p, "credits", new Color(0.04f, 0.01f, 0.09f, 0.92f)); var t = creditsPanel.transform; Card(t, new Vector4(0.06f, 0.03f, 0.94f, 0.98f));
        PanelTitle(t, "CRÉDITOS", 56, new Vector4(0.2f, 0.87f, 0.8f, 0.98f));
        Txt(t, "YOU SEEM PRETTY SAD\n\nDiseño de juego, narrativa y dirección: tú\nProgramación y arte procedural: equipo de desarrollo\n\nMúsica de referencia: canciones de Olivia Rodrigo (uso personal / prototipo).\nPara publicar, sustituye estos archivos por música original o con licencia\n(carpeta Assets/Resources/Audio).\n\nGracias por acompañar a Arivelle.", 32, Color.white, TextAnchor.UpperCenter, new Vector4(0.1f, 0.2f, 0.9f, 0.85f), false);
        Btn(t, "Volver", new Vector4(0.4f, 0.05f, 0.6f, 0.13f), () => creditsPanel.SetActive(false));
    }

    // ───────── API ─────────
    public void ShowInstructions() { instrPanel.SetActive(true); }
    public void ShowCredits() { creditsPanel.SetActive(true); }
    public void ShowSettings(GameObject returnTo) { settingsReturn = returnTo; if (returnTo) returnTo.SetActive(false); settingsPanel.SetActive(true); }
    public void ShowSettingsFromMenu() { settingsReturn = null; settingsPanel.SetActive(true); }
    public void ShowPause(bool on) { pausePanel.SetActive(on); if (!on) { settingsPanel.SetActive(false); } }
    public void ShowGameOver(string why) { goReason.text = string.IsNullOrEmpty(why) ? "El Eco te alcanzó." : why; gameOverPanel.SetActive(true); }
    public void HidePanels() { foreach (var g in new[] { notePanel, journalPanel, pausePanel, settingsPanel, gameOverPanel, instrPanel, creditsPanel }) if (g) g.SetActive(false); ExtraModal = false; }
    public bool CloseTopModal()
    {
        if (Active(notePanel)) { CloseNote(); return true; }
        if (Active(journalPanel)) { journalPanel.SetActive(false); return true; }
        if (Active(settingsPanel)) { settingsPanel.SetActive(false); if (settingsReturn) settingsReturn.SetActive(true); return true; }
        if (Active(instrPanel)) { instrPanel.SetActive(false); return true; }
        if (Active(creditsPanel)) { creditsPanel.SetActive(false); return true; }
        return false;
    }
    public void OnSceneLoaded() { NewHud(); SetPrompt(null); HideSubtitle(); ExtraModal = false; hint.text = ""; if (titleCard) Destroy(titleCard); }
    public RectTransform NewHud() { foreach (Transform c in hudRoot) Destroy(c.gameObject); return hudRoot; }

    public IEnumerator Fade(float to, float dur)
    {
        float from = fade.color.a, t = 0; while (t < dur) { t += Time.unscaledDeltaTime; fade.color = new Color(0, 0, 0, Mathf.Lerp(from, to, t / dur)); yield return null; }
        fade.color = new Color(0, 0, 0, to);
    }
    public void Damage() { if (dmgCo != null) StopCoroutine(dmgCo); dmgCo = StartCoroutine(DmgRoutine()); }
    IEnumerator DmgRoutine()
    {
        float k = GameController.I.ReduceFlash ? 0.35f : 1f; StartCoroutine(Fx.Glitch(0.7f)); float t = 0;
        // Flashback de terror: recuerdo a pantalla completa con cortes rápidos, colores saturados, separación cromática, líneas de TV y música saturada
        memIdx = (memIdx + 1 + Random.Range(0, YSPSMemories.Count - 1)) % YSPSMemories.Count;
        var finalTex = YSPSMemories.Get(memIdx); memImg.texture = finalTex; chromR.texture = finalTex; chromC.texture = finalTex; LayoutMem(finalTex);
        memText.text = YSPSMemories.Captions[Random.Range(0, YSPSMemories.Captions.Length)];
        if (AudioManager.I) AudioManager.I.Saturate(2.2f);
        Color capCol = YSPSMemories.CaptionColor(memIdx);
        const float dur = 2.2f; float shake = GameController.I.ReduceShake ? 0.2f : 1f; var rt = memImg.rectTransform; float cut = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime; float e = Mathf.Clamp01(t / dur);
            float a = e < 0.06f ? e / 0.06f : (e > 0.78f ? (1 - e) / 0.22f : 1f); a *= 0.97f * Mathf.Lerp(0.55f, 1f, k);
            // cortes rápidos entre recuerdos al empezar; después se queda el elegido
            cut -= Time.unscaledDeltaTime;
            if (e < 0.32f && cut <= 0f) { cut = 0.07f; var rtex = YSPSMemories.Get(Random.Range(0, YSPSMemories.Count)); memImg.texture = rtex; chromR.texture = rtex; chromC.texture = rtex; LayoutMem(rtex); }
            else if (e >= 0.32f && memImg.texture != finalTex) { memImg.texture = finalTex; chromR.texture = finalTex; chromC.texture = finalTex; LayoutMem(finalTex); }
            float zoom = 1.02f + 0.05f * e; float pulse = 1f + Mathf.Sin(t * 24f) * 0.014f * shake;
            rt.localScale = new Vector3(pulse * zoom, pulse * zoom, 1); rt.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 37f) * 1.6f * shake * (1 - e));
            rt.anchoredPosition = new Vector2(Mathf.Sin(t * 53f) * 14f, Mathf.Cos(t * 47f) * 10f) * shake * (1 - e * 0.6f);
            bool blink = Random.value < 0.07f * k;   // parpadeo oscuro / negativo
            memImg.color = blink ? new Color(0.35f, 0.1f, 0.3f, a) : new Color(1f, 1f - 0.15f * Mathf.Sin(t * 30f) * shake, 1f, a);
            float off = (7f + 22f * Mathf.Abs(Mathf.Sin(t * 9f))) * k * a; chromR.rectTransform.anchoredPosition = new Vector2(off, 0); chromC.rectTransform.anchoredPosition = new Vector2(-off, 0);
            chromR.color = new Color(1f, 0.1f, 0.2f, 0.45f * a); chromC.color = new Color(0.1f, 1f, 1f, 0.38f * a);
            memBg.color = blink ? new Color(0.9f, 0.05f, 0.25f, a * 0.95f) : new Color(0.14f, 0.03f, 0.2f, a * 0.95f);
            memText.color = new Color(capCol.r, capCol.g, capCol.b, Mathf.Clamp01(a * 1.3f));
            redVig.color = new Color(0.85f, 0.02f, 0.12f, a * 0.85f * (0.7f + 0.3f * Mathf.Sin(t * 14f))); scanL.color = new Color(1, 1, 1, a * 0.6f); scanL.uvRect = new Rect(0, t * 0.8f, 1, 90);
            damage.color = new Color(0.95f, 0.05f, 0.55f, Mathf.Max(0, 1 - t / 0.5f) * 0.55f * k);
            Fx.FlashbackGrade(a * k); Fx.Chroma(Mathf.Clamp01(a * 1.4f) * k);
            yield return null;
        }
        memImg.color = new Color(1, 1, 1, 0); memBg.color = new Color(0, 0, 0, 0); memText.color = new Color(1, 1, 1, 0); rt.localScale = Vector3.one; rt.localRotation = Quaternion.identity; rt.anchoredPosition = Vector2.zero; damage.color = new Color(0, 0, 0, 0);
        chromR.color = chromC.color = new Color(1, 1, 1, 0); redVig.color = new Color(1, 0, 0, 0); scanL.color = new Color(1, 1, 1, 0); Fx.FlashbackEnd();
    }
    public void SetPrompt(string s) { prompt.text = s ?? ""; }
    public void Hint(string s, float sec = 4f) { hint.text = s; hintT = sec; }
    void Update()
    {
        if (hintT > 0) { hintT -= Time.unscaledDeltaTime; if (hintT <= 0) hint.text = ""; }
        if (Inp.Pressed(K.J) && GameController.I.CurrentScene.StartsWith("Bedroom") && !Active(noteWait)) ToggleJournal();
    }
    GameObject noteWait;

    public void Subtitle(Who w, string text)
    {
        if (!GameController.I.Subtitles && w != Who.Eco) return;
        subBox.gameObject.SetActive(true);
        subName.text = w == Who.Ari ? "Arivelle" : w == Who.Eco ? "El Eco" : "";
        subName.color = w == Who.Eco ? Pal.Lav : Pal.Pink;
        subText.text = w == Who.Eco ? "<i>" + text + "</i>" : text; subText.supportRichText = true;
        subText.color = w == Who.Eco ? new Color(0.82f, 0.7f, 1f) : Color.white;
    }
    public void HideSubtitle() { subBox.gameObject.SetActive(false); }
    /// <summary>Subtítulo de señal sonora o efecto, p. ej. [crujido de asfalto].</summary>
    public void Cue(string s, float sec = 2.2f) { Hint("[" + s + "]", sec); }

    public void ShowNote(NoteData n)
    {
        notePanel.SetActive(true); noteTitle.text = n.title;
        if (n.photo) { notePhoto.gameObject.SetActive(true); notePhoto.texture = PuzzleArt.Polaroid(); noteBody.rectTransform.anchorMin = new Vector2(0.08f, 0.1f); noteBody.rectTransform.anchorMax = new Vector2(0.92f, 0.52f); noteBody.text = n.back; }
        else { notePhoto.gameObject.SetActive(false); noteBody.rectTransform.anchorMin = new Vector2(0.08f, 0.1f); noteBody.rectTransform.anchorMax = new Vector2(0.92f, 0.86f); noteBody.text = n.text; }
    }
    public void CloseNote() { notePanel.SetActive(false); }
    public void ToggleJournal()
    {
        if (journalPanel.activeSelf) { journalPanel.SetActive(false); return; }
        var sb = new System.Text.StringBuilder(); int c = 0;
        foreach (var n in NarrativeManager.AllNotes()) if (NarrativeManager.I.Has(n.id)) { c++; sb.AppendLine("• " + n.title.ToUpper()); sb.AppendLine((n.photo ? n.back : n.text) + "\n"); }
        journalBody.text = c == 0 ? "Aún no has encontrado ningún recuerdo.\nExplora la habitación: examina notas, fotografías y objetos con E." : sb.ToString();
        journalPanel.SetActive(true);
    }

    /// <summary>Apertura de nivel estilo videoclip casero: barras de cine, "REC" parpadeando con timecode, título manuscrito que se escribe y parche bordado con el subtítulo.</summary>
    public IEnumerator TitleCard(string big, string small, float dur = 3f)
    {
        dur = Mathf.Max(dur + 1.4f, 4.4f);
        var g = Img(canvas.transform, new Color(0.07f, 0.01f, 0.12f, 0), new Vector4(0, 0, 1, 1), "title"); titleCard = g.gameObject; g.raycastTarget = false;
        string pre = "", name = big; int dot = big.IndexOf('·'); if (dot > 0) { pre = big.Substring(0, dot).Trim(); name = big.Substring(dot + 1).Trim(); }
        var top = Img(g.transform, Color.black, new Vector4(0, 1, 1, 1), "barTop"); var bot = Img(g.transform, Color.black, new Vector4(0, 0, 1, 0), "barBot"); top.raycastTarget = bot.raycastTarget = false;
        var rec = Txt(g.transform, "● REC", 34, new Color(1f, 0.25f, 0.35f), TextAnchor.MiddleLeft, new Vector4(0.04f, 0.9f, 0.3f, 0.97f)); var tc = Txt(g.transform, "00:00:00", 30, Color.white, TextAnchor.MiddleRight, new Vector4(0.7f, 0.9f, 0.96f, 0.97f));
        var preT = Txt(g.transform, pre, 54, Pal.Lav, TextAnchor.MiddleCenter, new Vector4(0.1f, 0.64f, 0.9f, 0.74f));
        var nameT = Txt(g.transform, "", 190, Pal.Pink, TextAnchor.MiddleCenter, new Vector4(0.03f, 0.4f, 0.97f, 0.66f)); nameT.resizeTextForBestFit = true; nameT.resizeTextMinSize = 60; nameT.resizeTextMaxSize = 190; nameT.gameObject.AddComponent<UIWobble>().amp = 4f;
        var line = Img(g.transform, new Color(1f, 0.55f, 0.78f, 0.95f), new Vector4(0.5f, 0.395f, 0.5f, 0.4f), "linea"); line.raycastTarget = false;
        var patch = Img(g.transform, Color.white, new Vector4(0.24f, 0.24f, 0.76f, 0.34f), "parche"); patch.sprite = MakePatch(); patch.type = Image.Type.Sliced; patch.raycastTarget = false;
        var subT = Txt(patch.transform, small, 46, new Color(0.30f, 0.05f, 0.22f), TextAnchor.MiddleCenter, new Vector4(0.04f, 0, 0.96f, 1), false); subT.resizeTextForBestFit = true; subT.resizeTextMinSize = 18; subT.resizeTextMaxSize = 46; subT.fontStyle = FontStyle.Bold;
        StartCoroutine(Fx.Glitch(0.45f)); if (AudioManager.I) AudioManager.I.Sfx("sparkle", 0.35f, 0.9f);
        float t = 0; bool skipped = false;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            if (!skipped && t > 1.2f && t < dur - 0.8f && (Inp.Pressed(K.Enter) || Inp.Click)) { skipped = true; t = dur - 0.8f; }
            float inA = Mathf.Clamp01(t / 0.6f), outA = Mathf.Clamp01((dur - t) / 0.7f), al = Mathf.Min(inA, outA); float bar = 0.13f * U.Ease(Mathf.Min(t / 0.7f, (dur - t) / 0.7f));
            g.color = new Color(0.07f, 0.01f, 0.12f, 0.62f * al); top.rectTransform.anchorMin = new Vector2(0, 1 - bar); bot.rectTransform.anchorMax = new Vector2(1, bar);
            rec.color = new Color(1f, 0.25f, 0.35f, al * (Mathf.FloorToInt(t * 2) % 2 == 0 ? 1f : 0.25f)); tc.color = new Color(1, 1, 1, al * 0.9f); tc.text = "00:00:" + Mathf.FloorToInt(t).ToString("00") + ":" + Mathf.FloorToInt((t % 1f) * 24).ToString("00");
            int n = Mathf.Clamp(Mathf.FloorToInt((t - 0.5f) / 0.09f), 0, name.Length); nameT.text = name.Substring(0, n); nameT.color = new Color(Pal.Pink.r, Pal.Pink.g, Pal.Pink.b, al);
            preT.color = new Color(Pal.Lav.r, Pal.Lav.g, Pal.Lav.b, al * Mathf.Clamp01((t - 0.2f) / 0.4f));
            float lw = U.Ease(Mathf.Clamp01((t - 0.5f - name.Length * 0.09f) / 0.5f)) * 0.3f; line.rectTransform.anchorMin = new Vector2(0.5f - lw, 0.395f); line.rectTransform.anchorMax = new Vector2(0.5f + lw, 0.4f); line.color = new Color(1f, 0.55f, 0.78f, al);
            float pk = Mathf.Clamp01((t - 1.3f) / 0.5f); float back = 1f + 2.70158f * Mathf.Pow(pk - 1f, 3) + 1.70158f * Mathf.Pow(pk - 1f, 2); patch.rectTransform.localScale = Vector3.one * Mathf.Max(0.001f, back) * (pk > 0 ? 1f : 0f);
            patch.color = new Color(1, 1, 1, al); subT.color = new Color(0.30f, 0.05f, 0.22f, al);
            yield return null;
        }
        Destroy(titleCard);
    }

    // ───────── Widgets de HUD reutilizables ─────────
    public Image[] LivesWidget(RectTransform hud)
    {
        var hearts = new Image[GameController.MaxLives];
        Card(hud, new Vector4(0.012f, 0.905f, 0.138f, 0.985f), "vidas");
        for (int i = 0; i < hearts.Length; i++) { var im = Img(hud, Pal.PinkHot, new Vector4(0.026f + i * 0.037f, 0.918f, 0.058f + i * 0.037f, 0.972f), "life" + i); im.sprite = heartSprite; im.preserveAspect = true; hearts[i] = im; }
        System.Action<int> upd = l => { for (int i = 0; i < hearts.Length; i++) if (hearts[i]) hearts[i].color = i < l ? Pal.PinkHot : new Color(0.3f, 0.2f, 0.35f, 0.6f); };
        GameController.I.LivesChanged -= lastLivesCb; lastLivesCb = upd; GameController.I.LivesChanged += upd; upd(GameController.I.Lives);
        return hearts;
    }
    System.Action<int> lastLivesCb = l => { };
    public Text HudText(RectTransform hud, string s, Vector4 a, int size = 30, TextAnchor al = TextAnchor.UpperLeft) => Txt(hud, s, size, Color.white, al, a);
    public Image HudBar(RectTransform hud, Vector4 a, Color c)
    { var bg = Img(hud, new Color(0.06f, 0.02f, 0.1f, 0.85f), a, "barbg"); var ol = bg.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(1f, 0.58f, 0.8f, 0.9f); ol.effectDistance = new Vector2(2f, -2f); return Img(hud, c, a, "bar"); }
    /// <summary>Ajusta el relleno (0..1) de una barra creada con HudBar usando las mismas anchors.</summary>
    public static void SetBar(Image bar, Vector4 a, float v) { bar.rectTransform.anchorMax = new Vector2(Mathf.Lerp(a.x, a.z, Mathf.Clamp01(v)), a.w); }
}


/// <summary>Animación de los botones-parche: entrada con rebote, respiración suave, y al pasar el ratón se agrandan, se deslizan y se menean.</summary>
public class PatchAnim : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float delay; bool hover, down; float t, seed, hv; RectTransform rt;
    void Awake() { rt = (RectTransform)transform; seed = Random.value * 6.28f; }
    void OnEnable() { t = 0; hv = 0; }
    public void OnPointerEnter(PointerEventData e) { hover = true; if (AudioManager.I) AudioManager.I.Sfx("click", 0.18f, 1.7f); }
    public void OnPointerExit(PointerEventData e) { hover = false; down = false; }
    public void OnPointerDown(PointerEventData e) { down = true; }
    public void OnPointerUp(PointerEventData e) { down = false; }
    void Update()
    {
        float dt = Time.unscaledDeltaTime; t += dt; hv = Mathf.MoveTowards(hv, hover ? 1f : 0f, dt * 7f);
        float k = Mathf.Clamp01((t - delay) / 0.5f); float e1 = k - 1f; float back = 1f + 2.70158f * e1 * e1 * e1 + 1.70158f * e1 * e1;
        float sc = Mathf.Max(0f, back) * (1f + 0.075f * hv) * (down ? 0.95f : 1f) * (1f + 0.012f * Mathf.Sin(t * 2.1f + seed));
        rt.localScale = new Vector3(sc, sc, 1f);
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.6f + seed) * 0.5f + hv * Mathf.Sin(t * 13f) * 1.4f);
        rt.anchoredPosition = new Vector2(hv * 18f - (1f - Mathf.Clamp01(back)) * 170f, Mathf.Sin(t * 1.3f + seed) * 2.5f);
    }
}

/// <summary>Balanceo suave (flotar y girar un poco) para títulos y adornos de la interfaz.</summary>
public class UIWobble : MonoBehaviour
{
    public float amp = 5f, rot = 0.8f, speed = 1f; float t, seed; RectTransform rt;
    void Awake() { rt = (RectTransform)transform; seed = Random.value * 6.28f; }
    void Update()
    {
        t += Time.unscaledDeltaTime * speed;
        rt.anchoredPosition = new Vector2(Mathf.Sin(t * 0.9f + seed) * amp * 0.6f, Mathf.Sin(t * 1.3f + seed) * amp);
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 0.8f + seed) * rot);
    }
}
