using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Reloj de compás de las canciones de cada capítulo (Resources/Audio/*.ogg). Cada canción es un tramo recortado en su coro o en su parte
/// más fuerte, de un número exacto de tiempos, y vuelve a empezar sin corte. Las luces de colores leen de aquí en qué tiempo va la música:
/// se toma directamente la posición de reproducción del AudioSource, así parpadean pegadas al ritmo aunque la música se frene o se sature.
/// </summary>
public static class YSPSMusic
{
    //                                          bpm     inicio del primer tiempo (s)
    static readonly Dictionary<string, Vector2> T = new Dictionary<string, Vector2>
    {
        { "menu_making_the_bed", new Vector2(66.5f,  0f) },   // menú y habitación desordenada
        { "l1_less",             new Vector2(82.96f, 0f) },   // nivel 1
        { "puzzle_maggots",      new Vector2(82f,    0f) },   // minijuego del rompecabezas
        { "l2_the_cure",         new Vector2(71.98f, 0f) },   // nivel 2
        { "l3_stupid_song",      new Vector2(128f,   0f) },   // nivel 3
        { "l4_cigarette_smoke",  new Vector2(84f,    0f) },   // nivel 4
        { "epilogue_rose_song",  new Vector2(71f,    0f) },   // final
    };

    const float Lead = 0.05f;   // las luces se adelantan un poco para compensar la latencia del audio
    public static float Bpm = 90f, Beat0, T0;
    static AudioSource src; static AudioClip clip;

    /// <summary>Posición en tiempos (0,1,2…) dentro del tramo que suena. Vuelve a 0 en cada vuelta del bucle (siempre múltiplo de 4 tiempos).</summary>
    public static float BeatPos
    {
        get
        {
            float t = (src != null && clip != null && src.clip == clip && src.isPlaying) ? src.time : Time.unscaledTime - T0;
            return Mathf.Max(0f, (t + Lead - Beat0) * Bpm / 60f);
        }
    }
    /// <summary>Golpe de 1 a 0 al comienzo de cada tiempo (más alto "sharp" = más seco).</summary>
    public static float Pulse(float sharp = 3.5f) { float f = BeatPos % 1f; return Mathf.Exp(-f * sharp); }
    public static int Beat => Mathf.FloorToInt(BeatPos);

    public static void Begin(string name, AudioClip c, AudioSource s, float offset = 0f)
    {
        Vector2 v; if (T.TryGetValue(name, out v)) { Bpm = v.x; Beat0 = v.y; }
        clip = c; src = s; T0 = Time.unscaledTime - offset;
    }
}
