using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ═════════════════════════ ESPEJO (reflexión plana real con cámara + RenderTexture) ═════════════════════════
public class MirrorSurface : MonoBehaviour
{
    Camera refl; RenderTexture rt; Material mat; public const int RealLayer = 29, ReflOnlyLayer = 30;
    public void Init(Renderer quad)
    {
        rt = new RenderTexture(1024, 576, 16); rt.name = "MirrorRT";
        var g = new GameObject("MirrorCam"); g.transform.SetParent(transform, false); refl = g.AddComponent<Camera>(); refl.targetTexture = rt; refl.enabled = false;
        refl.clearFlags = CameraClearFlags.SolidColor; refl.backgroundColor = Pal.H("#0B0618"); refl.cullingMask = ~(1 << RealLayer); refl.farClipPlane = 40;
        var sh = Shader.Find("YSPS/MirrorScreen");
        if (sh != null && UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null) { mat = new Material(sh); mat.SetTexture("_MainTex", rt); }
        else mat = Pal.Lit(Pal.H("#2B2040"), 0.95f);
        quad.sharedMaterial = mat;
    }
    void LateUpdate()
    {
        var mc = Camera.main; if (mc == null || refl == null || rt == null) return;
        Vector3 n = transform.forward, p0 = transform.position; float d = Vector3.Dot(mc.transform.position - p0, n); if (d <= 0.05f) return;
        Vector3 pos = mc.transform.position - 2 * d * n, fwd = Vector3.Reflect(mc.transform.forward, n), up = Vector3.Reflect(mc.transform.up, n);
        refl.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(fwd, up));
        refl.fieldOfView = mc.fieldOfView; refl.aspect = mc.aspect; refl.ResetProjectionMatrix();
        Matrix4x4 w2c = refl.worldToCameraMatrix; Vector3 cp = w2c.MultiplyPoint(p0 + n * 0.16f), cn = w2c.MultiplyVector(n).normalized;
        refl.projectionMatrix = refl.CalculateObliqueMatrix(new Vector4(cn.x, cn.y, cn.z, -Vector3.Dot(cp, cn)));
        refl.Render();
    }
    void OnDestroy() { if (rt) rt.Release(); }
}

/// <summary>Doble de Arivelle que vive solo en el espejo. Con "delay" no imita al instante (reflejo extraño).</summary>
public class ReflectionDouble : MonoBehaviour
{
    public Humanoid src, dbl; public float delay;
    struct S { public float t; public Vector3 p; public float yaw, sp; public Pose pose; }
    readonly Queue<S> q = new Queue<S>();
    void Update()
    {
        if (src == null || dbl == null) return;
        q.Enqueue(new S { t = Time.time, p = src.transform.position, yaw = src.transform.eulerAngles.y, sp = src.speed, pose = src.pose });
        while (q.Count > 1 && q.Peek().t < Time.time - delay) q.Dequeue();
        var s = q.Peek(); dbl.transform.SetPositionAndRotation(s.p, Quaternion.Euler(0, s.yaw, 0)); dbl.pose = s.pose; dbl.speed = s.sp;
    }
}

// ═════════════════════════ HABITACIÓN (misma geometría para menú, prólogo y epílogo) ═════════════════════════
public class BedroomBuilder
{
    public class Prop
    {
        public Transform t; public Vector3 mp, tp, ms, ts; public Quaternion mr, tr;
        public void Set(float k) { t.localPosition = Vector3.Lerp(mp, tp, k); t.localRotation = Quaternion.Slerp(mr, tr, k); t.localScale = Vector3.Lerp(ms, ts, k); }
    }
    class TintRec { public Material m; public Color cold, warm; public bool emis; }
    public GameObject root; public List<Prop> props = new List<Prop>(); readonly List<TintRec> tints = new List<TintRec>();
    public Light ceilL, lampL, moonL; public Transform diary, drawer, desk, mirrorT, window, chair, photoT, letterT, bookT, bedNote, floorNote, deskNote, mirrorNote, curtL, curtR, wardDoor, cornerEco, recordPlayer;
    public Renderer moonR; public List<GameObject> extras = new List<GameObject>(); public List<Transform> pages = new List<Transform>();
    public Light candleL; public Prop blanket, rug, clothes;
    public List<(Transform t, string id, string prompt)> extraNotes = new List<(Transform t, string id, string prompt)>();

    public Prop AddProp(Transform t, Vector3 tidyPos, Vector3 tidyEuler, Vector3? tidyScale = null)
    { var p = new Prop { t = t, mp = t.localPosition, mr = t.localRotation, ms = t.localScale, tp = tidyPos, tr = Quaternion.Euler(tidyEuler), ts = tidyScale ?? t.localScale }; props.Add(p); return p; }
    public GameObject Tinted(GameObject g, string cold, string warm, bool emis = false, float smooth = 0.25f)
    {
        var c = Pal.H(cold); var m = Pal.NewLit(c, smooth, emis ? 1f : 0f); g.GetComponent<Renderer>().sharedMaterial = m;
        YSPSVisuals.EnhanceTinted(g, m);
        tints.Add(new TintRec { m = m, cold = c, warm = Pal.H(warm), emis = emis }); return g;
    }
    public void SetWarm(float k)
    {
        foreach (var r in tints) { var c = Color.Lerp(r.cold, r.warm, k); r.m.color = c; if (r.emis) r.m.SetColor("_EmissionColor", c * 1.8f); }
    }

    public void Build(bool unused)
    {
        root = new GameObject("Bedroom"); var T = root.transform;
        // — cáscara —
        var floorG = Tinted(U.Box(T, new Vector3(0, -0.05f, 0), new Vector3(7.2f, 0.1f, 6.2f), null), "#A0777F", "#EBCFC3", false, 0.12f); YSPSRoomPlus.Carpet(floorG);
        Tinted(U.Box(T, new Vector3(0, 3.1f, 0), new Vector3(7.2f, 0.1f, 6.2f), null), "#7C7088", "#FFF1E8");
        string wc = "#A8869E", ww = "#FBDDE8";
        Tinted(U.Box(T, new Vector3(0, 1.5f, -3.1f), new Vector3(7.2f, 3.1f, 0.1f), null), wc, ww);
        Tinted(U.Box(T, new Vector3(-3.6f, 1.5f, 0), new Vector3(0.1f, 3.1f, 6.2f), null), wc, ww);
        Tinted(U.Box(T, new Vector3(3.6f, 1.5f, 0), new Vector3(0.1f, 3.1f, 6.2f), null), wc, ww);
        Tinted(U.Box(T, new Vector3(-2.2f, 1.5f, 3.1f), new Vector3(2.8f, 3.1f, 0.1f), null), wc, ww);
        Tinted(U.Box(T, new Vector3(2.2f, 1.5f, 3.1f), new Vector3(2.8f, 3.1f, 0.1f), null), wc, ww);
        Tinted(U.Box(T, new Vector3(0, 0.45f, 3.1f), new Vector3(1.6f, 0.9f, 0.1f), null), wc, ww);
        Tinted(U.Box(T, new Vector3(0, 2.8f, 3.1f), new Vector3(1.6f, 0.6f, 0.1f), null), wc, ww);
        window = U.Empty(T, "window", new Vector3(0, 1.65f, 3.05f)).transform;
        U.Box(window, Vector3.zero, new Vector3(1.7f, 0.04f, 0.06f), Pal.Lit(Pal.Plum), false).transform.localPosition = new Vector3(0, -0.8f, 0);
        U.Box(window, new Vector3(0, 0, 0), new Vector3(0.05f, 1.6f, 0.06f), Pal.Lit(Pal.Plum), false);
        U.Box(window, new Vector3(0, 0, 0), new Vector3(1.6f, 0.05f, 0.06f), Pal.Lit(Pal.Plum), false);
        // exterior: luna + horizonte
        var moon = U.Sph(T, new Vector3(-2.5f, 4.2f, 14f), 1.6f, Pal.NewLit(Pal.H("#E8E4FF"), 0.1f, 1f)); moonR = moon.GetComponent<Renderer>(); moon.name = "moon";
        var skyMat = Pal.Lit(Pal.H("#150C24")); var winMat = Pal.Glow(Pal.H("#FFC58A"), 1.6f);
        for (int i = 0; i < 16; i++) { float h = Random.Range(3f, 9f); float x = -18 + i * 2.4f; U.Box(T, new Vector3(x, h / 2 - 1, 18 + Random.Range(0, 5)), new Vector3(2f, h, 2f), skyMat, false); if (Random.value > 0.4f) U.Box(T, new Vector3(x, h - 1.5f, 16.9f), new Vector3(0.3f, 0.3f, 0.05f), winMat, false); }
        // — luces —
        ceilL = U.Lamp(T, new Vector3(0, 2.8f, 0), Pal.H("#9A6CD0"), 0.38f, 9f);
        lampL = U.Lamp(T, new Vector3(-3.0f, 1.1f, -1.42f), Pal.H("#E08AD0"), 0.5f, 5.5f);
        candleL = U.Lamp(T, new Vector3(3.0f, 1.0f, 2.3f), Pal.H("#FFB060"), 0.8f, 3f);
        var ml = new GameObject("moonlight"); ml.transform.SetParent(T, false); ml.transform.rotation = Quaternion.Euler(38, 190, 0); moonL = ml.AddComponent<Light>(); moonL.type = LightType.Directional; moonL.color = Pal.H("#8C6CFF"); moonL.intensity = 0.4f; moonL.shadows = LightShadows.None;

        BuildBed(T); BuildDesk(T); BuildMirror(T); BuildStorage(T); BuildDecor(T); BuildTidyExtras(T); BuildBeauty(T); YSPSRoom.Dress(T); YSPSRoomPlus.Dress(this, T); YSPSRoomKit.Dress(this, T); YSPSDiaryBook.Build(this, diary);
        cornerEco = U.Empty(T, "ecoCorner", new Vector3(-2.7f, 0, 2.55f)).transform;
    }

