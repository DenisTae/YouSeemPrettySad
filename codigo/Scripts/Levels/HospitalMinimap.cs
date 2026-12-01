using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>
/// Minimapa moderno estilo GTA: radar circular que gira con la cámara (tu frente siempre arriba),
/// calles lavanda sobre fondo índigo con borde, flecha del jugador con cono de visión, objetivo con flecha
/// pegada al borde cuando está lejos, avisos rojos pulsantes de enemigos cercanos, brújula "N" y
/// mapa completo con la tecla [M].
/// </summary>
public class HospitalMinimap : MonoBehaviour
{
    const int S = 32;                 // píxeles de textura por casilla
    const float R = 150f;             // radio del radar (píxeles del canvas 1920x1080)
    const float RangeUnits = 26f;     // metros visibles hasta el borde del radar

    PlayerController pl; bool[,] floor, known; bool dirty; float dirtyT; RawImage rawMini, rawFull; float tile; Vector2Int startT, exitT; int W, H;
    Canvas canvas; Texture2D mapTex; readonly List<Sprite> sprites = new List<Sprite>();
    RectTransform mapRT, arrow, cone, exitBlip, exitEdge, northLbl, fullMapRT, fullArrow, fullExit, fullStart;
    Image ring, exitEdgeImg; Text distText; GameObject fullPanel; bool full;
    readonly RectTransform[] ecoBlips = new RectTransform[6]; readonly Image[] ecoImgs = new Image[6];
    float pxPerUnit; Color ringCalm = new Color(1f, 0.62f, 0.80f, 1f), ringHot = new Color(1f, 0.2f, 0.33f, 1f);
    const float FullTile = 44f;

    public void Init(PlayerController player, bool[,] floorGrid, float tileSize, Vector2Int start, Vector2Int exit)
    {
        pl = player; floor = floorGrid; tile = tileSize; startT = start; exitT = exit; W = floor.GetLength(0); H = floor.GetLength(1);
        pxPerUnit = R / RangeUnits; known = new bool[W, H]; Reveal(start);
        mapTex = BuildMap();
        BuildUi();
    }

    /// <summary>Marca una casilla como explorada: el mapa solo dibuja lo que ya has visto (niebla de guerra).</summary>
    public void Reveal(Vector2Int t) { if (known == null || t.x < 0 || t.y < 0 || t.x >= W || t.y >= H || !floor[t.x, t.y] || known[t.x, t.y]) return; known[t.x, t.y] = true; dirty = true; }
    bool ExitKnown => known != null && known[exitT.x, exitT.y];

