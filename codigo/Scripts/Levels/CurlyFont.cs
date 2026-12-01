using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ═══════════════════════════════════════════════════════════════════════════
//  Fuente rizada ("Olivia Rodrigo letters"): atlas recortado del alfabeto que dio la jugadora.
//  Soporta letras, ñ, vocales con tilde, ¡ ! ¿ ? . , : - y el corazón (♥). Los números no existen en esa fuente.
// ═══════════════════════════════════════════════════════════════════════════
public static class CurlyFont
{
    const int AW = 1024, AH = 512; public const float Cap = 76f;
    const string Data = "65,4,4,59,76,-3|66,67,4,53,75,-3|67,124,4,49,72,0|68,177,4,56,77,1|69,237,4,54,76,2|70,295,4,58,80,2|71,357,4,54,81,3|72,415,4,49,79,4|73,468,4,66,79,6|74,538,4,64,79,0|75,606,4,63,79,1|76,673,4,49,78,2|77,726,4,66,73,2|78,796,4,64,83,3|209,864,4,44,90,2|79,912,4,70,86,4|80,4,98,53,81,4|81,61,98,68,89,5|82,133,98,60,76,-3|83,197,98,51,81,-3|84,252,98,67,78,0|85,323,98,65,77,-1|86,392,98,63,80,2|87,459,98,71,79,4|88,534,98,62,79,2|89,600,98,47,99,20|90,651,98,74,78,5|97,729,98,52,37,0|98,785,98,45,70,1|99,834,98,35,39,1|100,873,98,51,74,1|101,928,98,36,40,2|102,968,98,41,68,2|103,4,201,33,69,36|104,41,201,31,77,4|105,76,201,16,54,4|106,96,201,34,87,41|107,134,201,47,51,5|108,185,201,26,71,5|109,215,201,66,42,-2|110,285,201,46,40,-1|241,335,201,30,57,0|111,369,201,44,54,0|112,417,201,63,84,46|113,484,201,57,87,47|114,545,201,28,44,2|115,577,201,36,46,2|116,617,201,40,51,3|117,661,201,46,41,3|118,711,201,37,42,4|9829,752,201,89,107,0|119,845,201,65,53,1|120,914,201,42,49,2|121,960,201,42,68,31|122,4,312,47,43,3|9786,55,312,95,85,59|63,154,312,44,76,2|191,202,312,44,76,16|33,250,312,16,76,2|161,270,312,16,76,16|46,290,312,14,14,2|44,308,312,16,26,12|58,328,312,14,60,2|45,346,312,28,12,-28|180,378,312,26,24,0";
    public struct G { public Rect uv; public float w, h, off; }
    static Dictionary<char, G> map; static Texture2D tex;
    public static Texture2D Tex { get { Init(); return tex; } }
    static void Init()
    {
        if (map != null) return; map = new Dictionary<char, G>(); tex = Resources.Load<Texture2D>("ysps_curly"); if (tex != null) { tex.filterMode = FilterMode.Bilinear; tex.wrapMode = TextureWrapMode.Clamp; }
        foreach (var e in Data.Split('|'))
        {
            var p = e.Split(','); char c = (char)int.Parse(p[0]); float x = float.Parse(p[1]), y = float.Parse(p[2]), w = float.Parse(p[3]), h = float.Parse(p[4]), off = float.Parse(p[5]);
            map[c] = new G { uv = new Rect(x / AW, 1f - (y + h) / AH, w / AW, h / AH), w = w, h = h, off = off };
        }
    }
    static readonly string Acc = "áéíóúÁÉÍÓÚ", Base = "aeiouAEIOU";
    public struct Item { public G g; public float x, y; }
    /// <summary>Coloca los glifos con la línea base en y=0 (y positiva hacia arriba). Devuelve el ancho total en px de atlas.</summary>
    public static List<Item> Layout(string s, out float width)
    {
        Init(); var list = new List<Item>(); float x = 0, sp = 5f; width = 0;
        foreach (char ch0 in s)
        {
            char ch = ch0; int ai = Acc.IndexOf(ch); if (ai >= 0) ch = Base[ai];
            if (ch == ' ') { x += 30f; continue; }
            G g; if (!map.TryGetValue(ch, out g)) { x += 24f; continue; }
            list.Add(new Item { g = g, x = x, y = -g.off });
            if (ai >= 0) { G a = map['´']; float top = -g.off + g.h; list.Add(new Item { g = a, x = x + (g.w - a.w) * 0.5f + 4f, y = top - 4f }); }
            x += g.w + sp;
        }
        width = Mathf.Max(0, x - sp); return list;
    }
}

/// <summary>Etiqueta de interfaz dibujada con la fuente rizada. Se centra y se reduce sola para caber en su rectángulo.</summary>
public class CurlyLabel : MonoBehaviour
{
    public float capPx = 80f; public Color color = Color.white; string text = ""; RectTransform rt; readonly List<RawImage> pool = new List<RawImage>(); float lastW = -1;
    public static CurlyLabel Create(Transform parent, Vector4 a, float capPx, Color c)
    {
        var go = new GameObject("Curly", typeof(RectTransform)); go.transform.SetParent(parent, false); var r = go.GetComponent<RectTransform>(); r.anchorMin = new Vector2(a.x, a.y); r.anchorMax = new Vector2(a.z, a.w); r.offsetMin = r.offsetMax = Vector2.zero;
        var l = go.AddComponent<CurlyLabel>(); l.rt = r; l.capPx = capPx; l.color = c; return l;
    }
    public string Text { get { return text; } }
    public void Set(string s) { if (s == text) return; text = s; Rebuild(); }
    public void SetColor(Color c) { color = c; foreach (var im in pool) im.color = c; }
    void Update() { if (rt != null && Mathf.Abs(rt.rect.width - lastW) > 0.5f) Rebuild(); }
    void Rebuild()
    {
        if (rt == null) rt = GetComponent<RectTransform>(); lastW = rt.rect.width; foreach (var im in pool) im.gameObject.SetActive(false);
        if (string.IsNullOrEmpty(text)) return; float w; var items = CurlyFont.Layout(text, out w); float k = capPx / CurlyFont.Cap; if (lastW > 10f && w * k > lastW * 0.96f) k = lastW * 0.96f / w;
        float x0 = -w * k * 0.5f, by = -capPx * 0.38f;
        for (int i = 0; i < items.Count; i++)
        {
            RawImage im; if (i < pool.Count) im = pool[i]; else
            {
                var g = new GameObject("g", typeof(RectTransform), typeof(RawImage)); g.transform.SetParent(transform, false); im = g.GetComponent<RawImage>(); im.raycastTarget = false; im.texture = CurlyFont.Tex;
                var o = g.AddComponent<Outline>(); o.effectColor = new Color(0.1f, 0.02f, 0.16f, 0.85f); o.effectDistance = new Vector2(2.5f, -2.5f); pool.Add(im);
            }
            var it = items[i]; im.gameObject.SetActive(true); im.color = color; im.uvRect = it.g.uv; var r = im.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.pivot = Vector2.zero; r.sizeDelta = new Vector2(it.g.w * k, it.g.h * k); r.anchoredPosition = new Vector2(x0 + it.x * k, by + it.y * k);
        }
    }
}