    void BuildBed(Transform T)
    {
        var wood = Pal.Lit(Pal.H("#F6E4EA"), 0.45f);
        U.Box(T, new Vector3(-2.35f, 0.25f, 0.9f), new Vector3(2.0f, 0.35f, 2.5f), wood); U.Box(T, new Vector3(-3.5f, 1.0f, 0.9f), new Vector3(0.1f, 1.4f, 2.1f), wood);
        Tinted(YSPSSoft.Make(T, new Vector3(-2.35f, 0.54f, 0.9f), new Vector3(1.9f, 0.24f, 2.4f), null, 0.3f, 0.12f, 0f, false, "colchon"), "#F6E7EC", "#FFF8FA", false, 0.12f);
        var bl = Tinted(YSPSSoft.Make(T, new Vector3(-2.1f, 0.75f, 1.15f), new Vector3(1.4f, 0.17f, 2.3f), null, 0.6f, 0.5f, 0f, false, "edredon"), "#F2A9C4", "#FFD0E1"); bl.transform.localRotation = Quaternion.Euler(0, 12, 5); blanket = AddProp(bl.transform, new Vector3(-2.05f, 0.75f, 0.9f), Vector3.zero);
        Tinted(YSPSSoft.Make(bl.transform, new Vector3(-0.62f, 0.07f, 0), new Vector3(0.3f, 0.13f, 2.32f), null, 0.7f, 0.4f, 0f, false, "dobladillo"), "#F8C4D6", "#FFE3EC");
        bedNote = U.Box(T, new Vector3(-2.0f, 0.9f, 0.15f), new Vector3(0.28f, 0.01f, 0.38f), Pal.Lit(Pal.Paper), false).transform; bedNote.localRotation = Quaternion.Euler(0, 25, 0);
        AddProp(bedNote, new Vector3(-2.0f, 0.9f, 0.15f), new Vector3(0, 0, 0));
        for (int i = 0; i < 2; i++) { var p = Tinted(YSPSSoft.Pillow(T, new Vector3(-3.12f, 0.79f, 0.35f + i * 1.1f), 0.52f, 0.88f, null), i == 0 ? "#FFF1F5" : "#FBE0E8", "#FFFFFF").transform; p.localRotation = Quaternion.Euler(0, i == 0 ? 18 : -22, 6); AddProp(p, new Vector3(-3.12f, 0.79f, 0.35f + i * 1.1f), new Vector3(0, 0, 0)); }
        // mesita + lámpara + foto
        U.Box(T, new Vector3(-3.2f, 0.3f, -1.15f), new Vector3(0.5f, 0.6f, 0.8f), Pal.Lit(Pal.H("#FBEBEF"), 0.45f));
        U.Cyl(T, new Vector3(-3.3f, 0.72f, -1.42f), 0.05f, 0.22f, Pal.Lit(Pal.Gold, 0.7f)); U.Cyl(T, new Vector3(-3.3f, 0.98f, -1.42f), 0.15f, 0.24f, Pal.Glow(Pal.H("#FFC3D9"), 1.4f));
        photoT = U.Box(T, new Vector3(-3.3f, 0.72f, -0.84f), new Vector3(0.14f, 0.18f, 0.012f), Pal.Lit(Pal.Cream), false).transform; photoT.localRotation = Quaternion.Euler(-12, 90, 0);
    }
    void BuildDesk(Transform T)
    {
        var wood = Pal.Lit(Pal.H("#E9D7BC"), 0.4f);
        desk = U.Box(T, new Vector3(3.05f, 0.76f, 1.6f), new Vector3(0.9f, 0.06f, 1.9f), null).transform; Tinted(desk.gameObject, "#EBD9BF", "#F4E4CC", false, 0.4f);
        for (int sx = 0; sx < 2; sx++) for (int sz = 0; sz < 2; sz++) U.Box(T, new Vector3(2.7f + sx * 0.7f, 0.38f, 0.7f + sz * 1.7f), new Vector3(0.06f, 0.76f, 0.06f), wood);
        U.Box(T, new Vector3(3.1f, 0.6f, 2.25f), new Vector3(0.7f, 0.3f, 0.6f), wood);
        drawer = U.Box(T, new Vector3(2.7f, 0.6f, 2.25f), new Vector3(0.04f, 0.24f, 0.54f), Pal.Lit(Pal.H("#E2CBA8"), 0.4f)).transform; U.Sph(drawer, new Vector3(-1.5f, 0, 0), 0.02f, Pal.Lit(Pal.Gold, 0.8f));
        // silla
        chair = U.Empty(T, "chair", new Vector3(2.05f, 0, 1.55f)).transform; U.Box(chair, new Vector3(0, 0.45f, 0), new Vector3(0.5f, 0.05f, 0.5f), wood); U.Box(chair, new Vector3(-0.22f, 0.8f, 0), new Vector3(0.05f, 0.7f, 0.5f), wood);
        for (int sx = 0; sx < 2; sx++) for (int sz = 0; sz < 2; sz++) U.Box(chair, new Vector3(-0.2f + sx * 0.4f, 0.22f, -0.2f + sz * 0.4f), new Vector3(0.05f, 0.44f, 0.05f), wood);
        U.Box(chair, new Vector3(-0.25f, 1.02f, 0), new Vector3(0.06f, 0.1f, 0.1f), Pal.Lit(Pal.PinkDust), false);
        chair.rotation = Quaternion.identity; chair.localRotation = Quaternion.Euler(0, 0, 0);
        // diario
        diary = U.Empty(T, "diary", new Vector3(3.05f, 0.82f, 1.3f)).transform; diary.localRotation = Quaternion.Euler(0, 90, 0);
        U.Box(diary, Vector3.zero, new Vector3(0.34f, 0.04f, 0.46f), Pal.Lit(Pal.Violet, 0.5f)); U.Box(diary, new Vector3(0, 0.025f, 0), new Vector3(0.3f, 0.03f, 0.42f), Pal.Lit(Pal.Cream), false);
        U.Box(diary, new Vector3(-0.12f, 0.045f, 0), new Vector3(0.02f, 0.01f, 0.46f), Pal.Lit(Pal.PinkHot, 0.3f, 1f), false); U.Box(diary, new Vector3(0, 0.046f, 0), new Vector3(0.06f, 0.012f, 0.06f), Pal.Glow(Pal.Lav, 1.5f), false);
        for (int i = 0; i < 4; i++) { var pg = U.Box(diary, new Vector3(0.14f, 0.05f + i * 0.002f, 0), new Vector3(0.28f, 0.004f, 0.4f), Pal.Lit(Pal.Cream), false).transform; pg.localPosition = new Vector3(-0.15f, 0.05f + i * 0.002f, 0); pages.Add(pg); }
        deskNote = U.Box(T, new Vector3(3.0f, 0.795f, 0.85f), new Vector3(0.22f, 0.006f, 0.3f), Pal.Lit(Pal.Paper), false).transform; deskNote.localRotation = Quaternion.Euler(0, 20, 0);
        letterT = U.Box(T, new Vector3(2.72f, 0.795f, 1.58f), new Vector3(0.24f, 0.006f, 0.32f), Pal.Lit(Pal.Paper), false).transform; letterT.localRotation = Quaternion.Euler(0, -15, 0);
        // papeles sueltos en el piso (desorden → ordenados sobre el escritorio)
        for (int i = 0; i < 7; i++)
        {
            var pp = U.Box(T, new Vector3(Random.Range(0.4f, 2.4f), 0.013f, Random.Range(-1.8f, 1.2f)), new Vector3(0.22f, 0.005f, 0.3f), Pal.Lit(Pal.Paper), false).transform; pp.localRotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            AddProp(pp, new Vector3(2.85f, 0.8f + i * 0.004f, 0.55f), new Vector3(0, 2, 0));
        }
        floorNote = U.Box(T, new Vector3(2.45f, 0.02f, 0.9f), new Vector3(0.18f, 0.12f, 0.18f), Pal.Lit(Pal.Paper), false).transform; floorNote.localRotation = Quaternion.Euler(10, 30, 20);
    }
    void BuildMirror(Transform T)
    {
        var frameDark = Pal.Lit(Pal.H("#241532"), 0.5f); var gold = Pal.Lit(Pal.Gold, 0.8f);
        var mr = U.Empty(T, "mirror", new Vector3(1.6f, 1.5f, -3.04f)); mirrorT = mr.transform;
        var f1 = U.Cyl(mr.transform, new Vector3(0, 0, 0.01f), 0.5f, 0.05f, frameDark); f1.transform.localRotation = Quaternion.Euler(90, 0, 0); f1.transform.localScale = new Vector3(1.0f, 0.025f, 1.5f);
        var f2 = U.Cyl(mr.transform, new Vector3(0, 0, 0.0f), 0.5f, 0.05f, gold); f2.transform.localRotation = Quaternion.Euler(90, 0, 0); f2.transform.localScale = new Vector3(1.08f, 0.02f, 1.58f);
        var q = U.Quad(mr.transform, new Vector3(0, 0, 0.03f), new Vector2(0.86f, 1.36f), Pal.Lit(Color.black), Quaternion.Euler(0, 180, 0));
        mr.transform.rotation = Quaternion.identity; var ms = mr.AddComponent<MirrorSurface>(); ms.Init(q.GetComponent<Renderer>());
        mirrorNote = U.Box(T, new Vector3(2.25f, 1.5f, -3.0f), new Vector3(0.14f, 0.18f, 0.005f), Pal.Lit(Pal.Paper), false).transform;
    }
    void BuildStorage(Transform T)
    {
        var pale = Pal.H("#4B3A5E");
        var wr = Tinted(U.Box(T, new Vector3(-3.15f, 1.1f, -2.2f), new Vector3(0.9f, 2.2f, 1.3f), null), "#F4D9E3", "#FCEFF4", false, 0.35f);
        var piv = U.Empty(T, "wardPivot", new Vector3(-2.7f, 1.1f, -1.55f)); wardDoor = piv.transform;
        Tinted(U.Box(piv.transform, new Vector3(0.02f, 0, -0.33f), new Vector3(0.05f, 2.1f, 0.64f), null), "#F9E5ED", "#FFF4F8", false, 0.35f); piv.transform.localRotation = Quaternion.Euler(0, -72, 0); AddProp(piv.transform, piv.transform.localPosition, Vector3.zero);
        // ropa en el piso
        var cl = U.Empty(T, "clothes", new Vector3(-1.4f, 0.06f, -2.0f)); for (int i = 0; i < 5; i++) U.Sph(cl.transform, new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0, 0.12f), Random.Range(-0.3f, 0.3f)), Random.Range(0.12f, 0.2f), Pal.Lit(new Color[] { Pal.Navy, Pal.H("#E8E0F0"), Pal.PinkDust, Pal.H("#2A2036") }[i % 4], 0.1f));
        clothes = AddProp(cl.transform, new Vector3(-3.1f, -0.5f, -2.2f), Vector3.zero, Vector3.zero);
        // librero + tocadiscos
        U.Box(T, new Vector3(3.4f, 1.0f, -1.2f), new Vector3(0.4f, 2.0f, 1.5f), Pal.Lit(Pal.H("#F1E1CB"), 0.4f));
        for (int i = 0; i < 4; i++) U.Box(T, new Vector3(3.2f, 0.45f + i * 0.5f, -1.2f), new Vector3(0.1f, 0.03f, 1.45f), Pal.Lit(Pal.H("#E6CFB2"), 0.3f), false);
        Color[] bc = { Pal.Violet, Pal.PinkDust, Pal.Lav, Pal.Navy, Pal.Mauve, Pal.Red };
        for (int i = 0; i < 8; i++) { var b = U.Box(T, new Vector3(3.2f, 0.7f + (i % 2) * 0.5f, -1.8f + i * 0.09f), new Vector3(0.18f, 0.34f, 0.07f), Pal.Lit(bc[i % bc.Length], 0.3f), false).transform; }
        bookT = U.Box(T, new Vector3(3.2f, 1.74f, -1.3f), new Vector3(0.18f, 0.28f, 0.07f), Pal.Lit(Pal.Plum, 0.3f), false).transform;
        for (int i = 0; i < 4; i++)
        {
            var b = U.Box(T, new Vector3(Random.Range(1.3f, 2.6f), 0.06f, Random.Range(-2.3f, -0.5f)), new Vector3(0.2f, 0.05f, 0.28f), Pal.Lit(bc[(i + 2) % bc.Length], 0.3f), false).transform; b.localRotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            AddProp(b, new Vector3(3.2f, 1.22f, -1.78f + i * 0.09f - 0.0f), new Vector3(0, 90, 90), new Vector3(0.2f, 0.05f, 0.28f));
        }
        recordPlayer = U.Box(T, new Vector3(3.3f, 1.5f + 0.5f, -0.7f), new Vector3(0.4f, 0.1f, 0.4f), Pal.Lit(Pal.Black, 0.5f), false).transform; U.Cyl(recordPlayer, new Vector3(0, 0.6f, 0), 0.4f, 0.4f, Pal.Lit(Pal.H("#1A1A22"), 0.8f));
    }
    void BuildDecor(Transform T)
    {
        // alfombra
        var rg = Tinted(U.Cyl(T, new Vector3(0, 0.012f, 0.1f), 1.6f, 0.02f, null), "#C78FB0", "#F0AFC9", false, 0.1f); rg.transform.localRotation = Quaternion.Euler(0, 0, 0); rug = AddProp(rg.transform, new Vector3(0, 0.012f, 0.1f), Vector3.zero);
        rg.transform.localPosition = new Vector3(0.5f, 0.012f, -0.3f); rug.mp = rg.transform.localPosition; rg.transform.localRotation = Quaternion.Euler(0, 20, 0); rug.mr = rg.transform.localRotation;
        // fotos y notas en las paredes + guirnalda de luces
        for (int i = 0; i < 6; i++) U.Quad(T, new Vector3(-3.52f, 2.2f - (i % 2) * 0.2f, -2.0f + i * 0.35f), new Vector2(0.18f, 0.22f), Pal.Sprite(PuzzleArt.Note(i)), Quaternion.Euler(0, -90, Random.Range(-15, 15)));
        // cortinas
        curtL = Tinted(U.Box(T, new Vector3(-0.66f, 1.65f, 2.95f), new Vector3(0.78f, 2.5f, 0.06f), null, false), "#C9739E", "#F8CFE0").transform; curtR = Tinted(U.Box(T, new Vector3(0.66f, 1.65f, 2.95f), new Vector3(0.78f, 2.5f, 0.06f), null, false), "#C9739E", "#F8CFE0").transform;
        AddProp(curtL, new Vector3(-1.35f, 1.65f, 2.95f), Vector3.zero, new Vector3(0.45f, 2.5f, 0.1f)); AddProp(curtR, new Vector3(1.35f, 1.65f, 2.95f), Vector3.zero, new Vector3(0.45f, 2.5f, 0.1f));
    }

    // ───────── Acabados: luces, lámpara de araña, hiedra, cortinas con pliegues, molduras, peluche, flores... ─────────
    static Mesh Lathe(Vector2[] prof, int seg = 20)
    {
        var pos = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        for (int i = 0; i < prof.Length; i++) for (int j = 0; j <= seg; j++)
        { float a = j / (float)seg * Mathf.PI * 2f; pos.Add(new Vector3(Mathf.Cos(a) * prof[i].x, prof[i].y, Mathf.Sin(a) * prof[i].x)); uv.Add(new Vector2(j / (float)seg, i / (float)(prof.Length - 1))); }
        for (int i = 0; i < prof.Length - 1; i++) for (int j = 0; j < seg; j++)
        { int a0 = i * (seg + 1) + j, b0 = a0 + 1, c0 = a0 + seg + 1, d0 = c0 + 1; tri.Add(a0); tri.Add(c0); tri.Add(b0); tri.Add(b0); tri.Add(c0); tri.Add(d0); tri.Add(a0); tri.Add(b0); tri.Add(c0); tri.Add(b0); tri.Add(d0); tri.Add(c0); }
        var m = new Mesh { name = "lathe" }; m.SetVertices(pos); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
    static GameObject MeshObj(Transform p, Mesh m, Material mat, Vector3 pos, float scale = 1f)
    {
        var g = new GameObject(m.name); g.transform.SetParent(p, false); g.transform.localPosition = pos; g.transform.localScale = Vector3.one * scale;
        g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g;
    }
    void BuildBeauty(Transform T)
    {
        var rnd = new System.Random(7);
        System.Func<float> r01 = () => (float)rnd.NextDouble();
        var leafA = Pal.Lit(Pal.H("#2F6B52"), 0.3f); var leafB = Pal.Lit(Pal.H("#3F8A62"), 0.3f);
        var gold = Pal.Lit(Pal.Gold, 0.75f); var warmGlow = Pal.Glow(Pal.H("#FFD9A0"), 2.6f); var pinkGlow = Pal.Glow(Pal.H("#FFB4D8"), 2.2f);
        // — más luz —
        U.Lamp(T, new Vector3(1.6f, 2.2f, -2.3f), Pal.H("#FFC9A0"), 1.0f, 5.5f);
        U.Lamp(T, new Vector3(0f, 2.0f, 2.4f), Pal.H("#9DB0FF"), 1.1f, 6.5f);
        U.Lamp(T, new Vector3(-2.3f, 1.9f, 0.9f), Pal.H("#FFB6D5"), 0.9f, 4.5f);
        U.Lamp(T, new Vector3(2.5f, 1.7f, 0.9f), Pal.H("#FFD7A8"), 0.8f, 4.5f);
        // — lámpara de araña —
        var ch = U.Empty(T, "araña", new Vector3(0, 2.72f, 0)).transform;
        U.Cyl(ch, new Vector3(0, 0.3f, 0), 0.015f, 0.6f, gold, false);
        var urn = Lathe(new[] { new Vector2(0.01f, 0.12f), new Vector2(0.07f, 0.09f), new Vector2(0.09f, 0.02f), new Vector2(0.05f, -0.05f), new Vector2(0.02f, -0.12f), new Vector2(0.01f, -0.14f) });
        MeshObj(ch, urn, gold, Vector3.zero);
        for (int i = 0; i < 8; i++)
        {
            float a = i / 8f * Mathf.PI * 2f; Vector3 q = new Vector3(Mathf.Cos(a) * 0.38f, -0.04f, Mathf.Sin(a) * 0.38f);
            U.Sph(ch, q * 0.5f, 0.018f, gold); U.Sph(ch, q, 0.03f, gold); U.Cyl(ch, q + Vector3.up * 0.07f, 0.014f, 0.1f, Pal.Lit(Pal.Cream, 0.3f));
            U.Sph(ch, q + Vector3.up * 0.14f, 0.02f, warmGlow);
            for (int k = 0; k < 3; k++) { var d = U.Sph(ch, q * (1f + k * 0.0f) + new Vector3(0, -0.1f - k * 0.05f, 0), 0.02f, Pal.Glass(new Color(1f, 0.8f, 0.93f, 0.7f))); d.transform.localScale = new Vector3(0.03f, 0.075f, 0.03f); }
        }
        U.Lamp(ch, new Vector3(0, -0.1f, 0), Pal.H("#FFD2B0"), 1.2f, 7f);
        // — luces de hadas —
        for (int s = 0; s < 3; s++)
            for (int i = 0; i < 30; i++)
            {
                float u = i / 29f; Vector3 pp;
                if (s == 0) pp = new Vector3(Mathf.Lerp(-3.4f, 3.4f, u), 2.78f - Mathf.Sin(u * Mathf.PI) * 0.28f, -3.0f);
                else if (s == 1) pp = new Vector3(-3.5f, 2.72f - Mathf.Sin(u * Mathf.PI * 2f) * 0.12f, Mathf.Lerp(-3f, 2.9f, u));
                else pp = new Vector3(3.5f, 2.72f - Mathf.Sin(u * Mathf.PI * 2f) * 0.12f, Mathf.Lerp(-3f, 2.9f, u));
                var b = U.Sph(T, pp, 0.026f, (i % 3 == 0) ? pinkGlow : warmGlow);
                if (i % 7 == 3) U.Lamp(T, pp + new Vector3(s == 1 ? 0.2f : s == 2 ? -0.2f : 0, -0.05f, s == 0 ? 0.25f : 0), Pal.H("#FFC48A"), 0.35f, 2.2f);
            }
        // — molduras —
        string wc = "#E9D2E2", ww = "#FFF4F6";
        Tinted(U.Box(T, new Vector3(0, 0.07f, -3.02f), new Vector3(7.1f, 0.14f, 0.05f), null, false), wc, ww, false, 0.4f);
        Tinted(U.Box(T, new Vector3(-3.53f, 0.07f, 0), new Vector3(0.05f, 0.14f, 6.1f), null, false), wc, ww, false, 0.4f);
        Tinted(U.Box(T, new Vector3(3.53f, 0.07f, 0), new Vector3(0.05f, 0.14f, 6.1f), null, false), wc, ww, false, 0.4f);
        Tinted(U.Box(T, new Vector3(0, 3.0f, -3.02f), new Vector3(7.1f, 0.12f, 0.07f), null, false), wc, ww, false, 0.4f);
        Tinted(U.Box(T, new Vector3(-3.53f, 3.0f, 0), new Vector3(0.07f, 0.12f, 6.1f), null, false), wc, ww, false, 0.4f);
        Tinted(U.Box(T, new Vector3(3.53f, 3.0f, 0), new Vector3(0.07f, 0.12f, 6.1f), null, false), wc, ww, false, 0.4f);
        for (int i = 0; i < 5; i++) Tinted(U.Box(T, new Vector3(-2.7f + i * 1.35f, 0.62f, -3.02f), new Vector3(1.0f, 0.8f, 0.02f), null, false), "#E9C6DA", "#FFF0F4", false, 0.3f);
        // — pliegues de cortina (hijos de las cortinas: se abren con ellas) —
        foreach (var cur in new[] { curtL, curtR })
        {
            if (cur == null) continue;
            for (int k = 0; k < 7; k++)
            {
                var f = U.Prim(PrimitiveType.Sphere, cur, Vector3.zero, Vector3.one, null, false); Tinted(f, k % 2 == 0 ? "#D885AB" : "#B8628D", k % 2 == 0 ? "#FCE0EC" : "#F4C6DA", false, 0.2f);
                f.transform.localPosition = new Vector3(-0.42f + k * 0.14f, 0f, -1.4f); f.transform.localScale = new Vector3(0.17f, 0.98f, 2.0f);
            }
        }
        // — peluche —
        var fur = Pal.Lit(Pal.H("#C98A8A"), 0.15f); var tb = U.Empty(T, "peluche", new Vector3(-2.5f, 0.86f, 0.45f)).transform; tb.localRotation = Quaternion.Euler(0, 40, 0);
        U.Sph(tb, new Vector3(0, 0.12f, 0), 0.13f, fur); U.Sph(tb, new Vector3(0, 0.33f, 0), 0.1f, fur);
        U.Sph(tb, new Vector3(-0.08f, 0.41f, 0), 0.04f, fur); U.Sph(tb, new Vector3(0.08f, 0.41f, 0), 0.04f, fur);
        U.Sph(tb, new Vector3(0, 0.31f, 0.09f), 0.04f, Pal.Lit(Pal.H("#E5B5B0"), 0.1f)); U.Sph(tb, new Vector3(-0.035f, 0.35f, 0.085f), 0.012f, Pal.Lit(Color.black, 0.8f)); U.Sph(tb, new Vector3(0.035f, 0.35f, 0.085f), 0.012f, Pal.Lit(Color.black, 0.8f));
        U.Sph(tb, new Vector3(-0.13f, 0.14f, 0.03f), 0.045f, fur); U.Sph(tb, new Vector3(0.13f, 0.14f, 0.03f), 0.045f, fur); U.Sph(tb, new Vector3(-0.07f, 0.0f, 0.06f), 0.05f, fur); U.Sph(tb, new Vector3(0.07f, 0.0f, 0.06f), 0.05f, fur);
        var bowM = Pal.Lit(Pal.H("#E88AB4"), 0.4f); U.Sph(tb, new Vector3(-0.045f, 0.23f, 0.08f), 0.035f, bowM).transform.localScale = new Vector3(0.09f, 0.05f, 0.04f); U.Sph(tb, new Vector3(0.045f, 0.23f, 0.08f), 0.035f, bowM).transform.localScale = new Vector3(0.09f, 0.05f, 0.04f);
        // — lazo grande sobre la cama —
        var lz = U.Empty(T, "lazo", new Vector3(-2.0f, 0.9f, 1.55f)).transform;
        var rib = Pal.Lit(Pal.H("#B8567F"), 0.5f);
        U.Prim(PrimitiveType.Sphere, lz, new Vector3(-0.17f, 0, 0), new Vector3(0.3f, 0.07f, 0.2f), rib, false).transform.localRotation = Quaternion.Euler(0, 15, 0);
        U.Prim(PrimitiveType.Sphere, lz, new Vector3(0.17f, 0, 0), new Vector3(0.3f, 0.07f, 0.2f), rib, false).transform.localRotation = Quaternion.Euler(0, -15, 0);
        U.Sph(lz, Vector3.zero, 0.06f, rib);
        // — florero con rosas en el escritorio —
        var vase = Lathe(new[] { new Vector2(0.01f, 0f), new Vector2(0.06f, 0.0f), new Vector2(0.075f, 0.06f), new Vector2(0.09f, 0.13f), new Vector2(0.06f, 0.22f), new Vector2(0.04f, 0.27f), new Vector2(0.05f, 0.3f) });
        var vp = MeshObj(T, vase, Pal.Glass(new Color(0.75f, 0.7f, 0.95f, 0.65f)), new Vector3(3.35f, 0.79f, 1.7f)).transform;
        for (int i = 0; i < 6; i++)
        {
            float a = i * 1.05f; var tip = new Vector3(Mathf.Cos(a) * 0.05f, 0.44f + (i % 3) * 0.04f, Mathf.Sin(a) * 0.05f);
            U.Cyl(vp, new Vector3(tip.x * 0.4f, 0.2f, tip.z * 0.4f), 0.004f, 0.4f, leafA); U.Sph(vp, tip, 0.04f, Pal.Lit(i % 2 == 0 ? Pal.PinkHot : Pal.PinkDust, 0.3f));
        }
        // — planta con hojas —
        var pot = U.Empty(T, "planta", new Vector3(-3.2f, 0, -2.5f)).transform;
        var potM = Lathe(new[] { new Vector2(0.01f, 0f), new Vector2(0.15f, 0f), new Vector2(0.19f, 0.2f), new Vector2(0.21f, 0.38f), new Vector2(0.18f, 0.4f) });
        MeshObj(pot, potM, Pal.Lit(Pal.PinkDust, 0.3f), Vector3.zero);
        for (int i = 0; i < 12; i++)
        {
            float a = i / 12f * Mathf.PI * 2f; var lf = U.Prim(PrimitiveType.Sphere, pot, new Vector3(Mathf.Cos(a) * 0.17f, 0.7f + (i % 3) * 0.12f, Mathf.Sin(a) * 0.17f), new Vector3(0.09f, 0.5f, 0.03f), i % 2 == 0 ? leafA : leafB, false);
            lf.transform.localRotation = Quaternion.Euler(Mathf.Sin(a) * 28, -a * Mathf.Rad2Deg, -Mathf.Cos(a) * 28);
        }
        // — alfombra en capas —
        var rg = Pal.Lit(Pal.H("#C98AB2"), 0.1f);
        var ring1 = U.Cyl(T, new Vector3(0.5f, 0.02f, -0.3f), 1.25f, 0.02f, rg); ring1.transform.localRotation = Quaternion.Euler(0, 20, 0);
        var ring2 = U.Cyl(T, new Vector3(0.5f, 0.026f, -0.3f), 0.8f, 0.02f, Pal.Lit(Pal.H("#F2C3D8"), 0.1f)); ring2.transform.localRotation = Quaternion.Euler(0, 20, 0);
        // — marcos con luz en pared (polaroids con borde) —
    }
    void BuildTidyExtras(Transform T)
    {
        // se activan en el epílogo: luces de hadas, plantas, flores, cojines, marco
        for (int i = 0; i < 18; i++) { var s = U.Sph(T, new Vector3(-1.1f + i * 0.13f, 2.45f - Mathf.Sin(i / 17f * Mathf.PI) * 0.18f, 3.0f), 0.03f, null); Tinted(s, "#2A2236", "#FFD9A0", true); extras.Add(s); }
        for (int k = 0; k < 2; k++) { var pot = U.Empty(T, "plant", new Vector3(k == 0 ? 3.2f : -1.0f, 0, k == 0 ? 2.7f : 2.75f)); U.Cyl(pot.transform, new Vector3(0, 0.2f, 0), 0.18f, 0.4f, Pal.Lit(Pal.PinkDust, 0.2f), false); for (int i = 0; i < 6; i++) U.Sph(pot.transform, new Vector3(Random.Range(-0.15f, 0.15f), 0.55f + Random.value * 0.35f, Random.Range(-0.15f, 0.15f)), 0.14f, Pal.Lit(Pal.H("#7FB08A"), 0.2f)); extras.Add(pot.gameObject); }
        var fl = U.Empty(T, "flowers", new Vector3(3.2f, 0.9f, 1.15f)); for (int i = 0; i < 7; i++) U.Sph(fl.transform, new Vector3(Random.Range(-0.08f, 0.08f), 0.1f + Random.value * 0.15f, Random.Range(-0.08f, 0.08f)), 0.05f, Pal.Lit(i % 2 == 0 ? Pal.Pink : Pal.Lav, 0.4f)); U.Cyl(fl.transform, new Vector3(0, 0.05f, 0), 0.06f, 0.12f, Pal.Glass(new Color(1, 0.9f, 1, 0.4f))); extras.Add(fl.gameObject);
        for (int i = 0; i < 3; i++) { var c = U.Sph(T, new Vector3(-2.4f + i * 0.35f, 0.78f, 0.1f + i * 0.2f), 0.17f, Pal.Lit(new Color[] { Pal.Pink, Pal.Lav, Pal.Cream }[i], 0.2f)); c.transform.localScale = new Vector3(0.38f, 0.2f, 0.38f); extras.Add(c); }
        var fr = U.Box(T, new Vector3(3.54f, 1.6f, 0.6f), new Vector3(0.03f, 0.5f, 0.4f), Pal.Lit(Pal.Gold, 0.7f), false); extras.Add(fr); extras.Add(U.Quad(T, new Vector3(3.52f, 1.6f, 0.6f), new Vector2(0.34f, 0.44f), Pal.Sprite(PuzzleArt.Mini(3)), Quaternion.Euler(0, 90, 0)));
        foreach (var e in extras) e.SetActive(false);
    }
}

