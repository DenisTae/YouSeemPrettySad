using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controlador central. NADIE más modifica vidas ni progreso: todo pasa por aquí.
/// Persiste (DontDestroyOnLoad). Los "capítulos" son escenas virtuales: se destruye el mundo anterior y se construye el siguiente
/// dentro de la escena abierta, así funciona en CUALQUIER escena (incluida una vacía) sin archivos de escena.
/// </summary>
public class GameController : MonoBehaviour
{
    public static GameController I;
    public static readonly string[] Scenes = { "MainMenu", "Bedroom_Prologue", "Level1_Less", "Level2_TheCure", "Level3_StupidSong", "Level4_CigaretteSmoke", "Bedroom_Epilogue" };
    public static readonly string[] ChapterNames = { "", "Prólogo", "LESS", "THE CURE", "STUPID SONG", "CIGARETTE SMOKE", "Epílogo" };
    public const int MaxLives = 3;
    /// <summary>Si el juego se publica en un portal, pon aquí su URL para el botón "Regresar al portal".</summary>
    public static string PortalUrl = "";

    public int Lives = MaxLives;
    public bool Paused, Defeated, CanPause, Busy, Started;
    public float VolMusic = 0.8f, VolSfx = 0.9f, VolVoice = 1f;
    public bool ReduceFlash, ReduceShake, Subtitles = true;
    public event System.Action<int> LivesChanged;
    public event System.Action<bool> PausedChanged;

    public string CurrentScene { get; private set; } = "MainMenu";
    public int CurrentIndex { get { for (int i = 0; i < Scenes.Length; i++) if (Scenes[i] == CurrentScene) return i; return 0; } }
    public int Progress { get => PlayerPrefs.GetInt("ysps_progress", 0); private set { PlayerPrefs.SetInt("ysps_progress", value); PlayerPrefs.Save(); } }

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this; DontDestroyOnLoad(gameObject); LoadSettings();
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        // Atajos de desarrollo en cualquier escena: F1 prólogo, F2..F5 niveles 1-4, F6 epílogo, F12 menú
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && !Busy)
        {
            int go = kb.f1Key.wasPressedThisFrame ? 1 : kb.f2Key.wasPressedThisFrame ? 2 : kb.f3Key.wasPressedThisFrame ? 3 : kb.f4Key.wasPressedThisFrame ? 4 : kb.f5Key.wasPressedThisFrame ? 5 : kb.f6Key.wasPressedThisFrame ? 6 : kb.f12Key.wasPressedThisFrame ? 0 : -1;
            if (go >= 0) Load(Scenes[go]);
        }
#if UNITY_EDITOR
        if (kb != null && kb.f8Key.wasPressedThisFrame && !Defeated) LoseLife("prueba");   // F8 (solo editor): probar el recuerdo saturado
        if (kb != null && kb.f7Key.wasPressedThisFrame && FindAnyObjectByType<MemoryPuzzleManager>() == null) { PuzzleRequest.index = (PuzzleRequest.index + 1) % 5; PuzzleRequest.additive = false; PuzzleRequest.done = false; new GameObject("PuzzleRoot").AddComponent<MemoryPuzzleManager>(); }   // F7 (solo editor): probar el rompecabezas
