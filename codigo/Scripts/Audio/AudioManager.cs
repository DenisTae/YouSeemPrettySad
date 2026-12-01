using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Música por capítulo (Resources/Audio), capas dinámicas de tensión, distorsión progresiva,
/// efectos sintetizados por código y voces (clips en Resources/Voice/{id} o "blips" sintetizados).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager I;
    AudioSource music, music2, drone, buzz, voice;
    string curName = ""; float musicBase = 0.8f, musicScale = 1f, outMul = 1f, tension, tensionTarget, distortion;
    string prevName; float prevTime, prevBase = 0.8f, resumeAt = -1f; Transform listener;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly List<AudioSource> pool = new List<AudioSource>();
    Coroutine fadeCo;
#if !UNITY_WEBGL
    AudioDistortionFilter dist; AudioDistortionFilter voiceDist;
#endif
    const int SR = 22050;

    void Awake()
    {
        if (I != null) { Destroy(this); return; }
        I = this; Application.runInBackground = true;
        foreach (var al in FindObjectsByType<AudioListener>(FindObjectsInactive.Include)) al.enabled = false;
        var lg = new GameObject("AudioListener"); lg.transform.SetParent(transform); listener = lg.transform; lg.AddComponent<AudioListener>(); AudioListener.pause = false;
        music = Src("music", true); music2 = Src("music2", true);
        drone = Src("drone", true); buzz = Src("buzz", true); voice = Src("voice", false);
        drone.clip = Synth.Drone(); buzz.clip = Synth.Fuzz(); drone.volume = 0; buzz.volume = 0; drone.Play(); buzz.Play();
#if !UNITY_WEBGL
#endif
        for (int i = 0; i < 10; i++) { var s = Src("sfx" + i, false); pool.Add(s); }
    }
    AudioSource Src(string n, bool loop) { var g = new GameObject(n); g.transform.SetParent(transform); var s = g.AddComponent<AudioSource>(); s.playOnAwake = false; s.loop = loop; s.spatialBlend = 0; return s; }

    void Update()
    {
        tension = Mathf.MoveTowards(tension, tensionTarget, Time.unscaledDeltaTime * (tensionTarget > tension ? 0.7f : 0.25f));
        var gc = GameController.I; float vm = gc ? gc.VolMusic : 0.8f;
        float tn = Mathf.Max(tension, sat); drone.volume = tn * 0.5f * vm; buzz.volume = tn * tn * 0.35f * vm;
        drone.pitch = 1f + tension * 0.08f;
        if (loopClip != null && music.clip == loopClip && music.isPlaying)   // bucle de una sección: al llegar al final vuelve al segundo "loopFrom"
        {
            float tm = music.time; if (tm >= loopClip.length - 0.15f || (lastT > loopFrom + 2f && tm < loopFrom - 1f)) { music.time = loopFrom; tm = loopFrom; } lastT = tm;
        }
        if (!fading) music.volume = Mathf.Clamp01(musicBase * musicScale * outMul * vm * (Time.timeScale == 0 ? 0.35f : 1f) * (1f + 0.5f * sat));
#if !UNITY_WEBGL
        if (dist == null && music.clip != null) { dist = music.gameObject.AddComponent<AudioDistortionFilter>(); dist.distortionLevel = 0; }
        if (voiceDist == null && voice.clip != null) { voiceDist = voice.gameObject.AddComponent<AudioDistortionFilter>(); voiceDist.distortionLevel = 0; }
        if (dist != null) dist.distortionLevel = Mathf.Clamp01(distortion + tn * 0.35f + sat * 0.6f);
#endif
    }
    bool fading; float sat;
    void LateUpdate()
    {
        // un único oído que sigue a la cámara activa: el audio nunca se queda sin listener
        Camera best = null; foreach (var c in Camera.allCameras) if (c.enabled && c.gameObject.activeInHierarchy && c.targetTexture == null && (best == null || c.depth >= best.depth)) best = c;
        if (best != null) listener.SetPositionAndRotation(best.transform.position, best.transform.rotation);
        lisT -= Time.unscaledDeltaTime; if (lisT <= 0) { lisT = 1f; foreach (var al in FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude)) if (al.transform != listener && al.enabled) al.enabled = false; }
    }
    float lisT;

    public void RefreshVolumes() { }
    /// <summary>La música se "satura": distorsión, subida de volumen y desafinación breve (al perder una vida).</summary>
    public void Saturate(float dur) { StartCoroutine(SatRoutine(dur)); }
    IEnumerator SatRoutine(float dur)
    {
        float t = 0; Sfx("glitch", 1f); Sfx("heart", 1f);
        while (t < dur) { t += Time.unscaledDeltaTime; float e = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI); sat = e; music.pitch = 1f - 0.12f * e + Mathf.Sin(t * 40f) * 0.02f * e; yield return null; }
        sat = 0; music.pitch = 1f;
    }

    // ───────── Música ─────────
    AudioClip loopClip; float loopFrom, lastT;
    /// <summary>Reproduce <paramref name="primary"/> desde el segundo <paramref name="startSec"/> y, al terminar, vuelve a ese mismo punto (bucle de la sección final). Si el archivo largo no existe o es más corto, usa <paramref name="fallback"/> completo en bucle.</summary>
    public void PlayLoopedFrom(string primary, float startSec, string fallback, float vol = 0.8f, float fade = 1.2f)
    {
        var c = Clip(primary);
        if (c != null && c.length > startSec + 8f) { loopClip = c; loopFrom = startSec; lastT = startSec; resumeAt = startSec; PlayMusic(primary, vol, fade, true); }
        else { loopClip = null; PlayMusic(fallback, vol, fade); }
    }
    public AudioClip Clip(string name) { if (!clips.TryGetValue(name, out var c)) { c = Resources.Load<AudioClip>("Audio/" + name); clips[name] = c; } return c; }
    public void PlayMusic(string name, float vol = 0.8f, float fade = 1.2f, bool restart = false)
    {
        if (curName == name && music.isPlaying && !restart) return;
        var c = Clip(name); if (c == null) { Debug.LogWarning("Falta música: Resources/Audio/" + name); return; }
        float off = resumeAt > 0f ? resumeAt : 0f;
        curName = name; musicBase = vol; YSPSMusic.Begin(name, c, music, off);
        if (outCo != null) { StopCoroutine(outCo); outCo = null; }
        if (fadeCo != null) StopCoroutine(fadeCo); fadeCo = StartCoroutine(Cross(c, fade));
    }
    /// <summary>Transición entre canciones: la anterior baja de volumen y la nueva sube con suavidad. Si la anterior ya estaba bajada (fin de nivel), la nueva sube despacio desde el silencio.</summary>
    IEnumerator Cross(AudioClip c, float fade)
    {
        fading = true; float v0 = music.isPlaying ? music.volume : 0f, t = 0;
        if (v0 > 0.03f) { float d = Mathf.Max(0.2f, fade * 0.5f); while (t < d) { t += Time.unscaledDeltaTime; music.volume = Mathf.Lerp(v0, 0, Ease(t / d)); yield return null; } }
        music.volume = 0f; music.clip = c; music.loop = true; music.Play(); outMul = 1f; FreeOldMusic(c); if (resumeAt >= 0f) { music.time = Mathf.Clamp(resumeAt, 0f, Mathf.Max(0f, c.length - 0.3f)); resumeAt = -1f; }
        float inD = v0 > 0.03f ? Mathf.Max(0.3f, fade * 0.5f) : Mathf.Max(fade, 2.4f); t = 0;
        while (t < inD)
        {
            t += Time.unscaledDeltaTime; float vm = GameController.I ? GameController.I.VolMusic : 0.8f;
            music.volume = Mathf.Clamp01(musicBase * musicScale * vm * (Time.timeScale == 0 ? 0.35f : 1f)) * Ease(t / inD); yield return null;
        }
        fading = false;
    }
    /// <summary>Libera de memoria las canciones de capítulos anteriores (solo se queda la que suena).</summary>
    void FreeOldMusic(AudioClip keep)
    {
        var del = new List<string>(); foreach (var kv in clips) if (kv.Value != null && kv.Value != keep && kv.Key.IndexOf("sfx_") != 0 && kv.Value.length > 20f) del.Add(kv.Key);
        foreach (var k in del) { var c = clips[k]; clips.Remove(k); if (c != music2.clip) Resources.UnloadAsset(c); }
    }
    static float Ease(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
    /// <summary>Fin de nivel: el volumen baja poco a poco hasta el silencio; la siguiente canción entra después con su propia subida.</summary>
    public void FadeOutMusic(float dur = 3f)
    {
        if (outCo != null) StopCoroutine(outCo); outCo = StartCoroutine(OutRoutine(dur));
    }
    Coroutine outCo;
    /// <summary>true mientras el volumen del nivel que termina sigue bajando.</summary>
    public bool FadingOut => outCo != null;
    IEnumerator OutRoutine(float dur)
    {
        float t = 0, m0 = outMul;
        while (t < dur) { t += Time.unscaledDeltaTime; outMul = Mathf.Lerp(m0, 0f, Ease(t / dur)); yield return null; }
        outMul = 0f; outCo = null;
    }
    public void StopMusic(float fade = 1f) { curName = ""; if (outCo != null) { StopCoroutine(outCo); outCo = null; } outMul = 1f; if (fadeCo != null) StopCoroutine(fadeCo); fadeCo = StartCoroutine(FadeOut(fade)); }
    IEnumerator FadeOut(float f) { fading = true; float v0 = music.volume, t = 0; while (t < f) { t += Time.unscaledDeltaTime; music.volume = Mathf.Lerp(v0, 0, t / f); yield return null; } music.Stop(); fading = false; }
    public string Current => curName;
    /// <summary>Estado de la música para las pruebas (QA).</summary>
    public string Dbg() { return curName + " t=" + music.time.ToString("0.0") + " vol=" + music.volume.ToString("0.00") + " fadeOut=" + outMul.ToString("0.00") + " beat=" + YSPSMusic.BeatPos.ToString("0.0") + " bpm=" + YSPSMusic.Bpm + " play=" + music.isPlaying + " len=" + (music.clip ? music.clip.length.ToString("0.0") : "-"); }
    /// <summary>Guarda qué pista suena y en qué segundo, para retomarla donde se quedó (minijuegos dentro de un nivel).</summary>
    public void PushMusic() { prevName = curName; prevBase = musicBase; prevTime = music.isPlaying ? music.time : 0f; }
    public void PopMusic()
    {
        if (string.IsNullOrEmpty(prevName)) return; var n = prevName; resumeAt = prevTime; PlayMusic(n, prevBase, 0.8f, true);
    }

    public void SetTension(float t) { tensionTarget = Mathf.Clamp01(t); }
    public void SetMusicScale(float s) { musicScale = s; }
    public void SetDistortion(float d) { distortion = Mathf.Clamp01(d); }

    // ───────── Efectos ─────────
    /// <summary>Sintetiza por adelantado los efectos para que no haya tirones la primera vez que suenan.</summary>
    public void Prewarm(params string[] ids) { foreach (var i in ids) GetSfx(i); }
    AudioClip GetSfx(string id) { if (!clips.TryGetValue("sfx_" + id, out var c)) { c = Synth.Make(id); clips["sfx_" + id] = c; } return c; }
    public void Sfx(string id, float vol = 1f, float pitch = 1f, Vector3? at = null)
    {
        var c = GetSfx(id); if (c == null) return;
        AudioSource s = null; foreach (var p in pool) if (!p.isPlaying) { s = p; break; } if (s == null) s = pool[0];
        s.clip = c; s.pitch = pitch; s.volume = vol * (GameController.I ? GameController.I.VolSfx : 0.9f);
        if (at.HasValue) { s.transform.position = at.Value; s.spatialBlend = 1f; s.minDistance = 3; s.maxDistance = 45; s.rolloffMode = AudioRolloffMode.Linear; } else s.spatialBlend = 0;
        s.Play();
    }
    /// <summary>Bucle de efecto (motor, derrape, zumbido) anclado a un objeto.</summary>
    public AudioSource Loop(string id, Transform parent, float vol, bool spatial = false)
    {
        var g = new GameObject("loop_" + id); g.transform.SetParent(parent, false); var s = g.AddComponent<AudioSource>();
        s.clip = GetSfx(id); s.loop = true; s.volume = vol; s.spatialBlend = spatial ? 1 : 0; s.minDistance = 3; s.maxDistance = 60; s.rolloffMode = AudioRolloffMode.Linear; s.Play(); return s;
    }

    // ───────── Voces ─────────
    public void Voice(bool eco, string text, string id = null)
    {
        float vv = GameController.I ? GameController.I.VolVoice : 1f;
        AudioClip c = null; if (!string.IsNullOrEmpty(id)) c = Resources.Load<AudioClip>("Voice/" + id);
        if (c == null) c = Synth.Blips(eco, text);
        voice.clip = c; voice.volume = (eco ? 0.55f : 0.4f) * vv; voice.pitch = eco ? 0.88f : 1f; voice.Play();
#if !UNITY_WEBGL
        if (voiceDist != null) voiceDist.distortionLevel = eco ? 0.3f : 0f;   // tratamiento distinto para El Eco
#endif
    }
}