// ═════════════════════════ ESCENA: PRÓLOGO Y EPÍLOGO ═════════════════════════
public class BedroomScene : MonoBehaviour
{
    public bool epilogue;
    ScreenGrade sad; BedroomBuilder room; Camera cam; Humanoid ari, eco, ecoGhost, dbl; PlayerController pc; ReflectionDouble rd; MirrorSurface mir;
    bool skip, diaryBusy, mirrorSeen, curtainSeen; Transform camT;
    void Update()   // atajos de desarrollo (prólogo): F9 abre el diario, F10 lanza un pantallazo
    {
        var kb = UnityEngine.InputSystem.Keyboard.current; if (kb == null || epilogue) return;
        if (kb.f9Key.wasPressedThisFrame && !diaryBusy && pc != null) StartCoroutine(DiaryRoutine());
        if (kb.f10Key.wasPressedThisFrame && sad != null) sad.Flash();
    }

    void Start()
    {
        Cursor.visible = true;
        room = new BedroomBuilder(); room.Build(false);
        cam = U.MakeCamera(Pal.H("#0B0618"), 55); cam.cullingMask &= ~(1 << MirrorSurface.ReflOnlyLayer); camT = cam.transform; Fx.Setup(cam, 0.5f, 0.55f, Pal.H("#B9B9CE"), -90f); sad = ScreenGrade.Create(room.root.transform, 1f, true);   // el cuarto empieza triste y apagado
        U.Ambient(new Color(0.17f, 0.10f, 0.26f), Pal.H("#1A0B2E"), 0f);
        var pg = new GameObject("Player"); pg.transform.position = new Vector3(2.15f, 0, 1.55f); pg.transform.rotation = Quaternion.Euler(0, 90, 0);
        pc = pg.AddComponent<PlayerController>(); pc.cam = cam; pc.control = false; pc.walk = 2.4f; pc.camDist = 2.6f; pc.pivot = new Vector3(0, 1.45f, 0); if (!epilogue) pc.cc.enabled = false;   // sentada: sin CharacterController (si no, los colliders de la silla/escritorio la empujan fuera del asiento); Teleport() lo reactiva al dar el control
        Containment.Attach(pg.transform, new Bounds(new Vector3(0, 1.5f, 0), new Vector3(6.9f, 6f, 5.9f)));   // nunca sale del cuarto
        ari = Humanoid.CreateArivelle(pg.transform, Outfit.Hoodie); pc.body = ari; ari.pose = Pose.Sit; U.SetLayer(ari.gameObject, MirrorSurface.RealLayer);
        dbl = Humanoid.CreateArivelle(room.root.transform, Outfit.Hoodie); U.SetLayer(dbl.gameObject, MirrorSurface.ReflOnlyLayer); rd = pg.AddComponent<ReflectionDouble>(); rd.src = ari; rd.dbl = dbl; rd.delay = 0;
        ecoGhost = Humanoid.CreateEco(room.root.transform); U.SetLayer(ecoGhost.gameObject, MirrorSurface.ReflOnlyLayer); ecoGhost.gameObject.SetActive(false);
        eco = Humanoid.CreateEco(room.root.transform); eco.transform.position = room.cornerEco.position; eco.transform.rotation = Quaternion.LookRotation(new Vector3(2.7f, 0, -2.2f)); eco.gameObject.SetActive(false);
        mir = room.mirrorT.GetComponent<MirrorSurface>();
        SetupInteractables();
        var hud = UIManager.I.NewHud();
        if (epilogue) StartCoroutine(EpilogueRoutine()); else StartCoroutine(PrologueRoutine());
    }