    // ───────── Textura del mapa ─────────
    Texture2D BuildMap()
    {
        int tw = W * S, th = H * S; const int M = 5;
        var road = new bool[tw, th];
        for (int x = 0; x < W; x++)
            for (int y = 0; y < H; y++)
            {
                if (!known[x, y]) continue;
                bool l = x > 0 && known[x - 1, y], r = x < W - 1 && known[x + 1, y], d = y > 0 && known[x, y - 1], u = y < H - 1 && known[x, y + 1];
                for (int ly = 0; ly < S; ly++)
                    for (int lx = 0; lx < S; lx++)
                    {
                        bool inX = lx >= M && lx < S - M, inY = ly >= M && ly < S - M;
                        bool on = (inX && inY) || (inX && ly < M && d) || (inX && ly >= S - M && u) || (inY && lx < M && l) || (inY && lx >= S - M && r);
                        if (on) road[x * S + lx, y * S + ly] = true;
                    }
            }
        Color32 bg = new Color32(20, 14, 42, 255), halo = new Color32(36, 26, 70, 255), fill = new Color32(232, 218, 250, 255), edge = new Color32(160, 132, 214, 255);
        var px = new Color32[tw * th];
        for (int y = 0; y < th; y++)
            for (int x = 0; x < tw; x++)
            {
                bool on = road[x, y];
                if (on)
                {
                    bool e = !Get(road, x - 2, y, tw, th) || !Get(road, x + 2, y, tw, th) || !Get(road, x, y - 2, tw, th) || !Get(road, x, y + 2, tw, th);
                    px[y * tw + x] = e ? edge : fill;
                }
                else
                {
                    bool near = Get(road, x - 5, y, tw, th) || Get(road, x + 5, y, tw, th) || Get(road, x, y - 5, tw, th) || Get(road, x, y + 5, tw, th);
                    px[y * tw + x] = near ? halo : bg;
                }
            }
        var tex = new Texture2D(tw, th, TextureFormat.RGBA32, false) { name = "HospitalMap", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        tex.SetPixels32(px); tex.Apply(false);
        return tex;
    }
    static bool Get(bool[,] a, int x, int y, int w, int h) { return x >= 0 && y >= 0 && x < w && y < h && a[x, y]; }

    // ───────── Sprites procedurales ─────────
    Sprite Circle(int n, float inner, float soft)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n]; float c = (n - 1) * 0.5f, rad = n * 0.5f - 1f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                float a = Mathf.Clamp01((rad - d) / soft + 0.5f);
                if (inner > 0) a *= Mathf.Clamp01((d - inner) / soft + 0.5f);
                px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        t.SetPixels32(px); t.Apply(false); return Reg(Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f));
    }
    Sprite Cone()
    {
        int n = 128; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = x - (n - 1) * 0.5f, dy = y; float d = Mathf.Sqrt(dx * dx + dy * dy); float ang = Mathf.Atan2(dx, dy) * Mathf.Rad2Deg;
                float a = Mathf.Clamp01((38f - Mathf.Abs(ang)) / 5f) * Mathf.Clamp01(1f - d / n) * 0.9f;
                px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        t.SetPixels32(px); t.Apply(false); return Reg(Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0f), 100f));
    }
    static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool c = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if (((poly[i].y > p.y) != (poly[j].y > p.y)) && (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)) c = !c;
        return c;
    }
    Sprite Poly(Vector2[] pts, Color fill, Color outline, float grow)
    {
        int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        Vector2 cen = Vector2.zero; foreach (var p in pts) cen += p; cen /= pts.Length;
        var big = new Vector2[pts.Length]; for (int i = 0; i < pts.Length; i++) big[i] = cen + (pts[i] - cen) * grow;
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float a = 0, r = 0, g = 0, b = 0; int hit = 0;
                for (int sy = 0; sy < 2; sy++)
                    for (int sx = 0; sx < 2; sx++)
                    {
                        var p = new Vector2((x + 0.25f + sx * 0.5f) / n, (y + 0.25f + sy * 0.5f) / n);
                        Color col; bool ok = false; col = Color.clear;
                        if (Inside(pts, p)) { col = fill; ok = true; } else if (Inside(big, p)) { col = outline; ok = true; }
                        if (ok) { a += col.a; r += col.r; g += col.g; b += col.b; hit++; }
                    }
                if (hit == 0) { px[y * n + x] = new Color32(0, 0, 0, 0); continue; }
                px[y * n + x] = new Color32((byte)(r / hit * 255f), (byte)(g / hit * 255f), (byte)(b / hit * 255f), (byte)(a / 4f * 255f));
            }
        t.SetPixels32(px); t.Apply(false); return Reg(Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f));
    }
    Sprite Reg(Sprite s) { sprites.Add(s); return s; }

    // ───────── Interfaz ─────────
    Image Img(Transform parent, string name, Sprite sp, Color col, Vector2 size, Vector2 pos)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var im = go.AddComponent<Image>(); im.sprite = sp; im.color = col; im.raycastTarget = false;
        var rt = im.rectTransform; rt.anchorMin = rt.anchorMax = Vector2.zero; rt.pivot = new Vector2(0.5f, 0.5f); rt.sizeDelta = size; rt.anchoredPosition = pos;
        return im;
    }
    Text Label(Transform parent, string s, int size, Color col, Vector2 pos, Vector2 anchor)
    {
        var go = new GameObject("txt", typeof(RectTransform)); go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>(); t.font = U.UIFont; t.text = s; t.fontSize = size; t.color = col; t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        var o = go.AddComponent<Outline>(); o.effectColor = new Color(0.08f, 0.03f, 0.16f, 0.95f); o.effectDistance = new Vector2(2, -2);
        var rt = t.rectTransform; rt.anchorMin = rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f); rt.sizeDelta = new Vector2(500, 60); rt.anchoredPosition = pos;
        return t;
    }

    void BuildUi()
    {
        var cg = new GameObject("MinimapCanvas"); cg.transform.SetParent(transform, false);
        canvas = cg.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 8;
        var sc = cg.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;

        Sprite circle = Circle(256, 0, 1.5f), ringSp = Circle(256, 120, 1.5f);
        Sprite arrowSp = Poly(new[] { new Vector2(0.5f, 0.92f), new Vector2(0.16f, 0.1f), new Vector2(0.5f, 0.3f), new Vector2(0.84f, 0.1f) }, Color.white, new Color(0.35f, 0.12f, 0.45f, 1f), 1.22f);
        Sprite diamond = Poly(new[] { new Vector2(0.5f, 0.95f), new Vector2(0.95f, 0.5f), new Vector2(0.5f, 0.05f), new Vector2(0.05f, 0.5f) }, new Color(1f, 0.45f, 0.72f, 1f), Color.white, 1.18f);
        Sprite tri = Poly(new[] { new Vector2(0.5f, 0.95f), new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.1f) }, new Color(1f, 0.45f, 0.72f, 1f), Color.white, 1.2f);
        Sprite startSp = Poly(new[] { new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.2f), new Vector2(0.8f, 0.8f), new Vector2(0.2f, 0.8f) }, new Color(0.7f, 0.85f, 1f, 1f), Color.white, 1.2f);

        // contenedor abajo a la izquierda
        float box = 2 * (R + 14); var rootGo = new GameObject("Radar", typeof(RectTransform)); rootGo.transform.SetParent(cg.transform, false);
        var root = (RectTransform)rootGo.transform; root.anchorMin = root.anchorMax = Vector2.zero; root.pivot = Vector2.zero; root.sizeDelta = new Vector2(box, box + 40); root.anchoredPosition = new Vector2(34, 30);
        Vector2 C = new Vector2(R + 14, R + 14 + 40);

        Img(root, "sombra", circle, new Color(0, 0, 0, 0.38f), Vector2.one * (2 * R + 34), C + new Vector2(0, -5));
        ring = Img(root, "aro", circle, ringCalm, Vector2.one * (2 * R + 16), C);
        Img(root, "fondo", circle, new Color(0.08f, 0.055f, 0.165f, 1f), Vector2.one * (2 * R + 2), C);
        var maskImg = Img(root, "mascara", circle, Color.white, Vector2.one * (2 * R), C);
        var mask = maskImg.gameObject.AddComponent<Mask>(); mask.showMaskGraphic = false;

        var mgo = new GameObject("mapa", typeof(RectTransform)); mgo.transform.SetParent(maskImg.transform, false);
        var raw = mgo.AddComponent<RawImage>(); rawMini = raw; raw.texture = mapTex; raw.raycastTarget = false;
        mapRT = raw.rectTransform; mapRT.anchorMin = mapRT.anchorMax = new Vector2(0.5f, 0.5f); mapRT.sizeDelta = new Vector2(W, H) * tile * pxPerUnit;

        // aro interior fino sobre el mapa (da relieve)
        Img(root, "aro2", ringSp, new Color(1f, 1f, 1f, 0.18f), Vector2.one * (2 * R), C);

        // cono de visión + flecha de la jugadora
        var coneImg = Img(root, "cono", Cone(), new Color(1f, 0.85f, 0.95f, 0.55f), Vector2.one * (R * 1.1f), C); cone = coneImg.rectTransform; cone.pivot = new Vector2(0.5f, 0f);
        arrow = Img(root, "flecha", arrowSp, Color.white, Vector2.one * 34f, C).rectTransform;

        // objetivo
        exitBlip = Img(root, "salida", diamond, Color.white, Vector2.one * 28f, C).rectTransform;
        var ee = Img(root, "salidaBorde", tri, Color.white, Vector2.one * 28f, C); exitEdge = ee.rectTransform; exitEdgeImg = ee;
        for (int i = 0; i < ecoBlips.Length; i++)
        {
            var im = Img(root, "eco" + i, circle, new Color(1f, 0.2f, 0.33f, 1f), Vector2.one * 18f, C); ecoImgs[i] = im; ecoBlips[i] = im.rectTransform; im.gameObject.SetActive(false);
        }
        northLbl = Label(root, "N", 28, Color.white, C, Vector2.zero).rectTransform; northLbl.sizeDelta = new Vector2(40, 40);
        distText = Label(root, "", 30, new Color(1f, 0.85f, 0.93f, 1f), new Vector2(C.x, 14), Vector2.zero);
        Label(root, "[M] mapa", 20, new Color(1f, 1f, 1f, 0.7f), new Vector2(C.x, -10), Vector2.zero);

        // mapa completo
        fullPanel = new GameObject("MapaCompleto", typeof(RectTransform)); fullPanel.transform.SetParent(cg.transform, false);
        var fr = (RectTransform)fullPanel.transform; fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = fr.offsetMax = Vector2.zero;
        var dim = fullPanel.AddComponent<Image>(); dim.color = new Color(0.05f, 0.02f, 0.11f, 0.84f); dim.raycastTarget = false;
        var fgo = new GameObject("mapaGrande", typeof(RectTransform)); fgo.transform.SetParent(fullPanel.transform, false);
        var fraw = fgo.AddComponent<RawImage>(); rawFull = fraw; fraw.texture = mapTex; fraw.raycastTarget = false;
        fullMapRT = fraw.rectTransform; fullMapRT.anchorMin = fullMapRT.anchorMax = new Vector2(0.5f, 0.5f); fullMapRT.sizeDelta = new Vector2(W, H) * FullTile;
        var fo = fgo.AddComponent<Outline>(); fo.effectColor = new Color(1f, 0.62f, 0.8f, 1f); fo.effectDistance = new Vector2(4, -4);
        fullStart = FullIcon(fgo.transform, startSp, 26f); fullExit = FullIcon(fgo.transform, diamond, 36f); fullArrow = FullIcon(fgo.transform, arrowSp, 40f);
        var title = Label(fullPanel.transform, "HOSPITAL SAN ÉCO", 56, new Color(1f, 0.7f, 0.86f, 1f), new Vector2(0, -80), new Vector2(0.5f, 1f));
        var hint = Label(fullPanel.transform, "Tú = flecha blanca   ·   Solo se dibuja lo que ya exploraste   ·   [M] cerrar", 30, Color.white, new Vector2(0, 70), new Vector2(0.5f, 0f));
        fullPanel.SetActive(false);
    }

    RectTransform FullIcon(Transform parent, Sprite sp, float size)
    {
        var go = new GameObject("icono", typeof(RectTransform)); go.transform.SetParent(parent, false);
        var im = go.AddComponent<Image>(); im.sprite = sp; im.raycastTarget = false;
        var rt = im.rectTransform; rt.anchorMin = rt.anchorMax = Vector2.zero; rt.pivot = new Vector2(0.5f, 0.5f); rt.sizeDelta = Vector2.one * size; return rt;
    }

    Vector2 Radar(Vector3 w, Vector3 p, float yawDeg)
    {
        float s = Mathf.Sin(yawDeg * Mathf.Deg2Rad), c = Mathf.Cos(yawDeg * Mathf.Deg2Rad); Vector3 d = w - p;
        return new Vector2(d.x * c - d.z * s, d.x * s + d.z * c) * pxPerUnit;
    }

    void Update()
    {
        if (pl == null || canvas == null) return;
        if (dirty && Time.unscaledTime > dirtyT) { dirty = false; dirtyT = Time.unscaledTime + 0.35f; var old = mapTex; mapTex = BuildMap(); rawMini.texture = mapTex; rawFull.texture = mapTex; if (old != null) Destroy(old); }
        bool hide = UIManager.I != null && UIManager.I.Modal;
        canvas.enabled = !hide; if (hide) return;
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame) { full = !full; fullPanel.SetActive(full); }

        Vector3 p = pl.transform.position; float yaw = pl.yaw; float t = Time.unscaledTime;
        float u = (p.x / tile + 0.5f) / W, v = (p.z / tile + 0.5f) / H;
        mapRT.pivot = new Vector2(u, v); mapRT.anchoredPosition = Vector2.zero; mapRT.localRotation = Quaternion.Euler(0, 0, yaw);

        // brújula
        float sy = Mathf.Sin(yaw * Mathf.Deg2Rad), cy = Mathf.Cos(yaw * Mathf.Deg2Rad);
        northLbl.anchoredPosition = new Vector2(R + 14 - sy * (R + 22), R + 14 + 40 + cy * (R + 22));

        // objetivo
        Vector3 ex = HospitalScene.Center(exitT); Vector2 ep = Radar(ex, p, yaw); float pulse = 1f + 0.16f * Mathf.Sin(t * 6f);
        Vector2 C = new Vector2(R + 14, R + 14 + 40);
        bool ek = ExitKnown;
        if (!ek) { exitBlip.gameObject.SetActive(false); exitEdge.gameObject.SetActive(false); }
        else if (ep.magnitude <= R - 14f) { exitBlip.gameObject.SetActive(true); exitEdge.gameObject.SetActive(false); exitBlip.anchoredPosition = C + ep; exitBlip.localScale = Vector3.one * pulse; }
        else
        {
            exitBlip.gameObject.SetActive(false); exitEdge.gameObject.SetActive(true);
            Vector2 n = ep.normalized; exitEdge.anchoredPosition = C + n * (R - 10f); exitEdge.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(n.y, n.x) * Mathf.Rad2Deg - 90f); exitEdge.localScale = Vector3.one * pulse;
        }
        float distExit = Vector3.Distance(new Vector3(p.x, 0, p.z), ex);
        distText.text = ek ? "SALIDA  " + Mathf.RoundToInt(distExit) + " m" : "SALIDA  ???";

        // enemigos
        float nearest = 999f; int k = 0;
        foreach (var e in HEnemy.All)
        {
            if (e == null || !e.gameObject.activeInHierarchy) continue;
            float dist = Vector3.Distance(new Vector3(e.transform.position.x, 0, e.transform.position.z), new Vector3(p.x, 0, p.z)); if (dist < nearest) nearest = dist;
            if (k >= ecoBlips.Length) continue;
            Vector2 rp = Radar(e.transform.position, p, yaw);
            if (rp.magnitude > R - 9f) continue;
            ecoImgs[k].gameObject.SetActive(true); ecoBlips[k].anchoredPosition = C + rp;
            float pu = 1f + 0.35f * Mathf.Abs(Mathf.Sin(t * (2f + 6f * Mathf.Clamp01(1f - dist / RangeUnits)))); ecoBlips[k].localScale = Vector3.one * pu;
            k++;
        }
        for (int i = k; i < ecoBlips.Length; i++) ecoImgs[i].gameObject.SetActive(false);
        float threat = Mathf.Clamp01(1f - (nearest - 4f) / 18f);
        ring.color = Color.Lerp(ringCalm, ringHot, threat * (0.6f + 0.4f * Mathf.Abs(Mathf.Sin(t * 5f))));

        // mapa completo
        if (full)
        {
            Vector2 sz = new Vector2(W, H) * FullTile;
            fullArrow.anchoredPosition = new Vector2(u * sz.x, v * sz.y); fullArrow.localRotation = Quaternion.Euler(0, 0, -yaw);
            fullExit.gameObject.SetActive(ek); fullExit.anchoredPosition = new Vector2((ex.x / tile + 0.5f) / W * sz.x, (ex.z / tile + 0.5f) / H * sz.y); fullExit.localScale = Vector3.one * pulse;
            Vector3 st = HospitalScene.Center(startT); fullStart.anchoredPosition = new Vector2((st.x / tile + 0.5f) / W * sz.x, (st.z / tile + 0.5f) / H * sz.y);
        }
    }

    void OnDestroy()
    {
        if (mapTex != null) Destroy(mapTex);
        foreach (var s in sprites) if (s != null) { if (s.texture != null) Destroy(s.texture); Destroy(s); }
    }
}