/// <summary>Sintetizador sencillo de efectos (mono, 22 kHz).</summary>
public static class Synth
{
    const int SR = 22050; static System.Random rnd = new System.Random(7);
    static float N() => (float)(rnd.NextDouble() * 2 - 1);
    static AudioClip C(string n, float[] d) { var c = AudioClip.Create(n, d.Length, 1, SR, false); c.SetData(d, 0); return c; }
    static float[] Buf(float sec) => new float[Mathf.Max(1, (int)(sec * SR))];
    static float Wave(int type, float ph) { ph -= Mathf.Floor(ph); switch (type) { case 1: return ph < 0.5f ? 1 : -1; case 2: return ph * 2 - 1; case 3: return 1 - 4 * Mathf.Abs(ph - 0.5f); default: return Mathf.Sin(ph * 6.2832f); } }
    static void Tone(float[] b, float t0, float dur, float f0, float f1, float vol, int wave, float decay)
    {
        int s = (int)(t0 * SR), n = (int)(dur * SR); float ph = 0;
        for (int i = 0; i < n && s + i < b.Length; i++) { float k = i / (float)n; float f = Mathf.Lerp(f0, f1, k); ph += f / SR; b[s + i] += Wave(wave, ph) * vol * Mathf.Exp(-k * decay) * Mathf.Min(1, i / 60f); }
    }
    static void Noise(float[] b, float t0, float dur, float vol, float decay, float lp = 1f)
    {
        int s = (int)(t0 * SR), n = (int)(dur * SR); float y = 0;
        for (int i = 0; i < n && s + i < b.Length; i++) { float k = i / (float)n; y = Mathf.Lerp(y, N(), lp); b[s + i] += y * vol * Mathf.Exp(-k * decay); }
    }
    static float Hz(int semis) => 261.63f * Mathf.Pow(2, semis / 12f);