    // ───────── utilidades de cámara ─────────
    IEnumerator CamTo(Vector3 pos, Vector3 look, float dur)
    {
        Vector3 p0 = camT.position; Quaternion r0 = camT.rotation; Quaternion r1 = Quaternion.LookRotation(look - pos); float t = 0;
        while (t < dur && !skip) { t += Time.deltaTime; if (Inp.Pressed(K.Enter)) skip = true; float k = U.Ease(t / dur); camT.position = Vector3.Lerp(p0, pos, k); camT.rotation = Quaternion.Slerp(r0, r1, k); yield return null; }
        camT.position = pos; camT.rotation = r1;
    }
    IEnumerator W(float s) { float t = 0; while (t < s && !skip) { t += Time.deltaTime; if (Inp.Pressed(K.Enter)) skip = true; yield return null; } }
    IEnumerator Say(Who w, string s, float d = -1) { UIManager.I.Subtitle(w, s); AudioManager.I.Voice(w == Who.Eco, s); yield return W(d > 0 ? d : Mathf.Max(2.6f, s.Length * 0.065f)); if (!skip || w != Who.Eco) { } UIManager.I.HideSubtitle(); }
    IEnumerator Cine(Vector3 pos, Vector3 look, Who w, string line)
    {
        float d = Mathf.Max(3.2f, line.Length * 0.068f); StartCoroutine(CamTo(pos, look, d)); yield return Say(w, line, d);
    }

