using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Diario 3D de Arivelle: un libro de verdad. Cerrado: tapa morada con el listón rosa. Al abrirlo la tapa gira sobre el lomo
/// hacia la izquierda y quedan DOS mitades (bloque de hojas izquierdo y derecho) con renglones de tinta; después las hojas
/// se voltean una a una con su sonido de papel.
/// </summary>
public class YSPSDiaryBook : MonoBehaviour
{
    const float SpineX = -0.175f;
    const float SheetT = 0.0015f, BlockTop = 0.054f, Closed = 0.075f, OpenY = 0.015f;
    Transform lidHinge; readonly List<Transform> sheets = new List<Transform>();
    public bool IsOpen { get; private set; }

    static Material M(string hex, float s = 0.3f) => Pal.Lit(Pal.H(hex), s);
    static Transform Box(Transform p, string n, Vector3 pos, Vector3 size, Material m, bool col = false)
    { var g = U.Box(p, pos, size, m, col); g.name = n; return g.transform; }

    // Renglones de tinta (perpendiculares al lomo) sobre una cara de hoja; "ySign" = +1 cara superior, -1 inferior
    static void Rules(Transform p, float cx, float y, bool left)
    {
        var ink = M("#B9A58C", 0.05f);
        for (int i = 0; i < 12; i++)
        {
            float z = Mathf.Lerp(-0.17f, 0.17f, i / 11f); float len = (i == 0 ? 0.12f : (i % 5 == 4 ? 0.18f : 0.25f));
            Box(p, "linea", new Vector3(cx, y, z), new Vector3(len, 0.0006f, 0.0045f), ink);
        }
        // margen rosa a un lado del lomo, como un cuaderno
        Box(p, "margen", new Vector3(cx - 0.15f, y, 0), new Vector3(0.0035f, 0.0006f, 0.4f), M("#E7A0B8", 0.05f));
    }

    public static void Build(BedroomBuilder room, Transform d)
    {
        if (d == null) return;
        // conservar sólo la tapa decorada del kit; el resto se rehace como libro
        Transform oldLid = d.Find("tapa_delantera");
        foreach (var kd in d.GetComponentsInChildren<KitDiaryLid>(true)) Destroy(kd);
        foreach (Transform c in new List<Transform>(GetKids(d))) if (c != oldLid) Destroy(c.gameObject);
        room.pages.Clear();
        var bk = d.gameObject.AddComponent<YSPSDiaryBook>(); bk.Construct(d, oldLid);
    }
    static IEnumerable<Transform> GetKids(Transform d) { foreach (Transform c in d) yield return c; }

    void Construct(Transform d, Transform oldLid)
    {
        var cover = M("#2C1646", 0.5f); var pgs = M("#EFE2D0", 0.15f); var sheetM = M("#F6EBDC", 0.12f); var rib = M("#C0243F", 0.45f);
        // tapa trasera (con collider para que el diario siga siendo interactuable)
        Box(d, "tapa_trasera", new Vector3(0, 0.015f, 0), new Vector3(0.35f, 0.03f, 0.47f), cover, true);
        Box(d, "lomo_trasero", new Vector3(SpineX - 0.004f, 0.03f, 0), new Vector3(0.012f, 0.06f, 0.47f), M("#1E0D33", 0.5f));
        // bloque derecho (hojas que quedan)
        var R = Box(d, "bloque_der", new Vector3(-0.005f, 0.042f, 0), new Vector3(0.33f, 0.024f, 0.45f), pgs, true);
        for (int i = 0; i < 4; i++) Box(R, "canto", new Vector3(0.0f, (i - 1.5f) * 0.2f, 0.0f), new Vector3(1.002f, 0.04f, 1.002f), M("#CDBBA2", 0.1f));
        Rules(d, 0.0f - 0.005f, BlockTop + 0.0004f, false);
        // bloque izquierdo (hojas ya volteadas) — espejo respecto al lomo
        float lx = 2 * SpineX + 0.005f;
        var L = Box(d, "bloque_izq", new Vector3(lx, 0.042f, 0), new Vector3(0.33f, 0.024f, 0.45f), pgs, true);
        L.gameObject.SetActive(false);
        // listón marcapáginas colgando del lomo
        Box(d, "marcapaginas", new Vector3(-0.07f, BlockTop + 0.0012f, 0.12f), new Vector3(0.012f, 0.0012f, 0.36f), rib);

        // hojas (bisagra en el lomo, cara con renglones por ambos lados)
        for (int i = 0; i < 4; i++)
        {
            var h = U.Empty(d, "hoja_" + i, new Vector3(SpineX + 0.005f, BlockTop + SheetT * (i + 0.5f), 0)).transform;
            var s = Box(h, "papel", new Vector3(0.162f, 0, 0), new Vector3(0.325f, SheetT, 0.448f), sheetM);
            Rules(h, 0.162f, SheetT * 0.5f + 0.0004f, false);
            Rules(h, 0.162f, -SheetT * 0.5f - 0.0004f, true);
            sheets.Add(h);
        }
        // tapa delantera con bisagra en el lomo
        lidHinge = U.Empty(d, "tapa_bisagra", new Vector3(SpineX, Closed, 0)).transform;
        if (oldLid != null) { oldLid.SetParent(lidHinge, false); oldLid.localPosition = new Vector3(-SpineX, 0, 0); oldLid.localRotation = Quaternion.identity; foreach (var r in oldLid.GetComponentsInChildren<Renderer>(true)) r.enabled = true; }
        else Box(lidHinge, "portada", new Vector3(-SpineX, 0, 0), new Vector3(0.355f, 0.03f, 0.475f), cover);
        // el interior de la tapa (guarda rosa) queda visible al abrir: está en la cara de abajo de la tapa
        Box(lidHinge, "guarda", new Vector3(-SpineX, -0.0155f, 0), new Vector3(0.34f, 0.002f, 0.46f), M("#F29BBE", 0.3f));
        leftBlock = L;
    }
    Transform leftBlock;

    /// <summary>Abre la tapa y voltea las hojas (≈ 3 s).</summary>
    public IEnumerator Open()
    {
        if (IsOpen) yield break; IsOpen = true;
        AudioManager.I.Sfx("paper", 0.9f, 0.7f);
        yield return U.Tween(1.1f, k => { lidHinge.localRotation = Quaternion.Euler(0, 0, 180f * k); lidHinge.localPosition = new Vector3(SpineX, Mathf.Lerp(Closed, OpenY, k) + Mathf.Sin(k * Mathf.PI) * 0.05f, 0); });
        if (leftBlock != null) leftBlock.gameObject.SetActive(true);
        for (int n = 0; n < sheets.Count; n++)
        {
            int i = sheets.Count - 1 - n; var h = sheets[i]; float y0 = h.localPosition.y; float y1 = BlockTop + SheetT * (n + 0.5f);
            AudioManager.I.Sfx("paper", 0.8f, 0.85f + n * 0.08f);
            StartCoroutine(U.Tween(0.55f, k => { h.localRotation = Quaternion.Euler(0, 0, 180f * k); h.localPosition = new Vector3(h.localPosition.x, Mathf.Lerp(y0, y1, k) + Mathf.Sin(k * Mathf.PI) * 0.04f, 0); }));
            yield return U.Wait(0.32f);
        }
        yield return U.Wait(0.3f);
    }
}