    public static AudioClip Make(string id)
    {
        float[] b;
        if (id.StartsWith("piano")) { int k = int.Parse(id.Substring(5)); int[] sc = { 0, 2, 4, 5, 7, 9, 11, 12 }; b = Buf(0.9f); float f = Hz(sc[k % 8]); Tone(b, 0, 0.9f, f, f, 0.5f, 3, 4); Tone(b, 0, 0.9f, f * 2, f * 2, 0.15f, 0, 6); return C(id, b); }
        switch (id)
        {
            case "click": b = Buf(0.05f); Tone(b, 0, 0.05f, 1300, 900, 0.4f, 0, 5); break;
            case "dice": b = Buf(1.3f); for (int i = 0; i < 9; i++) Noise(b, i * 0.13f * (1 + i * 0.04f), 0.05f, 0.6f / (1 + i * 0.25f), 6, 0.35f); break;
            case "step": b = Buf(0.14f); Noise(b, 0, 0.14f, 0.5f, 7, 0.12f); Tone(b, 0, 0.1f, 90, 60, 0.3f, 0, 6); break;
            case "door": b = Buf(0.7f); Tone(b, 0, 0.7f, 140, 90, 0.25f, 2, 2); Noise(b, 0, 0.7f, 0.12f, 2, 0.08f); break;
            case "slam": b = Buf(0.4f); Noise(b, 0, 0.4f, 0.8f, 5, 0.2f); Tone(b, 0, 0.3f, 80, 40, 0.6f, 0, 5); break;
            case "key": b = Buf(0.9f); Tone(b, 0, 0.9f, 880, 880, 0.35f, 0, 4); Tone(b, 0.12f, 0.8f, 1320, 1320, 0.3f, 0, 4); Tone(b, 0.25f, 0.65f, 1760, 1760, 0.25f, 0, 5); break;
            case "ping": b = Buf(0.7f); Tone(b, 0, 0.7f, 1760, 1760, 0.4f, 0, 5); Tone(b, 0, 0.7f, 2637, 2637, 0.15f, 0, 7); break;
            case "hit": b = Buf(0.35f); Tone(b, 0, 0.3f, 120, 45, 0.8f, 0, 5); Noise(b, 0, 0.2f, 0.5f, 8, 0.3f); break;
            case "life": b = Buf(0.7f); Tone(b, 0, 0.7f, 520, 90, 0.5f, 2, 2.5f); Noise(b, 0, 0.5f, 0.3f, 4, 0.6f); break;
            case "paper": b = Buf(0.35f); Noise(b, 0, 0.35f, 0.35f, 3, 0.45f); break;
            case "place": b = Buf(0.15f); Tone(b, 0, 0.15f, 700, 520, 0.4f, 0, 8); break;
            case "done": b = Buf(1.2f); int[] ar = { 0, 4, 7, 12 }; for (int i = 0; i < 4; i++) Tone(b, i * 0.14f, 1f, Hz(ar[i]), Hz(ar[i]), 0.3f, 0, 3.5f); break;
            case "jump": b = Buf(0.25f); Tone(b, 0, 0.25f, 300, 700, 0.3f, 0, 3); break;
            case "land": b = Buf(0.2f); Tone(b, 0, 0.2f, 100, 50, 0.6f, 0, 6); Noise(b, 0, 0.1f, 0.3f, 8, 0.2f); break;
            case "slide": b = Buf(0.5f); Noise(b, 0, 0.5f, 0.35f, 2.5f, 0.25f); break;
            case "crack": b = Buf(0.7f); for (int i = 0; i < 7; i++) Noise(b, i * 0.09f, 0.03f, 0.7f, 6, 0.9f); Tone(b, 0, 0.6f, 70, 50, 0.3f, 2, 3); break;
            case "crumble": b = Buf(1.3f); Noise(b, 0, 1.3f, 0.6f, 2.2f, 0.05f); Tone(b, 0, 1.2f, 55, 35, 0.5f, 0, 2); break;
            case "whoosh": b = Buf(0.5f); Noise(b, 0, 0.5f, 0.4f, 1.5f, 0.15f); break;
            case "glitch": b = Buf(0.5f); for (int i = 0; i < 6; i++) Tone(b, i * 0.07f, 0.06f, 200 + N() * 400, 100 + N() * 600, 0.3f, 1, 1); break;
            case "heart": b = Buf(1f); Tone(b, 0, 0.2f, 60, 40, 0.8f, 0, 6); Tone(b, 0.22f, 0.2f, 55, 38, 0.6f, 0, 6); break;
            case "beep": b = Buf(0.3f); Tone(b, 0, 0.3f, 620, 620, 0.4f, 3, 2); break;
            case "go": b = Buf(0.8f); Tone(b, 0, 0.8f, 940, 940, 0.4f, 3, 1.5f); Tone(b, 0, 0.8f, 1410, 1410, 0.2f, 0, 1.5f); break;
            case "sparkle": b = Buf(1.2f); for (int i = 0; i < 8; i++) Tone(b, i * 0.09f, 0.5f, 1200 + i * 230, 1200 + i * 230, 0.2f, 0, 5); break;
            case "flash": b = Buf(0.06f); Tone(b, 0, 0.06f, 900, 700, 0.3f, 1, 5); break;
            case "buzz": b = Buf(1f); Tone(b, 0, 1, 120, 120, 0.25f, 1, 0); Tone(b, 0, 1, 240, 240, 0.12f, 2, 0); break;
            case "engine": b = Buf(0.5f); for (int i = 0; i < b.Length; i++) { float t = i / (float)SR; b[i] = (Wave(2, t * 60) * 0.4f + Wave(1, t * 120) * 0.2f + Wave(0, t * 180) * 0.15f) * 0.6f; } break;
            case "drift": b = Buf(1f); Noise(b, 0, 1, 0.3f, 0, 0.35f); break;
            case "boost": b = Buf(0.6f); Tone(b, 0, 0.6f, 200, 900, 0.4f, 2, 1.5f); Noise(b, 0, 0.6f, 0.2f, 2, 0.3f); break;
            default: b = Buf(0.1f); Tone(b, 0, 0.1f, 500, 500, 0.3f, 0, 5); break;
        }
        if (id == "buzz" || id == "engine" || id == "drift") { }
        return C(id, b);
    }
    public static AudioClip Drone()
    {
        var b = Buf(4f); for (int i = 0; i < b.Length; i++) { float t = i / (float)SR; b[i] = (Mathf.Sin(t * 6.2832f * 55) * 0.4f + Mathf.Sin(t * 6.2832f * 58.3f) * 0.35f + Mathf.Sin(t * 6.2832f * 82.5f) * 0.2f + Mathf.Sin(t * 6.2832f * 3.2f) * 0.1f) * 0.7f; }
        return C("drone", b);
    }
    public static AudioClip Fuzz()
    {
        var b = Buf(2f); float y = 0; for (int i = 0; i < b.Length; i++) { y = Mathf.Lerp(y, N(), 0.18f); float t = i / (float)SR; b[i] = Mathf.Clamp(y * 3f + Wave(2, t * 110) * 0.3f, -1, 1) * 0.5f; }
        return C("fuzz", b);
    }
    /// <summary>Voz sintetizada (blips). Arivelle: suave y aguda. El Eco: grave, dentada y con ruido.</summary>
    public static AudioClip Blips(bool eco, string text)
    {
        int n = Mathf.Clamp(text.Length / 2, 4, 90); float dur = n * 0.075f + 0.1f; var b = Buf(dur); var r = new System.Random(text.Length * 31 + (eco ? 5 : 1));
        for (int i = 0; i < n; i++)
        {
            float f = eco ? 80 + (float)r.NextDouble() * 60 : 330 + (float)r.NextDouble() * 220;
            Tone(b, i * 0.075f, 0.07f, f, f * 0.97f, eco ? 0.4f : 0.25f, eco ? 2 : 0, 3);
            if (eco) { Tone(b, i * 0.075f, 0.07f, f * 1.5f, f * 1.5f, 0.15f, 1, 3); Noise(b, i * 0.075f, 0.05f, 0.1f, 4, 0.5f); }
        }
        return C("voice", b);
    }
}