    // ───────── PRÓLOGO ─────────
    IEnumerator PrologueRoutine()
    {
        AudioManager.I.PlayMusic("menu_making_the_bed", 0.55f, 0.5f);
        camT.position = new Vector3(-0.5f, 1.9f, -2.7f); camT.rotation = Quaternion.LookRotation(new Vector3(-2.4f, 0.6f, 0.8f) - camT.position);
        UIManager.I.Hint("Enter: omitir la introducción", 4f);
        yield return UIManager.I.Fade(0, 1.2f);
        string[] L = {
            "Últimamente siento que mi habitación se ha vuelto más pequeña. Hay demasiadas cosas aquí que no consigo ordenar... y no hablo solamente de los objetos.",
            "He intentado distraerme, olvidar algunos momentos y fingir que ya no me afectan. Pero siempre terminan regresando.",
            "A veces pienso que si no vuelvo a mirar atrás, todo desaparecerá. Pero sé que no es así.",
            "Hay cosas que nunca terminé de entender, palabras que nunca escribí y recuerdos que sigo guardando como si todavía estuvieran ocurriendo.",
            "Hoy quiero abrir este diario.",
            "No sé qué voy a encontrar dentro, pero no puedo seguir dejando que mis recuerdos decidan por mí." };
        Vector3[] P = { new Vector3(-0.5f, 1.9f, -2.7f), new Vector3(1.0f, 1.5f, 0.0f), new Vector3(0.2f, 1.6f, 0.5f), new Vector3(2.1f, 1.3f, -0.3f), new Vector3(-1.5f, 1.4f, -1.5f), new Vector3(0.6f, 1.6f, 0.4f) };
        Vector3[] A = { new Vector3(-2.4f, 0.6f, 0.8f), new Vector3(2.7f, 0.8f, 1.5f), new Vector3(1.6f, 1.4f, -2.9f), new Vector3(2.1f, 1.0f, 1.55f), new Vector3(-3f, 0.8f, -0.8f), new Vector3(2.1f, 1.1f, 1.5f) };
        for (int i = 0; i < 6 && !skip; i++) yield return Cine(P[i], A[i], Who.Ari, L[i]);
        if (!skip)
        {
            yield return CamTo(new Vector3(2.15f, 1.5f, 1.15f), room.diary.position, 2.5f);
            ari.pose = Pose.Look;
            yield return Say(Who.Eco, "¿De verdad piensas que puedes dejar todo esto atrás?", 3.2f); AudioManager.I.Sfx("heart", 0.8f);
            yield return Say(Who.Eco, "No necesitas abrir ese diario. Sabes perfectamente lo que vas a encontrar.", 3.6f);
            // espejo extraño
            yield return CamTo(new Vector3(1.0f, 1.55f, 0.9f), room.mirrorT.position + Vector3.up * 0.0f, 2f);
            rd.delay = 0.9f; ecoGhost.gameObject.SetActive(true); ecoGhost.transform.position = new Vector3(2.6f, 0, 1.9f); ecoGhost.transform.rotation = Quaternion.Euler(0, 200, 0); StartCoroutine(ecoGhost.GlitchIn(0.6f));
            AudioManager.I.Sfx("glitch", 0.8f); yield return Say(Who.Eco, "Puedes intentar escapar, pero yo siempre estaré aquí.", 3.4f);
            ari.pose = Pose.Look; ari.transform.rotation = Quaternion.Euler(0, -90, 0);
            ecoGhost.gameObject.SetActive(false); rd.delay = 0; yield return W(1.2f);
            yield return Say(Who.Ari, "...No hay nadie.", 2f);
            // aparición física en la esquina
            yield return CamTo(new Vector3(0.3f, 1.8f, -0.6f), room.cornerEco.position + Vector3.up * 1.3f, 1.8f);
            eco.gameObject.SetActive(true); yield return eco.GlitchIn(0.7f); AudioManager.I.Sfx("glitch", 0.8f);
            yield return Say(Who.Eco, "No has terminado con tus recuerdos, Arivelle.", 3.4f);
            StartCoroutine(eco.GlitchOut(0.7f)); yield return W(0.9f); eco.gameObject.SetActive(false);
        }
        UIManager.I.HideSubtitle();
        // entregar el control
        pc.Teleport(new Vector3(1.55f, 0, 1.0f), 90f); ari.transform.localRotation = Quaternion.identity; ari.pose = Pose.Idle; pc.control = true;
        UIManager.I.Hint("WASD: moverte · Mouse: mirar · E: interactuar · J: registro de recuerdos · el diario está sobre el escritorio", 8f);
        StartCoroutine(EcoWhispers());
    }
    IEnumerator EcoWhispers()
    {
        yield return U.Wait(50f);
        while (!diaryBusy) { if (NarrativeManager.I.FoundCount < 3 && !UIManager.I.Modal) yield return NarrativeManager.I.Say(Who.Eco, NarrativeManager.EcoTaunts[Random.Range(0, 4)], 3.4f); yield return U.Wait(Random.Range(35f, 60f)); }
    }