#endif
#endif
        if (!Started) return;
        if (Inp.Pressed(K.Esc) && !Defeated && !Busy)
        {
            if (UIManager.I != null && UIManager.I.CloseTopModal()) return;
            if (CanPause) SetPaused(!Paused);
        }
    }

    public void SetPaused(bool p)
    {
        Paused = p; Time.timeScale = p ? 0f : 1f;   // todos los temporizadores usan tiempo escalado → se detienen
        if (UIManager.I != null) UIManager.I.ShowPause(p);
        PausedChanged?.Invoke(p);
    }

    // ───────── Entrada a un capítulo (escena virtual) ─────────
    void Teardown()
    {
        foreach (var g in SceneManager.GetActiveScene().GetRootGameObjects()) Destroy(g);
        Interactable.All.Clear();
    }
    /// <summary>Construye el capítulo indicado en la escena abierta (se llama al pulsar Play y en cada cambio de capítulo).</summary>
    public void Begin(string scene)
    {
        if (!Started) Teardown();
        Started = true; CurrentScene = scene; Time.timeScale = 1; Paused = false; Defeated = false; Busy = false; Lives = MaxLives; LivesChanged?.Invoke(Lives);
        CanPause = scene != "MainMenu";
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.fog = false;
        if (AudioManager.I != null) { AudioManager.I.SetTension(0); AudioManager.I.SetDistortion(0); AudioManager.I.SetMusicScale(1f); }
        if (UIManager.I != null) { UIManager.I.OnSceneLoaded(); StartCoroutine(UIManager.I.Fade(0, 0.9f)); }
        SceneBootstrap.Spawn(SceneBootstrap.KindOf(scene));
    }

    // ───────── Vidas / derrota ─────────
    public void GainLife() { if (Lives < MaxLives) { Lives++; LivesChanged?.Invoke(Lives); } }
    public void ResetLives() { Lives = MaxLives; LivesChanged?.Invoke(Lives); }
    /// <returns>true si Arivelle sigue viva</returns>
    public bool LoseLife(string why = "")
    {
        if (Defeated) return false;
        Lives = Mathf.Max(0, Lives - 1); LivesChanged?.Invoke(Lives);
        if (AudioManager.I) AudioManager.I.Sfx("life");
        if (UIManager.I) UIManager.I.Damage();
        if (Lives <= 0) { Defeat(why); return false; }
        return true;
    }
    public void Defeat(string why = "")
    {
        if (Defeated) return; Defeated = true; Time.timeScale = 0f;
        if (UIManager.I) UIManager.I.ShowGameOver(why);
    }
    /// <summary>Reinicia el capítulo actual desde su inicio; los capítulos completados se conservan.</summary>
    public void RestartChapter() { Time.timeScale = 1; Defeated = false; Paused = false; Busy = true; StartCoroutine(LoadRoutine(CurrentScene, null)); }

    // ───────── Flujo ─────────
    public void NewGame() { PlayerPrefs.DeleteKey("ysps_notes"); if (NarrativeManager.I) NarrativeManager.I.ResetFound(); Progress = 1; Load(Scenes[1]); }
    public void Continue() { int p = Mathf.Clamp(Progress, 1, Scenes.Length - 1); Load(Scenes[p]); }
    public void ToMenu() { Busy = true; StartCoroutine(LoadRoutine("MainMenu", null)); }
    public void Quit() { Application.Quit(); }

    public void Load(string scene, bool force = false)
    {
        if (Busy && !force) return; Busy = true; StartCoroutine(LoadRoutine(scene, null));
    }
    IEnumerator LoadRoutine(string scene, string[] ecoLines)
    {
        Time.timeScale = 1;
        if (UIManager.I) { UIManager.I.HidePanels(); yield return UIManager.I.Fade(1, 0.7f); }
        if (ecoLines != null && NarrativeManager.I != null)
            foreach (var l in ecoLines) yield return NarrativeManager.I.Say(Who.Eco, l, -1, true);
        while (AudioManager.I != null && AudioManager.I.FadingOut) yield return null;   // espera a que la música termine de bajar
        Teardown(); yield return null; Begin(scene);
    }

    /// <summary>Termina el capítulo actual: guarda progreso, El Eco habla en negro y se construye el siguiente.</summary>
    public void CompleteChapter()
    {
        if (Busy) return; Busy = true;
        if (AudioManager.I != null) AudioManager.I.FadeOutMusic(3.2f);   // la música baja poco a poco; la del siguiente nivel entra después
        int i = CurrentIndex; if (i + 1 > Progress) Progress = i + 1;
        int next = Mathf.Min(i + 1, Scenes.Length - 1);
        StartCoroutine(LoadRoutine(Scenes[next], NarrativeManager.EcoTransition(i)));
    }

    public void SaveProgress(int v) { if (v > Progress) Progress = v; }

    // ───────── Ajustes ─────────
    public void LoadSettings()
    {
        VolMusic = PlayerPrefs.GetFloat("v_m", 0.8f); VolSfx = PlayerPrefs.GetFloat("v_s", 0.9f); VolVoice = PlayerPrefs.GetFloat("v_v", 1f);
        ReduceFlash = PlayerPrefs.GetInt("r_f", 0) == 1; ReduceShake = PlayerPrefs.GetInt("r_s", 0) == 1; Subtitles = PlayerPrefs.GetInt("subs", 1) == 1;
    }
    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("v_m", VolMusic); PlayerPrefs.SetFloat("v_s", VolSfx); PlayerPrefs.SetFloat("v_v", VolVoice);
        PlayerPrefs.SetInt("r_f", ReduceFlash ? 1 : 0); PlayerPrefs.SetInt("r_s", ReduceShake ? 1 : 0); PlayerPrefs.SetInt("subs", Subtitles ? 1 : 0); PlayerPrefs.Save();
        if (AudioManager.I) AudioManager.I.RefreshVolumes();
    }
}
