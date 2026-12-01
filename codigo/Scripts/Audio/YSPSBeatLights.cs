using UnityEngine;
using UnityEngine.UI;

/// <summary>Luces de colores que parpadean al compás de la canción del nivel (reloj de YSPSMusic). Giran alrededor de un objetivo y cambian de color en cada tiempo.</summary>
public class YSPSBeatLights : MonoBehaviour
{
    class L { public Light light; public float ang, rad, h; public int ci; }
    Transform follow; Image wash; Color[] pal; L[] ls; float baseI, range, spin, lift; int lastBeat = -1; bool flashMode;

    public static readonly Color[] Party = { new Color(1f, 0.25f, 0.65f), new Color(0.25f, 0.9f, 1f), new Color(0.7f, 0.4f, 1f), new Color(1f, 0.85f, 0.3f) };
    public static readonly Color[] Alarm = { new Color(1f, 0.15f, 0.35f), new Color(0.3f, 0.5f, 1f) };

    /// <summary>Crea n luces de color alrededor de "follow". intensity y range en unidades de Unity; spin = giro (grados/s).</summary>
    public static YSPSBeatLights Rig(Transform follow, Color[] palette, int n = 4, float radius = 6f, float height = 3f, float intensity = 6f, float range = 16f, float spin = 40f)
    {
        var g = new GameObject("YSPS_LucesAlRitmo"); var r = g.AddComponent<YSPSBeatLights>(); r.follow = follow; r.pal = palette; r.baseI = intensity; r.range = range; r.spin = spin;
        r.ls = new L[n];
        // velo de color a pantalla completa que late con cada tiempo (se nota aunque la escena ya esté muy iluminada)
        var cg = new GameObject("velo"); cg.transform.SetParent(g.transform, false); var cv = cg.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 2;
        var ig = new GameObject("img"); ig.transform.SetParent(cg.transform, false); r.wash = ig.AddComponent<Image>(); r.wash.raycastTarget = false; r.wash.color = new Color(1, 1, 1, 0);
        var rt = r.wash.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        for (int i = 0; i < n; i++)
        {
            var go = new GameObject("luz" + i); go.transform.SetParent(g.transform, false); var l = go.AddComponent<Light>(); l.type = LightType.Point; l.range = range; l.intensity = 0f; l.shadows = LightShadows.None; l.color = palette[i % palette.Length];
            r.ls[i] = new L { light = l, ang = i * 360f / n, rad = radius, h = height, ci = i };
        }
        return r;
    }

    void LateUpdate()
    {
        if (follow == null) { Destroy(gameObject); return; }
        int b = YSPSMusic.Beat; bool newBeat = b != lastBeat; lastBeat = b; float pulse = YSPSMusic.Pulse(3.2f);
        bool paused = Time.timeScale == 0f; transform.position = follow.position;
        for (int i = 0; i < ls.Length; i++)
        {
            var l = ls[i]; if (newBeat && !paused) l.ci++;
            l.ang += spin * Time.unscaledDeltaTime * (i % 2 == 0 ? 1f : -1f);
            float a = l.ang * Mathf.Deg2Rad; l.light.transform.localPosition = new Vector3(Mathf.Cos(a) * l.rad, l.h, Mathf.Sin(a) * l.rad);
            var target = pal[l.ci % pal.Length]; l.light.color = Color.Lerp(l.light.color, target, 0.35f);
            // golpe fuerte en el primer tiempo del compás, suave en los demás
            float acc = (b % 4 == i % 4) ? 1f : 0.45f;
            l.light.intensity = baseI * 2.4f * (0.06f + 1.0f * pulse * acc);
        }
        if (wash != null)
        {
            var gc = GameController.I; float soft = (gc != null && gc.ReduceFlash) ? 0.3f : 1f; bool down = (b % 4 == 0);
            var c = pal[b % pal.Length]; c.a = paused ? 0f : 0.2f * soft * pulse * (down ? 1f : 0.6f); wash.color = c;
        }
    }
}