    // ───────── Interacciones ─────────
    Interactable Make(Transform t, string prompt, System.Action act, Vector3? focus = null, float reach = 2.4f, bool skipLos = false)
    {
        var i = t.gameObject.AddComponent<Interactable>(); i.prompt = prompt; i.onUse = act; i.focus = focus ?? Vector3.zero; i.reach = reach; i.skipLos = skipLos; return i;
    }
    void SetupInteractables()
    {
        var N = NarrativeManager.I;
        Make(room.mirrorNote, "Leer nota del espejo", () => N.ShowNote("mirror"), Vector3.zero, 2.8f);
        Make(room.mirrorT, "Mirar el espejo", () => StartCoroutine(MirrorLook()), Vector3.zero, 2.8f);
        Make(room.bedNote, "Leer hoja de la cama", () => N.ShowNote("bed"), new Vector3(0, 0.1f, 0), 2.2f);
        Make(room.photoT, "Examinar fotografía", () => N.ShowNote("photo"), Vector3.zero, 2.2f);
        Make(room.floorNote, "Recoger papel arrugado", () => N.ShowNote("crumpled"), Vector3.zero, 2.2f, true);
        Make(room.bookT, "Abrir libro", () => N.ShowNote("book"), Vector3.zero, 2.4f);
        Make(room.deskNote, "Leer nota del escritorio", () => N.ShowNote("desk"), Vector3.zero, 2.4f);
        Make(room.letterT, "Leer carta sin terminar", () => N.ShowNote("letter"), Vector3.zero, 2.4f);
        foreach (var en in room.extraNotes) { string nid = en.id; Make(en.t, en.prompt, () => N.ShowNote(nid), Vector3.zero, 2.8f); }
        bool open = false;
        Make(room.drawer, "Abrir cajón", () => { if (open) { N.ShowNote("drawer"); return; } open = true; AudioManager.I.Sfx("door", 0.6f); StartCoroutine(U.Tween(0.5f, k => room.drawer.localPosition = new Vector3(2.7f - 0.3f * k, 0.6f, 2.25f))); N.ShowNote("drawer"); }, Vector3.zero, 2.4f);
        if (!epilogue)
        {
            Make(room.diary, "Abrir el diario", () => { if (!diaryBusy) StartCoroutine(DiaryRoutine()); }, Vector3.zero, 2.6f);
            Make(room.curtL, "Abrir cortinas", () => { if (!curtainSeen) { curtainSeen = true; NarrativeManager.I.SayAsync(Who.Ari, "Todavía no. No estoy lista para tanta luz.", 2.8f); } }, Vector3.zero, 2.8f);
        }
    }
    IEnumerator MirrorLook()
    {
        if (mirrorSeen) { NarrativeManager.I.SayAsync(Who.Ari, "Se parece a mí. Casi.", 2.2f); yield break; }
        mirrorSeen = true; pc.control = false; rd.delay = 1.1f; AudioManager.I.Sfx("glitch", 0.7f);
        yield return NarrativeManager.I.Say(Who.Ari, "Mi reflejo... tarda en moverse.", 2.6f);
        ecoGhost.gameObject.SetActive(true); ecoGhost.transform.position = ari.transform.position - ari.transform.forward * 1.3f + Vector3.right * 0.2f; ecoGhost.transform.rotation = Quaternion.LookRotation(room.mirrorT.position - ecoGhost.transform.position);
        yield return ecoGhost.GlitchIn(0.5f); yield return NarrativeManager.I.Say(Who.Eco, "¿Y si vuelves a cometer los mismos errores?", 3.4f);
        ecoGhost.gameObject.SetActive(false); rd.delay = 0; pc.control = true;
    }

