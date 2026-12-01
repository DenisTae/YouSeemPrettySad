using System.Collections;
using UnityEngine;

public enum SceneKind { MainMenu, Prologue, Level1, Puzzles, Level2, Level3, Level4, Epilogue }

/// <summary>
/// Arranque automático: al pulsar Play en CUALQUIER escena (aunque esté vacía) se crean los sistemas y se construye el juego.
/// También puedes arrastrar este componente a un objeto si prefieres verlo en la escena.
/// </summary>
public class SceneBootstrap : MonoBehaviour
{
    public SceneKind kind = SceneKind.MainMenu;
    static readonly string[] Names = { "MainMenu", "Bedroom_Prologue", "Level1_Less", "MainMenu", "Level2_TheCure", "Level3_StupidSong", "Level4_CigaretteSmoke", "Bedroom_Epilogue" };

    public static void EnsureSystems()
    {
        if (GameController.I != null) return;
        var g = new GameObject("_Systems"); DontDestroyOnLoad(g);
        g.AddComponent<GameController>(); g.AddComponent<NarrativeManager>(); g.AddComponent<AudioManager>(); g.AddComponent<UIManager>();
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Auto()
    {
        if (!Application.isPlaying || FindAnyObjectByType<SceneBootstrap>() != null) return;
        EnsureSystems(); if (!GameController.I.Started) GameController.I.Begin("MainMenu");
    }
    void Awake() { EnsureSystems(); }
    void Start() { if (!GameController.I.Started) GameController.I.Begin(Names[(int)kind]); }

    public static SceneKind KindOf(string scene)
    {
        switch (scene) { case "Bedroom_Prologue": return SceneKind.Prologue; case "Level1_Less": return SceneKind.Level1; case "Level2_TheCure": return SceneKind.Level2; case "Level3_StupidSong": return SceneKind.Level3; case "Level4_CigaretteSmoke": return SceneKind.Level4; case "Bedroom_Epilogue": return SceneKind.Epilogue; default: return SceneKind.MainMenu; }
    }
    public static void Spawn(SceneKind kind)
    {
        var g = new GameObject("Capitulo_" + kind);
        switch (kind)
        {
            case SceneKind.MainMenu: g.AddComponent<MenuScene>(); break;
            case SceneKind.Prologue: g.AddComponent<BedroomScene>().epilogue = false; break;
            case SceneKind.Epilogue: g.AddComponent<BedroomScene>().epilogue = true; break;
            case SceneKind.Level1: g.AddComponent<DiceBoardManager>(); break;
            case SceneKind.Level2: g.AddComponent<HospitalScene>(); break;
            case SceneKind.Level3: g.AddComponent<RunnerController>(); break;
            case SceneKind.Level4: g.AddComponent<RaceManager>(); break;
        }
    }
}

/// <summary>Menú principal: la habitación de Arivelle de fondo + música "making the bed" (desde 1:19).</summary>
public class MenuScene : MonoBehaviour
{
    Camera cam; float a; Humanoid walker;
    void Start()
    {
        Time.timeScale = 1; Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        var room = new BedroomBuilder(); room.Build(false);
        cam = U.MakeCamera(Pal.H("#0B0618"), 50); cam.cullingMask &= ~(1 << MirrorSurface.ReflOnlyLayer); Fx.Setup(cam, 0.9f, 0.45f, Pal.H("#D8D4E6"), -40f); ScreenGrade.Create(transform, 0.85f);
        AudioManager.I.PlayMusic("menu_making_the_bed", 0.75f, 1.5f); AudioManager.I.SetTension(0); AudioManager.I.SetDistortion(0);
        // Arivelle camina por el cuarto y se detiene frente al espejo: su reflejo se ve de verdad
        walker = Humanoid.CreateArivelle(room.root.transform, Outfit.Hoodie); U.SetLayer(walker.gameObject, MirrorSurface.RealLayer); walker.transform.position = new Vector3(0.3f, 0f, -1.2f); walker.transform.rotation = Quaternion.Euler(0, 90, 0);
        var dbl = Humanoid.CreateArivelle(room.root.transform, Outfit.Hoodie); U.SetLayer(dbl.gameObject, MirrorSurface.ReflOnlyLayer);
        var rd = walker.gameObject.AddComponent<ReflectionDouble>(); rd.src = walker; rd.dbl = dbl; rd.delay = 0;
        StartCoroutine(WalkLoop());
        var hud = UIManager.I.NewHud(); var gc = GameController.I;
        // velo degradado a la izquierda para que el título y los botones se lean sobre la habitación
        var gt = new Texture2D(64, 4, TextureFormat.RGBA32, false); gt.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < 64; x++) { float k = Mathf.Clamp01(1f - x / 63f); k = k * k * (3 - 2 * k); for (int yy = 0; yy < 4; yy++) gt.SetPixel(x, yy, new Color(0.09f, 0.03f, 0.16f, 0.88f * k)); }
        gt.Apply(); var vel = new GameObject("velo", typeof(RectTransform)); vel.transform.SetParent(hud, false); UIManager.R(vel, new Vector4(0, 0, 0.62f, 1)); var vr = vel.AddComponent<UnityEngine.UI.RawImage>(); vr.texture = gt; vr.raycastTarget = false;
        var bar = UIManager.Img(hud, new Color(1f, 0.55f, 0.78f, 0.9f), new Vector4(0.058f, 0.545f, 0.46f, 0.549f), "linea"); bar.raycastTarget = false;
        var t1 = UIManager.Txt(hud, "YOU SEEM", 210, Pal.Pink, TextAnchor.MiddleLeft, new Vector4(0.05f, 0.76f, 0.7f, 0.98f)); if (Application.platform == RuntimePlatform.WebGLPlayer) { t1.horizontalOverflow = HorizontalWrapMode.Overflow; t1.resizeTextForBestFit = true; t1.resizeTextMinSize = 60; t1.resizeTextMaxSize = 165; } t1.gameObject.AddComponent<UIWobble>().amp = 5f;
        var t2 = UIManager.Txt(hud, "PRETTY SAD", 210, Pal.Lav, TextAnchor.MiddleLeft, new Vector4(0.05f, 0.58f, 0.7f, 0.8f)); if (Application.platform == RuntimePlatform.WebGLPlayer) { t2.horizontalOverflow = HorizontalWrapMode.Overflow; t2.resizeTextForBestFit = true; t2.resizeTextMinSize = 60; t2.resizeTextMaxSize = 150; } var w2 = t2.gameObject.AddComponent<UIWobble>(); w2.amp = 4f; w2.speed = 0.8f;
        UIManager.Txt(hud, "un juego sobre recordar sin quedarse atrapada", 44, Color.white, TextAnchor.MiddleLeft, new Vector4(0.058f, 0.49f, 0.6f, 0.55f));
        float y = 0.465f; int n = 0;
        if (gc.Progress > 1) { UIManager.Btn(hud, "Continuar", Row(ref y), gc.Continue, 44); n++; }
        UIManager.Btn(hud, "Jugar", Row(ref y), gc.NewGame, 44);
        UIManager.Btn(hud, "Instrucciones", Row(ref y), UIManager.I.ShowInstructions, 44);
        UIManager.Btn(hud, "Ajustes", Row(ref y), UIManager.I.ShowSettingsFromMenu, 44);
        UIManager.Btn(hud, "Créditos", Row(ref y), UIManager.I.ShowCredits, 44);
        bool portal = !string.IsNullOrEmpty(GameController.PortalUrl);
        UIManager.Btn(hud, portal ? "Regresar al portal" : "Salir", Row(ref y), () => { if (portal) Application.OpenURL(GameController.PortalUrl); else gc.Quit(); }, 44);
    }
    System.Collections.IEnumerator Go(float x, float yaw)
    {
        walker.transform.rotation = Quaternion.Euler(0, yaw, 0); walker.pose = Pose.Walk; walker.speed = 1f;
        while (Mathf.Abs(walker.transform.position.x - x) > 0.03f) { var p = walker.transform.position; p.x = Mathf.MoveTowards(p.x, x, 1.0f * Time.deltaTime); walker.transform.position = p; yield return null; }
        walker.pose = Pose.Idle; walker.speed = 0f;
    }
    System.Collections.IEnumerator WalkLoop()
    {
        while (true)
        {
            yield return Go(1.6f, 90f); yield return U.Wait(0.3f); walker.transform.rotation = Quaternion.Euler(0, 180, 0); yield return U.Wait(3.2f);   // se queda mirándose en el espejo
            yield return Go(2.9f, 90f); yield return U.Wait(0.8f); yield return Go(0.3f, -90f); yield return U.Wait(0.8f);
        }
    }
    static Vector4 Row(ref float y) { var v = new Vector4(0.06f, y - 0.07f, 0.34f, y); y -= 0.078f; return v; }
    void Update()
    {
        a += Time.deltaTime * 0.08f; if (cam) { cam.transform.position = new Vector3(0.4f + Mathf.Sin(a) * 0.3f, 1.6f, 1.9f); cam.transform.LookAt(new Vector3(0.1f + Mathf.Sin(a * 0.7f) * 0.2f, 1.2f, -2.6f)); }
    }
}