    // ───────── Secuencia del diario (10 pasos) ─────────
    public bool QaReady => pc != null && pc.control && !diaryBusy;
    void QaDiary() { if (!diaryBusy && pc != null) StartCoroutine(DiaryRoutine()); }
    IEnumerator DiaryRoutine()
    {
        diaryBusy = true; pc.control = false; skip = false; UIManager.I.SetPrompt(null);
        Vector3 dp = room.diary.position;
        ari.transform.rotation = Quaternion.LookRotation(new Vector3(dp.x - ari.transform.position.x, 0, dp.z - ari.transform.position.z));
        yield return CamTo(dp + new Vector3(-0.7f, 0.65f, 0.25f), dp, 1.6f);                      // 1 cámara se acerca
        ari.pose = Pose.Interact; yield return U.Wait(0.8f);                                      // 2 mano sobre la portada
        yield return Say(Who.Eco, "Última oportunidad, Arivelle. Cierra ese diario.", 3.2f); AudioManager.I.Sfx("heart", 0.9f);  // 3 voz de El Eco
        { var bk3 = room.diary.GetComponent<YSPSDiaryBook>(); if (bk3 != null) yield return bk3.Open(); }   // 4 el diario se abre en dos mitades y se voltean las hojas
        string[] ch = { "LESS", "THE CURE", "STUPID SONG", "CIGARETTE SMOKE" }; string[] rom = { "I", "II", "III", "IV" }; string[] pn = { "5", "9", "14", "21" };   // 5 libro abierto en dos páginas
        var hud = UIManager.I.NewHud(); var tx = new List<Text>();
        Color plum = Pal.H("#2C1646"), plumD = Pal.H("#1E0D33"), cream = Pal.H("#F6EBDC"), edge = Pal.H("#D8C5AC"), red = Pal.H("#C0243F"), ink = Pal.H("#2E123F"), faint = new Color(0.45f, 0.30f, 0.55f, 0.13f);
        var book = UIManager.Img(hud, plumD, new Vector4(0.10f, 0.07f, 0.90f, 0.95f), "diario_ui"); book.rectTransform.localScale = new Vector3(0.04f, 1, 1);   // tapas abiertas
        UIManager.Img(book.transform, plum, new Vector4(0.006f, 0.012f, 0.994f, 0.988f), "tapas");
        UIManager.Img(book.transform, edge, new Vector4(0.020f, 0.030f, 0.500f, 0.970f), "canto_izq"); UIManager.Img(book.transform, edge, new Vector4(0.500f, 0.030f, 0.980f, 0.970f), "canto_der");
        UIManager.Img(book.transform, new Color(0.62f, 0.52f, 0.42f, 0.55f), new Vector4(0.022f, 0.026f, 0.498f, 0.032f), "hojas_izq"); UIManager.Img(book.transform, new Color(0.62f, 0.52f, 0.42f, 0.55f), new Vector4(0.502f, 0.026f, 0.978f, 0.032f), "hojas_der");
        var pgL = UIManager.Img(book.transform, cream, new Vector4(0.028f, 0.044f, 0.497f, 0.958f), "pagina_izq"); var pgR = UIManager.Img(book.transform, cream, new Vector4(0.503f, 0.044f, 0.972f, 0.958f), "pagina_der");
        for (int g = 0; g < 6; g++) { float aa = 0.30f * (1f - g / 6f); UIManager.Img(pgL.transform, new Color(0.25f, 0.12f, 0.28f, aa * 0.5f), new Vector4(1f - 0.014f * (g + 1), 0f, 1f - 0.014f * g, 1f), "sombra_l"); UIManager.Img(pgR.transform, new Color(0.25f, 0.12f, 0.28f, aa * 0.5f), new Vector4(0.014f * g, 0f, 0.014f * (g + 1), 1f), "sombra_r"); }   // sombra del lomo
        UIManager.Img(book.transform, new Color(0.10f, 0.04f, 0.16f, 0.9f), new Vector4(0.4985f, 0.03f, 0.5015f, 0.97f), "lomo");
        UIManager.Img(book.transform, red, new Vector4(0.905f, 0.84f, 0.937f, 1.02f), "marcapaginas");                       // listón
        var content = new List<Graphic>();
        for (int i = 0; i < 15; i++) { float yy = 0.10f + i * 0.054f; if (yy > 0.34f) continue; var l1 = UIManager.Img(pgL.transform, faint, new Vector4(0.12f, yy, 0.90f, yy + 0.002f), "renglon"); var l2 = UIManager.Img(pgR.transform, faint, new Vector4(0.10f, yy, 0.88f, yy + 0.002f), "renglon"); }
        UIManager.Img(pgL.transform, new Color(red.r, red.g, red.b, 0.35f), new Vector4(0.085f, 0.04f, 0.0875f, 0.96f), "margen"); UIManager.Img(pgR.transform, new Color(red.r, red.g, red.b, 0.35f), new Vector4(0.9125f, 0.04f, 0.915f, 0.96f), "margen");
        // página izquierda: portadilla + texto
        var tl = UIManager.Txt(pgL.transform, "- MI DIARIO -", 52, ink, TextAnchor.MiddleCenter, new Vector4(0.1f, 0.84f, 0.9f, 0.94f), false);
        var ts = UIManager.Txt(pgL.transform, "de Arivelle", 30, red, TextAnchor.MiddleCenter, new Vector4(0.1f, 0.78f, 0.9f, 0.85f), false);
        var rl = UIManager.Img(pgL.transform, ink, new Vector4(0.2f, 0.775f, 0.8f, 0.779f), "rule");
        var tb = UIManager.Txt(pgL.transform, "Últimamente siento que mi habitación se ha vuelto más pequeña.\n\nTodo lo que guardé para no sentirme sola ahora me pesa.\n\nEl Eco dice que me quede. Yo quiero recordar, aunque duela.", 34, ink, TextAnchor.UpperLeft, new Vector4(0.13f, 0.12f, 0.87f, 0.74f), false); tb.verticalOverflow = VerticalWrapMode.Overflow;
        var n1 = UIManager.Txt(pgL.transform, "2", 26, new Color(ink.r, ink.g, ink.b, 0.7f), TextAnchor.MiddleLeft, new Vector4(0.1f, 0.03f, 0.3f, 0.09f), false);
        var heart = UIManager.Txt(pgL.transform, "♥", 34, red, TextAnchor.MiddleCenter, new Vector4(0.4f, 0.03f, 0.6f, 0.1f), false);
        // página derecha: índice
        var ti = UIManager.Txt(pgR.transform, "ÍNDICE", 52, ink, TextAnchor.MiddleCenter, new Vector4(0.1f, 0.84f, 0.9f, 0.94f), false);
        var ri = UIManager.Img(pgR.transform, ink, new Vector4(0.2f, 0.825f, 0.8f, 0.829f), "rule");
        var n2 = UIManager.Txt(pgR.transform, "3", 26, new Color(ink.r, ink.g, ink.b, 0.7f), TextAnchor.MiddleRight, new Vector4(0.7f, 0.03f, 0.9f, 0.09f), false);
        foreach (var g in new Graphic[] { tl, ts, rl, tb, n1, heart, ti, ri, n2 }) { var c0 = g.color; g.color = new Color(c0.r, c0.g, c0.b, 0); content.Add(g); }
        yield return U.Tween(0.55f, k => book.rectTransform.localScale = new Vector3(Mathf.Lerp(0.04f, 1f, k), 1, 1));       // el libro se abre
        AudioManager.I.Sfx("paper", 0.7f, 1.1f);
        yield return U.Tween(0.6f, k => { foreach (var g in content) { var c0 = g.color; float a0 = (g == n1 || g == n2) ? 0.7f : (g == rl || g == ri ? 1f : 1f); g.color = new Color(c0.r, c0.g, c0.b, a0 * k); } });
        for (int i = 0; i < 4; i++)
        {
            float y1 = 0.74f - i * 0.15f, y0 = y1 - 0.11f; var row = UIManager.Img(pgR.transform, new Color(0.75f, 0.6f, 0.85f, 0f), new Vector4(0.12f, y0, 0.88f, y1), "cap" + i);
            var num = UIManager.Txt(row.transform, rom[i], 36, red, TextAnchor.MiddleLeft, new Vector4(0f, 0f, 0.14f, 1f), false); num.horizontalOverflow = HorizontalWrapMode.Overflow;
            var t = UIManager.Txt(row.transform, ch[i], 38, ink, TextAnchor.MiddleLeft, new Vector4(0.15f, 0f, 0.8f, 1f), false); t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var dots = UIManager.Img(row.transform, new Color(ink.r, ink.g, ink.b, 0.0f), new Vector4(0.15f, 0.12f, 0.86f, 0.15f), "puntos");
            var pnum = UIManager.Txt(row.transform, pn[i], 34, ink, TextAnchor.MiddleRight, new Vector4(0.8f, 0f, 1f, 1f), false);
            tx.Add(t); tx.Add(num); tx.Add(pnum);
            num.color = new Color(red.r, red.g, red.b, 0); t.color = new Color(ink.r, ink.g, ink.b, 0); pnum.color = new Color(ink.r, ink.g, ink.b, 0);
            AudioManager.I.Sfx("sparkle", 0.5f, 0.8f + i * 0.1f);
            yield return U.Tween(0.5f, k => { t.color = new Color(ink.r, ink.g, ink.b, k); num.color = new Color(red.r, red.g, red.b, k); pnum.color = new Color(ink.r, ink.g, ink.b, k); dots.color = new Color(ink.r, ink.g, ink.b, 0.45f * k); });
        }
        yield return U.Wait(0.5f);
        for (int n = 0; n < 14; n++) { room.ceilL.intensity = Random.Range(0, 1.2f); room.lampL.intensity = Random.Range(0.2f, 2f); if (n % 4 == 0) { AudioManager.I.Sfx("glitch", 0.5f); if (sad != null) sad.Flash(); } yield return U.Wait(0.09f); } // 6-7 la habitación cambia, luces parpadean
        room.ceilL.intensity = 0.35f; room.lampL.intensity = 0.5f;
        yield return CamTo(new Vector3(1.4f, 1.55f, 1.5f), room.mirrorT.position, 1.2f);          // 8 el reflejo muestra a El Eco por última vez
        ecoGhost.gameObject.SetActive(true); ecoGhost.transform.position = new Vector3(1.6f, 0, -0.6f); ecoGhost.transform.rotation = Quaternion.Euler(0, 180, 0); yield return ecoGhost.GlitchIn(0.5f);
        yield return Say(Who.Eco, "Entonces ve. Yo te esperaré en cada recuerdo.", 3f); AudioManager.I.Sfx("glitch", 1f);
        ecoGhost.gameObject.SetActive(false);
        StartCoroutine(U.Tween(2.4f, k => camT.position = Vector3.Lerp(camT.position, dp + Vector3.up * 0.25f, k * 0.12f)));   // 9 cámara a las páginas
        var fl = new List<(Transform t, Vector3 v, Vector3 r)>(); foreach (var p in room.props) fl.Add((p.t, new Vector3(Random.Range(-1f, 1f), Random.Range(1f, 2.5f), Random.Range(-1f, 1f)), Random.insideUnitSphere * 120));
        float tt = 0; AudioManager.I.Sfx("whoosh", 1f);
        while (tt < 2.4f) { tt += Time.deltaTime; foreach (var f in fl) { f.t.position += f.v * Time.deltaTime; f.t.Rotate(f.r * Time.deltaTime); } camT.position = Vector3.Lerp(camT.position, dp + new Vector3(-0.1f, 0.35f, 0), Time.deltaTime * 2.5f); camT.rotation = Quaternion.Slerp(camT.rotation, Quaternion.LookRotation(Vector3.down + Vector3.right * 0.15f), Time.deltaTime * 1.5f); yield return null; }
        yield return UIManager.I.Fade(1, 0.6f); UIManager.I.HidePanels();
        GameController.I.Busy = false; GameController.I.CompleteChapter();                         // 10 la habitación se transforma en el primer nivel
    }

    // ───────── EPÍLOGO ─────────
    void YSPSDiag()
    {
        var rs = ari.GetComponentsInChildren<Renderer>(true); var sb = new System.Text.StringBuilder("YSPS diag ari: pos=" + ari.transform.position + " active=" + ari.gameObject.activeInHierarchy + " renderers=" + rs.Length + " camPos=" + cam.transform.position + " mask=" + cam.cullingMask);
        foreach (var r in rs) sb.Append("\n  " + r.name + " en=" + r.enabled + " layer=" + r.gameObject.layer + " vis=" + r.isVisible + " bounds=" + r.bounds.center + "/" + r.bounds.size + " mat=" + (r.sharedMaterial ? r.sharedMaterial.shader.name : "null"));
        Debug.Log(sb.ToString());
    }
    IEnumerator EpilogueRoutine()
    {
        AudioManager.I.StopMusic(0.5f); AudioManager.I.SetTension(0.35f);
        ari.transform.position = new Vector3(0.6f, 0, 0.4f); ari.transform.rotation = Quaternion.Euler(0, 20, 0); ari.pose = Pose.Idle;
        camT.position = new Vector3(-0.5f, 1.9f, -2.7f); camT.rotation = Quaternion.LookRotation(new Vector3(-2.4f, 0.6f, 0.8f) - camT.position);
        yield return UIManager.I.Fade(0, 1.4f);
        StartCoroutine(CamTo(new Vector3(0.2f, 1.7f, -1.4f), new Vector3(0.7f, 1.2f, 0.6f), 6f));
        yield return NarrativeManager.I.Say(Who.Ari, "Es la misma habitación. Las mismas paredes, las mismas cosas.", 4f);
        eco.gameObject.SetActive(true); eco.transform.position = new Vector3(-2.6f, 0, 2.5f); eco.transform.rotation = Quaternion.LookRotation(new Vector3(3, 0, -2.3f)); yield return eco.GlitchIn(0.8f); AudioManager.I.Sfx("glitch", 0.7f);
        yield return NarrativeManager.I.Say(Who.Eco, "¿De verdad crees que ya no necesitas escucharme?", 3.6f);
        ari.pose = Pose.Look; ari.transform.rotation = Quaternion.LookRotation(eco.transform.position - ari.transform.position); yield return U.Wait(0.4f); ari.pose = Pose.Idle;
        yield return NarrativeManager.I.Say(Who.Ari, "Te escucho. Pero ya no tengo que obedecerte.", 3.6f);
        yield return NarrativeManager.I.Say(Who.Ari, "Puedo recordar sin que decidas por mí.", 3.4f);
        yield return NarrativeManager.I.Say(Who.Eco, "...", 1.6f);
        yield return eco.GlitchOut(1.6f); eco.gameObject.SetActive(false); AudioManager.I.SetTension(0);
        yield return RoomTransformation();
        // nota final + mensaje + créditos
        yield return U.Wait(1.5f); NarrativeManager.I.ShowNote("final"); while (UIManager.I.Modal) yield return null;
        GameController.I.SaveProgress(GameController.Scenes.Length - 1);
        yield return FinalScreen();
    }

    /// <summary>RoomTransformationManager: la habitación se reordena de forma visible y progresiva.</summary>
    IEnumerator RoomTransformation()
    {
        AudioManager.I.PlayMusic("epilogue_rose_song", 0.7f, 3f);
        StartCoroutine(OrbitCam());
        var P = room.props; System.Func<int, int, IEnumerator> group = (a, b) => GroupTween(a, b);
        yield return NarrativeManager.I.Say(Who.Narr, "Nada desaparece. Todo vuelve a su lugar.", 3f);
        // 1 cama   2 muebles   3 libros y papeles   (los props se registraron en ese orden)
        int n = P.Count; int[] cut = { 0, 3, 3 + 1 + 0, n };
        yield return GroupAll(P, 0.0f, 0.34f, 2.4f); AudioManager.I.Sfx("sparkle", 0.6f);
        yield return GroupAll(P, 0.34f, 0.67f, 2.4f); AudioManager.I.Sfx("sparkle", 0.6f);
        yield return GroupAll(P, 0.67f, 1.0f, 2.4f); AudioManager.I.Sfx("sparkle", 0.7f);
        room.clothes.t.gameObject.SetActive(false);
        yield return NarrativeManager.I.Say(Who.Narr, "Las cortinas se abren. La luz fría se vuelve cálida.", 3f);
        Color a0 = RenderSettings.ambientLight; Color bg0 = cam.backgroundColor; var moonMat = room.moonR.sharedMaterial;
        foreach (var e in room.extras) { e.SetActive(true); e.transform.localScale = e.transform.localScale; }
        yield return U.Tween(7f, k =>
        {
            room.SetWarm(k); RenderSettings.ambientLight = Color.Lerp(a0, new Color(0.88f, 0.76f, 0.76f), k); cam.backgroundColor = Color.Lerp(bg0, Pal.H("#F5B9A5"), k);
            room.ceilL.color = Color.Lerp(Pal.H("#9A6CD0"), Pal.H("#FFE2C8"), k); room.ceilL.intensity = Mathf.Lerp(0.35f, 1.6f, k); room.lampL.intensity = Mathf.Lerp(0.5f, 2.2f, k); if (sad != null) sad.Set(1f - k); room.candleL.intensity = Mathf.Lerp(0.8f, 1.4f, k);
            room.moonL.color = Color.Lerp(Pal.H("#8C6CFF"), Pal.H("#FFD2A0"), k); room.moonL.intensity = Mathf.Lerp(0.4f, 1.5f, k); room.moonL.transform.rotation = Quaternion.Euler(Mathf.Lerp(38, 22, k), 190, 0);
            moonMat.color = Color.Lerp(Pal.H("#E8E4FF"), Pal.H("#FFC08A"), k); moonMat.SetColor("_EmissionColor", moonMat.color * 1.2f);
        });
        AudioManager.I.Sfx("sparkle", 0.8f);
        ari.pose = Pose.Celebrate; yield return U.Wait(1.2f); ari.pose = Pose.Idle;
        yield return NarrativeManager.I.Say(Who.Ari, "No borré nada. Aprendí a convivir con todo.", 4f);
    }
    IEnumerator GroupTween(int a, int b) { yield break; }
    IEnumerator GroupAll(List<BedroomBuilder.Prop> P, float f0, float f1, float dur)
    {
        int a = Mathf.RoundToInt(P.Count * f0), b = Mathf.RoundToInt(P.Count * f1); float t = 0;
        while (t < dur) { t += Time.deltaTime; float k = U.Ease(t / dur); for (int i = a; i < b; i++) { float d = Mathf.Clamp01(k * 1.4f - (i - a) / (float)Mathf.Max(1, b - a) * 0.4f); P[i].Set(d); } yield return null; }
        for (int i = a; i < b; i++) P[i].Set(1);
    }
    IEnumerator OrbitCam() { float a = 0; Vector3 c = new Vector3(0.5f, 1.2f, 0.6f); while (true) { a += Time.deltaTime * 0.12f; camT.position = new Vector3(c.x + Mathf.Sin(a) * 2.6f - 0.8f, 1.7f, -1.8f + Mathf.Cos(a) * 0.5f); camT.rotation = Quaternion.Slerp(camT.rotation, Quaternion.LookRotation(c - camT.position), Time.deltaTime * 2f); yield return null; } }

    IEnumerator FinalScreen()
    {
        yield return UIManager.I.Fade(1, 1.5f);
        var hud = UIManager.I.NewHud(); UIManager.I.ExtraModal = true; Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        UIManager.Img(hud, new Color(0.96f, 0.83f, 0.88f, 1f), new Vector4(0, 0, 1, 1), "bg");
        UIManager.Txt(hud, "Superar los recuerdos no significa borrarlos.\nSignifica aprender a aceptarlos y continuar.", 54, Pal.H("#5B3A7A"), TextAnchor.MiddleCenter, new Vector4(0.1f, 0.55f, 0.9f, 0.85f), false);
        UIManager.Txt(hud, "YOU SEEM PRETTY SAD", 36, Pal.H("#9A7BB5"), TextAnchor.MiddleCenter, new Vector4(0.1f, 0.45f, 0.9f, 0.53f), false);
        UIManager.Btn(hud, "Créditos", new Vector4(0.38f, 0.32f, 0.62f, 0.4f), () => UIManager.I.ShowCredits());
        UIManager.Btn(hud, "Volver al menú", new Vector4(0.38f, 0.21f, 0.62f, 0.29f), () => { UIManager.I.ExtraModal = false; GameController.I.ToMenu(); });
        bool portal = !string.IsNullOrEmpty(GameController.PortalUrl);
        UIManager.Btn(hud, portal ? "Regresar al portal" : "Salir", new Vector4(0.38f, 0.1f, 0.62f, 0.18f), () => { if (portal) Application.OpenURL(GameController.PortalUrl); else GameController.I.Quit(); });
        yield return UIManager.I.Fade(0, 1.2f);
    }
}

