using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Comunicación tablero ↔ rompecabezas (el tablero carga la escena MemoryPuzzles en modo aditivo).</summary>
public static class PuzzleRequest { public static int index; public static bool additive, done, success; }

/// <summary>Imágenes de los rompecabezas y adornos, dibujadas por código (todas distintas).</summary>
public static class PuzzleArt
{
    static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
    static Color C(string h) => Pal.H(h);
    static void Squiggles(Tex t, float x0, float x1, float y, int words, float th, Color c, System.Random r)
    {
        float x = x0; while (x < x1 - 20) { float w = 18 + (float)r.NextDouble() * 50; if (x + w > x1) w = x1 - x; float px = x, py = y; for (int k = 1; k <= 5; k++) { float nx = x + w * k / 5f, ny = y + ((float)r.NextDouble() - 0.5f) * th * 3; t.Line(px, py, nx, ny, th, c); px = nx; py = ny; } x += w + 12; }
    }
    static void Person(Tex t, float x, float y, float h, Color body, Color hair)
    {
        t.Rect(x - h * 0.16f, y, x + h * 0.16f, y + h * 0.55f, body); t.Disc(x, y + h * 0.66f, h * 0.13f, body); t.Disc(x, y + h * 0.7f, h * 0.15f, hair, 1.2f, 0.95f); t.Rect(x - h * 0.12f, y - h * 0.4f, x - h * 0.02f, y, body * 0.9f); t.Rect(x + h * 0.02f, y - h * 0.4f, x + h * 0.12f, y, body * 0.9f);
    }
    public static Texture2D Polaroid()
    {
        if (cache.TryGetValue("p0", out var c)) return c;
        var r = new System.Random(11); var t = new Tex(720, 540, C("#F4E9DD")).Grad(C("#F2B4D3"), C("#6D4C9C"));
        for (int i = 0; i < 40; i++) t.Disc((float)r.NextDouble() * 720, 330 + (float)r.NextDouble() * 170, 1.5f, Color.white, 1, 0.8f);
        t.Disc(500, 300, 90, C("#FFC0DD"), 30, 0.9f).Disc(500, 300, 62, C("#FFE6F2"), 3);
        t.Tri(0, 90, 260, 250, 520, 90, C("#3B2860")).Tri(300, 90, 560, 230, 720, 90, C("#2C1D4C")).Rect(0, 90, 720, 150, C("#1F1438"));
        for (int i = 0; i <= 24; i++) { float x = 30 + i * 28; float y = 470 - Mathf.Sin(i / 24f * Mathf.PI) * 50; t.Disc(x, y, 5, i % 2 == 0 ? C("#FFE9A8") : C("#FFB6DA"), 3); }
        Person(t, 250, 150, 230, C("#1B1030"), C("#5A1713")); Person(t, 340, 150, 280, C("#140C26"), C("#1A0F2A")); t.Heart(560, 400, 18, C("#FF5FB8"));
        t.Rect(0, 0, 720, 90, C("#F4E9DD")).Rect(0, 0, 40, 540, C("#F4E9DD")).Rect(680, 0, 720, 540, C("#F4E9DD")).Rect(0, 500, 720, 540, C("#F4E9DD"));
        Squiggles(t, 60, 420, 45, 4, 2.4f, C("#6B3FA0"), r); t.Rect(660, 0, 720, 70, C("#E3D6C6"), 0.7f);
        return cache["p0"] = t.Noise(0.025f, 2).Make();
    }
    public static Texture2D Letter()
    {
        if (cache.TryGetValue("p1", out var c)) return c;
        var r = new System.Random(21); var t = new Tex(720, 540, C("#EBDDC4")).Noise(0.03f, 5);
        t.Rect(0, 0, 720, 20, C("#B49A7C"), 0.5f).Rect(0, 520, 720, 540, C("#D8C6A6"), 0.6f);
        for (int i = 0; i < 9; i++) { float y = 470 - i * 42; t.Rect(30, y - 1, 690, y + 1, C("#A99ABF"), 0.5f); Squiggles(t, 60, i < 7 ? 640 - (i % 3) * 60 : 300 - i * 20, y + 8, 1, 2.8f, C("#3A2468"), r); }
        t.Line(70, 262, 420, 268, 4, C("#3A2468")).Line(70, 270, 420, 262, 4, C("#3A2468"));   // línea tachada
        t.Disc(590, 120, 46, C("#B8264F")).Heart(590, 114, 22, C("#E24A78")).Disc(120, 90, 30, C("#3A2468"), 10, 0.25f);
        for (int i = 0; i < 7; i++) t.Tri(0 + i * 104, 0, 52 + i * 104, 26, 104 + i * 104, 0, C("#1B1030"));   // borde roto
        t.Line(640, 400, 700, 340, 6, C("#8C6B9C"), 0.5f).Disc(660, 380, 14, C("#C9A3D9"), 6, 0.6f);          // rosa seca
        return cache["p1"] = t.Make();
    }
    public static Texture2D Door()
    {
        if (cache.TryGetValue("p2", out var c)) return c;
        var r = new System.Random(31); var t = new Tex(720, 540, C("#120A1E")).Grad(C("#2A1648"), C("#0E0718"));
        for (int i = 0; i < 50; i++) t.Disc((float)r.NextDouble() * 720, 300 + (float)r.NextDouble() * 240, 1.4f, C("#E6D8F8"), 1, 0.8f);
        t.Disc(120, 450, 40, C("#EAE0FF"), 12, 0.85f);
        t.Tri(330, 120, 300, 0, 700, 0, C("#7A3A8E")).Tri(330, 120, 700, 0, 700, 40, C("#7A3A8E"));      // luz derramada
        t.Rect(250, 120, 410, 420, C("#FFB6DA")).Disc(330, 420, 80, C("#FFB6DA")).Rect(262, 120, 398, 420, C("#FFE0EE")).Disc(330, 420, 68, C("#FFE0EE"));
        t.Rect(230, 100, 430, 120, C("#2B1840"));
        Person(t, 330, 125, 150, C("#07030C"), C("#07030C"));
        t.Tri(310, 118, 350, 118, 30, 20, C("#07030C"));                                                     // sombra larga
        t.Rect(520, 120, 560, 150, C("#3C2358")).Rect(526, 150, 534, 230, C("#3C2358")).Rect(556, 150, 564, 230, C("#3C2358")).Rect(520, 230, 570, 240, C("#3C2358")); // silla vacía
        t.Ring(100, 220, 60, 5, C("#8C6B9C")).Line(40, 280, 160, 160, 3, C("#8C6B9C"), 0.5f);               // espejo
        for (int i = 0; i < 6; i++) t.Line(230 + i * 40, 100, 220 + i * 44 + (float)r.NextDouble() * 20, 0, 2, C("#05020A"));
        return cache["p2"] = t.Noise(0.02f, 4).Make();
    }
    public static Texture2D Get(int i) => i == 0 ? Polaroid() : i == 1 ? Letter() : Door();
    public static readonly int[] Cols = { 3, 4, 4 }, Rows = { 3, 3, 3 };
    public static readonly string[] Title = { "Fotografía fragmentada", "Carta incompleta", "La puerta entreabierta" };
    public static readonly string[][] Frag =
    {
        new[]{ "Fue en verano.", "Reíamos sin motivo.", "Yo me veía distinta.", "Alguien dijo que sonreía bonito.", "Guardé la foto para no olvidarlo.", "Después empecé a compararme.", "Con la gente. Con el recuerdo. Conmigo.", "Ahora la foto pesa más que ese día.", "Dejar atrás no es romperla: es soltarla." },
        new[]{ "Querido tú:", "No sé cómo empezar.", "Escribí esta carta cuatro veces.", "Dijiste que mis palabras eran demasiado.", "Y yo me hice pequeña para que cupieran.", "Te esperé en esa estación.", "El tren nunca dijo tu nombre.", "A veces aún huelo el humo de aquella noche.", "No fue mi culpa.", "Tampoco tuya, quizá.", "Solo quería que alguien me eligiera.", "Pero primero debo elegirme yo." },
        new[]{ "Una puerta entreabierta.", "La luz rosa se derrama.", "Mi sombra es más larga que yo.", "Me da miedo cruzar.", "Pero me da más miedo quedarme.", "La silla vacía sigue ahí.", "El espejo guarda lo que no dije.", "Alguien susurra mi nombre.", "No me giro.", "Doy un paso.", "Luego otro.", "La puerta no se cierra detrás de mí." }
    };
    // ── recuerdos saturados (aparecen al perder una vida) ──
    public const int MemoryCount = 5;
    public static readonly string[] MemoryText = { "¿Por qué nunca es suficiente?", "Sonríes... y nadie se da cuenta.", "Todos pasan. Tú te quedas dentro.", "Bonito no siempre se siente bonito.", "Aún recuerdas esa noche, ¿verdad?", "Lo que no dijiste sigue aquí." };
    public static Texture2D Memory(int i)
    {
        string k = "mem" + i; if (cache.TryGetValue(k, out var c)) return c; var r = new System.Random(900 + i); Tex t;
        switch (i)
        {
            case 0: // burbuja: ella sola mientras todos pasan
                t = new Tex(640, 360, C("#FF8AD0")).Grad(C("#FFB0E6"), C("#7A2FD0"));
                for (int n = 0; n < 11; n++) { float x = 30 + n * 58; t.Ellipse(x, 215, 22, 30, C("#1B0F2E"), 0.35f); t.Rect(x - 20, 40, x + 20, 190, C("#1B0F2E"), 0.30f); }
                t.Ellipse(320, 175, 150, 150, C("#FFFFFF"), 0.18f).Ring(320, 175, 150, 6, C("#FFFFFF")).Ring(320, 175, 138, 2, C("#FFE0F5"));
                t.Ellipse(300, 105, 58, 38, C("#100820")).Ellipse(285, 150, 44, 46, C("#100820")).Ellipse(268, 178, 34, 36, C("#4A1018")).Ellipse(255, 160, 34, 62, C("#4A1018"), 0.9f);
                break;
            case 1: // espejo ovalado con garabatos rojos
                t = new Tex(640, 360, C("#5A2BC0")).Grad(C("#9A5BFF"), C("#2A0F60"));
                t.Ellipse(320, 180, 175, 175, C("#C9B3F0")).Ellipse(320, 180, 158, 158, C("#7F5CE0")).Ellipse(320, 170, 110, 130, C("#4A2418")).Ellipse(320, 160, 72, 92, C("#F7D0C4")).Ellipse(296, 175, 12, 7, C("#2A1218")).Ellipse(344, 175, 12, 7, C("#2A1218")).Ellipse(320, 125, 20, 8, C("#B5304F"));
                for (int n = 0; n < 9; n++) t.Line(120 + (float)r.NextDouble() * 400, 40 + (float)r.NextDouble() * 280, 120 + (float)r.NextDouble() * 400, 40 + (float)r.NextDouble() * 280, 6, C("#E0183A"), 0.85f);
                break;
            case 2: // caja torácica y corazón con venas
                t = new Tex(640, 360, C("#5A86E0")).Grad(C("#7AA2FF"), C("#3A62C0"));
                for (int n = 0; n < 12; n++) t.Rect(304, 10 + n * 30, 336, 34 + n * 30, C("#F4F8FF"), 0.92f);
                for (int n = 0; n < 8; n++) for (int sd = -1; sd <= 1; sd += 2) { float y0 = 320 - n * 34; float px = 320, py = y0; for (int q = 1; q <= 12; q++) { float s = q / 12f; float nx = 320 + sd * Mathf.Sin(s * 1.5f) * (150 + n * 8), ny = y0 - s * s * 70; t.Line(px, py, nx, ny, 10, C("#F4F8FF"), 0.95f); px = nx; py = ny; } }
                t.Heart(390, 170, 62, C("#E0182C"));
                for (int n = 0; n < 12; n++) { float x = 390, y = 190; for (int q = 0; q < 10; q++) { float nx = x + ((float)r.NextDouble() - 0.5f) * 90, ny = y + ((float)r.NextDouble() - 0.3f) * 60; t.Line(x, y, nx, ny, 5, C("#E0182C")); x = nx; y = ny; } }
                break;
            case 3: // árbol partido en la oscuridad
                t = new Tex(640, 360, C("#05030A")).Grad(C("#12081E"), C("#020106"));
                t.Rect(0, 0, 640, 60, C("#0E1A0E"));
                t.Rect(345, 60, 375, 200, C("#4A3020"));
                for (int n = 0; n < 14; n++) t.Disc(360 + (float)(r.NextDouble() - 0.3f) * 150, 250 + (float)(r.NextDouble() - 0.5f) * 90, 34 + (float)r.NextDouble() * 22, Color.Lerp(C("#C8E83A"), C("#4A8A2A"), (float)r.NextDouble()), 6, 0.95f);
                float cx = 322, cy = 360; while (cy > 40) { float nx = 322 + ((float)r.NextDouble() - 0.5f) * 26, ny = cy - 22; t.Line(cx, cy, nx, ny, 4, C("#C8D0E0")); cx = nx; cy = ny; }
                t.Ellipse(250, 120, 14, 40, C("#FF8AB0")).Disc(250, 170, 11, C("#FF8AB0")); t.Ellipse(430, 110, 12, 34, C("#FF4F8A"));
                break;
            default: { var d = Door(); return cache[k] = d; }
        }
        return cache[k] = t.Noise(0.03f, i).Make();
    }

    public static Texture2D Mini(int seed)
    {
        string k = "m" + (seed % 8); if (cache.TryGetValue(k, out var c)) return c; var r = new System.Random(seed % 8 + 100);
        string[] tops = { "#F2B4D3", "#C9B3F0", "#FFD0B0", "#9A7BB5", "#F7B9D6", "#8FA0E8", "#E6D8F8", "#FFB6C8" }, bots = { "#6D4C9C", "#3B2860", "#8A4B7A", "#2A1648", "#6B3FA0", "#3A3C7A", "#7B5BAA", "#5A2A6A" };
        var t = new Tex(128, 160, C("#F4E9DD")); var inner = new Tex(128, 160, C("#000000")).Grad(C(tops[seed % 8]), C(bots[seed % 8]));
        t.Fill(C("#F4E9DD")); t.Rect(8, 32, 120, 150, C(bots[seed % 8])); t.Rect(8, 90, 120, 150, C(tops[seed % 8]), 0.9f);
        t.Disc(30 + (float)r.NextDouble() * 70, 110, 14, C("#FFE6F2"), 4, 0.9f); Person(t, 40 + (float)r.NextDouble() * 50, 40, 50 + (float)r.NextDouble() * 20, C("#1B1030"), C("#4A1713"));
        return cache[k] = t.Noise(0.03f, seed).Make();
    }
    public static Texture2D Note(int seed)
    {
        string k = "n" + (seed % 4); if (cache.TryGetValue(k, out var c)) return c; var r = new System.Random(seed % 4 + 50);
        var t = new Tex(96, 120, C("#F0E2CC")); for (int i = 0; i < 8; i++) Squiggles(t, 10, 86 - (i % 3) * 14, 104 - i * 12, 1, 1.4f, C("#4A2A78"), r);
        return cache[k] = t.Noise(0.03f, seed).Make();
    }
}

/// <summary>Datos de los 5 rompecabezas del tablero (imágenes en Resources/Puzzles/pz_0..4).</summary>
public static class PZ
{
    public static readonly string[] Title = { "El tocadiscos rosa", "El disco de los garabatos", "La lágrima", "La vela y el disco", "El borde de la cama" };
    public static readonly string[][] Frag =
    {
        new[]{ "Una maleta rosa que guarda canciones.", "El disco tiene forma de corazón.", "Gira despacio, como si no quisiera terminar.", "La aguja baja y todo se queda en silencio.", "Aquí aprendí a llorar bajito.", "Pensé que si la música seguía, tú también.", "Pero todos los discos se acaban.", "Y no pasa nada si se acaba.", "Puedo dar la vuelta al lado B." },
        new[]{ "Un disco con un marco de garabatos.", "Cada rayo de luz es un día distinto.", "Algunos brillan. Otros apenas se ven.", "Quise que me quisieras como yo a ti.", "Eso pesa más que cualquier disco.", "Los marcos no sostienen lo que se fue.", "Pero la luz sigue entrando por los cortes.", "Quizá eso también es música.", "Quererse no debería doler tanto." },
        new[]{ "Una gota lo bastante grande para caber dentro.", "Ahí dentro hay alguien abrazándose.", "Afuera, las palabras se borran.", "Los pensamientos entran sin llamar.", "Pero esta vez no los voy a seguir.", "Respiro. La gota se queda quieta.", "Las lágrimas también se secan.", "El agua se lleva lo que ya no necesito.", "Y lo que queda sigue siendo mío." },
        new[]{ "Una cúpula de vidrio sobre una pila de libros.", "Dos velas: una rosa y otra blanca.", "Se derriten juntas sin tocarse.", "Esa vez no nos reímos mucho.", "Los libros guardan lo que nadie leyó.", "La cera se apaga antes que el recuerdo.", "Pero el vidrio protege la última llama.", "Puedo soplar yo misma.", "Y la habitación seguirá siendo mía." },
        new[]{ "Una cama pequeña en una pieza rosa.", "Una sombra oscura dormida en medio.", "Siempre me quedaba en la orilla.", "Para dejar espacio a alguien que no vino.", "La lámpara sigue encendida por costumbre.", "La alfombra azul parece un lago.", "Puedo moverme al centro.", "La cama es lo bastante grande para mí sola.", "Esta noche duermo en el medio." }
    };
}

/// <summary>Minijuego de recuerdo: rompecabezas de 12 piezas con forma, sobre una mesa de madera (70 segundos).</summary>
public class MemoryPuzzleManager : MonoBehaviour
{
    class Piece { public RectTransform rt; public Vector2 target; public bool locked; public byte[] a; public int tw, th; public float scale; }
    readonly List<Piece> pieces = new List<Piece>(); RectTransform canvasRT, boardRT; Text timerT, fragT, progT, titleT; Image flash;
    const float TimeLimit = 70f; float remaining = TimeLimit; bool finished; int placed, idx; Piece drag; Vector2 dragOff; string[] frags; Camera cam; readonly List<string> log = new List<string>();
    RawImage ghostImg;

    static Color C(string h) { return Pal.H(h); }
    void Start()
    {
        idx = Mathf.Clamp(PuzzleRequest.index, 0, 4); frags = PZ.Frag[idx]; PuzzleRequest.done = false; PuzzleRequest.success = false;
        if (PuzzleRequest.additive) AudioManager.I.PushMusic();
        AudioManager.I.PlayMusic("puzzle_maggots", 0.7f, 1f); AudioManager.I.SetTension(0.35f); AudioManager.I.SetDistortion(0.12f);
        UIManager.I.ExtraModal = false; UIManager.I.hudRoot.gameObject.SetActive(false);
        cam = U.MakeCamera(C("#2A1620"), 40, 50); cam.transform.SetParent(transform, true);
        BuildUI(); Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        UIManager.I.Hint("Arrastra las piezas a su lugar · tienes 70 segundos · mantén ESPACIO para ver la imagen", 5f);
    }

    // ───────── texturas de la mesa ─────────
    static Texture2D TableTex()
    {
        var t = new Tex(256, 256, C("#3E2433")); var r = new System.Random(3);
        for (int i = 0; i < 120; i++) { int y = r.Next(256); t.Rect(0, y, 256, y + 1 + r.Next(2), r.NextDouble() < 0.5 ? C("#2E1A26") : C("#52324A"), 0.45f); }
        for (int i = 0; i < 4; i++) t.Rect(i * 64, 0, i * 64 + 2, 256, C("#1B0E17"), 0.9f);
        var tx = t.Noise(0.03f, 2).Make(); tx.wrapMode = TextureWrapMode.Repeat; return tx;
    }
    static Texture2D CorkTex()
    {
        var t = new Tex(128, 128, C("#C9A06A")); var r = new System.Random(8);
        for (int i = 0; i < 260; i++) t.Disc(r.Next(128), r.Next(128), 1 + (float)r.NextDouble() * 2.2f, r.NextDouble() < 0.5 ? C("#9A7040") : C("#E0BC86"), 1f, 0.7f);
        var tx = t.Noise(0.05f, 4).Make(); tx.wrapMode = TextureWrapMode.Repeat; return tx;
    }
    static Texture2D ClockTex()
    {
        var t = new Tex(256, 256, new Color(1, 1, 1, 0));
        t.Disc(128, 128, 122, C("#6E58B8")).Disc(128, 128, 112, C("#D9CCF5")).Disc(128, 128, 102, C("#F8F3FF"));
        for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; t.Line(128 + Mathf.Cos(a) * 88, 128 + Mathf.Sin(a) * 88, 128 + Mathf.Cos(a) * 98, 128 + Mathf.Sin(a) * 98, 4, C("#6E58B8")); }
        t.Line(128, 128, 128 + 62, 128 + 20, 8, C("#4A3A8A")).Line(128, 128, 128 - 10, 128 + 78, 6, C("#4A3A8A")).Disc(128, 128, 10, C("#4A3A8A"));
        t.Rect(116, 238, 140, 256, C("#6E58B8")); return t.Make();
    }

    // ───────── piezas con forma de rompecabezas ─────────
    static bool Knob(float u, float v, float r)
    {
        if (u < 0f) return false;
        if (Mathf.Abs(v) < 0.34f * r && u < 1.0f * r) return true;
        float du = u - 1.0f * r; return du * du + v * v < (0.85f * r) * (0.85f * r);
    }
    static Texture2D ReadableCopy(Texture2D src)
    {
        var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32); Graphics.Blit(src, rt);
        var prev = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
        t.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0); t.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt); return t;
    }

    void BuildUI()
    {
        var cg = new GameObject("PuzzleCanvas"); cg.transform.SetParent(transform, false); var cv = cg.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 5;
        var sc = cg.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f; canvasRT = cg.GetComponent<RectTransform>();
        var src = Resources.Load<Texture2D>("Puzzles/pz_" + idx); if (src == null) src = PuzzleArt.Polaroid();
        // mesa
        var table = new GameObject("mesa", typeof(RectTransform)); table.transform.SetParent(cg.transform, false); UIManager.R(table, new Vector4(0, 0, 1, 1)); var tri = table.AddComponent<RawImage>(); tri.texture = TableTex(); tri.uvRect = new Rect(0, 0, 5, 3); tri.raycastTarget = false;
        // tablero de juego asomando arriba (casillas reales)
        TT[] row = { TT.Heart, TT.Star, TT.Memory, TT.Broken, TT.Portal, TT.Dice, TT.Heart, TT.Eco, TT.Star };
        for (int i = 0; i < row.Length; i++) { var g = new GameObject("casilla" + i, typeof(RectTransform)); g.transform.SetParent(cg.transform, false); var rt = g.GetComponent<RectTransform>(); rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f); rt.sizeDelta = new Vector2(190, 190); rt.anchoredPosition = new Vector2(-880 + i * 220, -40 + (i % 2) * 14); rt.localRotation = Quaternion.Euler(0, 0, (i % 3 - 1) * 4f); var ri = g.AddComponent<RawImage>(); ri.texture = MPTex.Top(row[i]); ri.color = new Color(0.85f, 0.8f, 0.9f, 1f); ri.raycastTarget = false; }
        float asp = src.width / (float)src.height; int cols = 4, rows = 3;   // 12 piezas
        float bh = asp < 1.2f ? 560f : 470f, bw = bh * asp; if (bw > 800f) { bw = 800f; bh = bw / asp; }
        // corcho
        var cork = UIManager.Img(cg.transform, Color.white, new Vector4(0.5f, 0.5f, 0.5f, 0.5f), "corcho"); cork.raycastTarget = false; var ctr = cork.GetComponent<RectTransform>(); ctr.sizeDelta = new Vector2(bw + 70, bh + 70); ctr.anchoredPosition = new Vector2(0, -20); cork.gameObject.AddComponent<Outline>().effectColor = C("#26141D"); cork.GetComponent<Outline>().effectDistance = new Vector2(10, -10);
        var corkR = new GameObject("corchoTex", typeof(RectTransform)); corkR.transform.SetParent(cork.transform, false); UIManager.R(corkR, new Vector4(0, 0, 1, 1)); var cri = corkR.AddComponent<RawImage>(); cri.texture = CorkTex(); cri.uvRect = new Rect(0, 0, 4, 3); cri.raycastTarget = false;
        // reloj y bocadillo
        var clk = new GameObject("reloj", typeof(RectTransform)); clk.transform.SetParent(cg.transform, false); var crt = clk.GetComponent<RectTransform>(); crt.anchorMin = crt.anchorMax = new Vector2(0, 0); crt.sizeDelta = new Vector2(210, 210); crt.anchoredPosition = new Vector2(140, 150); var cri2 = clk.AddComponent<RawImage>(); cri2.texture = ClockTex(); cri2.raycastTarget = false; clk.AddComponent<UIWobble>();
        var bub = UIManager.Img(cg.transform, C("#FFF7FB"), new Vector4(0.11f, 0.03f, 0.37f, 0.14f), "bocadillo"); bub.raycastTarget = false; var bo = bub.gameObject.AddComponent<Outline>(); bo.effectColor = C("#4A3A8A"); bo.effectDistance = new Vector2(4, -4);
        var bt = UIManager.Txt(bub.transform, "MINIJUEGO: ¡ARMA EL RECUERDO!", 34, C("#3A2468"), TextAnchor.MiddleCenter, new Vector4(0.04f, 0, 0.96f, 1), false); bt.resizeTextForBestFit = true; bt.resizeTextMinSize = 16; bt.resizeTextMaxSize = 34; bt.fontStyle = FontStyle.Bold;
        // tablero (guía) y piezas
        var board = new GameObject("board", typeof(RectTransform)); board.transform.SetParent(cg.transform, false); boardRT = board.GetComponent<RectTransform>(); boardRT.sizeDelta = new Vector2(bw, bh); boardRT.anchoredPosition = new Vector2(0, -20);
        var back = board.AddComponent<Image>(); back.color = new Color(0.1f, 0.05f, 0.12f, 0.55f); back.raycastTarget = false; var ol = board.AddComponent<Outline>(); ol.effectColor = C("#FFD7E8"); ol.effectDistance = new Vector2(3, 3);
        var ghost = new GameObject("ghost", typeof(RectTransform)); ghost.transform.SetParent(board.transform, false); UIManager.R(ghost, new Vector4(0, 0, 1, 1)); ghostImg = ghost.AddComponent<RawImage>(); ghostImg.texture = src; ghostImg.color = new Color(1, 1, 1, 0.1f); ghostImg.raycastTarget = false;
        BuildPieces(cg.transform, src, cols, rows, bw, bh);
        // textos
        titleT = UIManager.Txt(cg.transform, "RECUERDO · " + PZ.Title[idx], 44, Pal.Pink, TextAnchor.MiddleCenter, new Vector4(0.2f, 0.9f, 0.8f, 0.99f));
        var tbox = UIManager.Img(cg.transform, new Color(0.1f, 0.04f, 0.14f, 0.92f), new Vector4(0.41f, 0.01f, 0.59f, 0.095f), "cronometro"); tbox.raycastTarget = false; var to = tbox.gameObject.AddComponent<Outline>(); to.effectColor = C("#FF8AC0"); to.effectDistance = new Vector2(3, -3);
        timerT = UIManager.Txt(tbox.transform, "01:10.00", 66, Color.white, TextAnchor.MiddleCenter, new Vector4(0, 0, 1, 1)); timerT.resizeTextForBestFit = true; timerT.resizeTextMinSize = 20; timerT.resizeTextMaxSize = 66;
        progT = UIManager.Txt(cg.transform, "", 32, Pal.Lav, TextAnchor.MiddleLeft, new Vector4(0.03f, 0.93f, 0.25f, 0.99f));
        fragT = UIManager.Txt(cg.transform, "", 34, new Color(1, 0.93f, 1), TextAnchor.UpperCenter, new Vector4(0.2f, 0.835f, 0.8f, 0.9f));
        var vg = new GameObject("vig", typeof(RectTransform)); vg.transform.SetParent(cg.transform, false); UIManager.R(vg, new Vector4(0, 0, 1, 1)); var vi = vg.AddComponent<RawImage>(); vi.texture = VigTex(); vi.raycastTarget = false;
        flash = UIManager.Img(cg.transform, new Color(1, 1, 1, 0), new Vector4(0, 0, 1, 1), "flash"); flash.raycastTarget = false; Refresh();
    }
    void BuildPieces(Transform parent, Texture2D srcTex, int cols, int rows, float bw, float bh)
    {
        var rd = ReadableCopy(srcTex); var px = rd.GetPixels32(); int sw = rd.width, sh = rd.height; Destroy(rd);
        float cwp = sw / (float)cols, chp = sh / (float)rows; float rr = 0.19f * Mathf.Min(cwp, chp); int m = Mathf.CeilToInt(1.9f * rr) + 2; int tw = Mathf.CeilToInt(cwp) + 2 * m, th = Mathf.CeilToInt(chp) + 2 * m;
        float ui = bw / sw; float cwUI = bw / cols, chUI = bh / rows;
        var rnd = new System.Random(idx * 31 + 7); var hs = new int[rows, cols]; var vs = new int[rows, cols];
        for (int y = 0; y < rows; y++) for (int x = 0; x < cols; x++) { hs[y, x] = rnd.Next(2) * 2 - 1; vs[y, x] = rnd.Next(2) * 2 - 1; }
        var order = new List<int>(); for (int i = 0; i < cols * rows; i++) order.Add(i);
        for (int i = order.Count - 1; i > 0; i--) { int j = rnd.Next(i + 1); int tmp = order[i]; order[i] = order[j]; order[j] = tmp; }
        int k = 0;
        foreach (int n in order)
        {
            int col = n % cols, row = n / cols; float x0 = col * cwp, y0 = (rows - 1 - row) * chp;
            var al = new float[tw * th]; var cols32 = new Color32[tw * th];
            for (int y = 0; y < th; y++) for (int x = 0; x < tw; x++)
            {
                float cov = 0; for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                {
                    float lx = x - m + 0.25f + sx * 0.5f, ly = y - m + 0.25f + sy * 0.5f; bool inside = lx >= 0 && lx < cwp && ly >= 0 && ly < chp;
                    if (col < cols - 1) { int s = hs[row, col]; float u = lx - cwp, v = ly - chp / 2; if (s > 0) { if (u > 0 && Knob(u, v, rr)) inside = true; } else { if (inside && Knob(-u, v, rr)) inside = false; } }
                    if (col > 0) { int s = -hs[row, col - 1]; float u = -lx, v = ly - chp / 2; if (s > 0) { if (u > 0 && Knob(u, v, rr)) inside = true; } else { if (inside && Knob(-u, v, rr)) inside = false; } }
                    if (row < rows - 1) { int s = vs[row, col]; float u = -ly, v = lx - cwp / 2; if (s > 0) { if (u > 0 && Knob(u, v, rr)) inside = true; } else { if (inside && Knob(-u, v, rr)) inside = false; } }
                    if (row > 0) { int s = -vs[row - 1, col]; float u = ly - chp, v = lx - cwp / 2; if (s > 0) { if (u > 0 && Knob(u, v, rr)) inside = true; } else { if (inside && Knob(-u, v, rr)) inside = false; } }
                    if (inside) cov += 0.25f;
                }
                al[y * tw + x] = cov;
                int sxp = Mathf.Clamp(Mathf.RoundToInt(x0 + x - m), 0, sw - 1), syp = Mathf.Clamp(Mathf.RoundToInt(y0 + y - m), 0, sh - 1); var c = px[syp * sw + sxp];
                cols32[y * tw + x] = new Color32(c.r, c.g, c.b, 255);
            }
            // borde oscuro + brillo
            for (int y = 2; y < th - 2; y++) for (int x = 2; x < tw - 2; x++)
            {
                int i = y * tw + x; if (al[i] < 0.5f) continue; bool edge = al[i - 2] < 0.5f || al[i + 2] < 0.5f || al[i - 2 * tw] < 0.5f || al[i + 2 * tw] < 0.5f;
                var c = cols32[i]; if (edge) { c = Color32.Lerp(c, new Color32(40, 20, 50, 255), 0.7f); cols32[i] = c; }
            }
            var pc = new Color32[tw * th]; var ab = new byte[tw * th];
            for (int i = 0; i < pc.Length; i++) { byte a = (byte)Mathf.RoundToInt(Mathf.Clamp01(al[i]) * 255f); ab[i] = a; pc[i] = new Color32(cols32[i].r, cols32[i].g, cols32[i].b, a); }
            var tex = new Texture2D(tw, th, TextureFormat.RGBA32, false); tex.SetPixels32(pc); tex.Apply(); tex.wrapMode = TextureWrapMode.Clamp; tex.filterMode = FilterMode.Bilinear;
            var pg = new GameObject("pieza" + n, typeof(RectTransform)); pg.transform.SetParent(parent, false); var pr = pg.GetComponent<RectTransform>(); pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f); pr.sizeDelta = new Vector2(tw * ui, th * ui);
            var sh2 = new GameObject("sombra", typeof(RectTransform)); sh2.transform.SetParent(pg.transform, false); UIManager.R(sh2, new Vector4(0, 0, 1, 1)); var sr = sh2.GetComponent<RectTransform>(); sr.offsetMin = new Vector2(7, -8); sr.offsetMax = new Vector2(7, -8); var shi = sh2.AddComponent<RawImage>(); shi.texture = tex; shi.color = new Color(0, 0, 0, 0.4f); shi.raycastTarget = false;
            var im = new GameObject("img", typeof(RectTransform)); im.transform.SetParent(pg.transform, false); UIManager.R(im, new Vector4(0, 0, 1, 1)); var ri = im.AddComponent<RawImage>(); ri.texture = tex; ri.raycastTarget = false;
            bool left = k % 2 == 0; float pw = tw * ui, ph = th * ui; float xr = Mathf.Max(80f, 960f - (bw / 2 + 25) - pw); float sx0 = (bw / 2 + 25) + pw * 0.5f + Random.Range(0f, Mathf.Max(0f, 930f - (bw / 2 + 25) - pw));
            pr.anchoredPosition = new Vector2((left ? -1 : 1) * sx0, Random.Range(-400f, 380f)); pr.localRotation = Quaternion.Euler(0, 0, Random.Range(-7f, 7f));
            pieces.Add(new Piece { rt = pr, target = new Vector2(-bw / 2 + cwUI * (col + 0.5f), bh / 2 - chUI * (row + 0.5f)) + boardRT.anchoredPosition, a = ab, tw = tw, th = th, scale = ui }); k++;
        }
    }
    static Texture2D VigTex()
    {
        var t = new Texture2D(64, 36, TextureFormat.RGBA32, false); for (int y = 0; y < 36; y++) for (int x = 0; x < 64; x++) { float dx = x / 63f * 2 - 1, dy = y / 35f * 2 - 1; t.SetPixel(x, y, new Color(0, 0, 0, Mathf.Clamp01((dx * dx + dy * dy) * 0.5f))); }
        t.Apply(); return t;
    }
    string Clock(float s) { s = Mathf.Max(0, s); int m = (int)(s / 60f); float r = s - m * 60; int sec = (int)r; int cs = Mathf.Clamp((int)((r - sec) * 100f), 0, 99); return m.ToString("00") + ":" + sec.ToString("00") + "." + cs.ToString("00"); }
    void Refresh()
    {
        progT.text = "Piezas: " + placed + "/" + pieces.Count; timerT.text = Clock(remaining); timerT.color = remaining < 10 ? Pal.PinkHot : Color.white;
        fragT.text = string.Join("\n", log.GetRange(Mathf.Max(0, log.Count - 2), Mathf.Min(2, log.Count)));
    }
    bool Hit(Piece p, Vector2 lp)
    {
        Vector2 d = Quaternion.Inverse(p.rt.localRotation) * (lp - p.rt.anchoredPosition); int x = Mathf.RoundToInt(d.x / p.scale + p.tw * 0.5f), y = Mathf.RoundToInt(d.y / p.scale + p.th * 0.5f);
        if (x < 0 || y < 0 || x >= p.tw || y >= p.th) return false; return p.a[y * p.tw + x] > 40;
    }

    void Update()
    {
        if (finished || Time.timeScale == 0) return;
        if (ghostImg) ghostImg.color = new Color(1, 1, 1, Mathf.MoveTowards(ghostImg.color.a, Inp.Held(K.Space) ? 0.7f : 0.1f, Time.deltaTime * 4f));
        remaining -= Time.deltaTime; if (remaining <= 0) { remaining = 0; Refresh(); StartCoroutine(Finish(false)); return; }
        if (remaining < 10 && Mathf.FloorToInt(remaining * 2) != Mathf.FloorToInt((remaining + Time.deltaTime) * 2)) AudioManager.I.Sfx("click", 0.4f, 0.7f);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRT, Inp.MousePos, null, out Vector2 lp);
        if (Inp.Click && drag == null)
        {
            Piece best = null; foreach (var p in pieces) if (!p.locked && Hit(p, lp) && (best == null || p.rt.GetSiblingIndex() > best.rt.GetSiblingIndex())) best = p;
            if (best != null) { drag = best; dragOff = best.rt.anchoredPosition - lp; best.rt.SetAsLastSibling(); best.rt.localRotation = Quaternion.identity; }
            if (drag != null) { AudioManager.I.Sfx("paper", 0.4f, 1.4f); titleT.transform.SetAsLastSibling(); progT.transform.SetAsLastSibling(); fragT.transform.SetAsLastSibling(); }
        }
        if (drag != null)
        {
            drag.rt.anchoredPosition = lp + dragOff;
            if (Inp.ClickUp)
            {
                if (Vector2.Distance(drag.rt.anchoredPosition, drag.target) < Mathf.Min(boardRT.sizeDelta.x / 4f, boardRT.sizeDelta.y / 3f) * 0.42f)
                {
                    drag.rt.anchoredPosition = drag.target; drag.locked = true; drag.rt.SetSiblingIndex(boardRT.GetSiblingIndex() + 1); placed++; AudioManager.I.Sfx("place", 0.9f, 0.9f + placed * 0.03f);
                    log.Add(frags[Mathf.Min(placed - 1, frags.Length - 1)]); AudioManager.I.Sfx("sparkle", 0.25f, 1.2f);
                    if (placed >= pieces.Count) StartCoroutine(Finish(true));
                }
                drag = null; Refresh();
            }
        }
        Refresh();
    }

    IEnumerator Finish(bool ok)
    {
        finished = true; if (drag != null) drag = null;
        if (ok) { AudioManager.I.Sfx("done", 1f); fragT.text = "«" + frags[frags.Length - 1] + "»"; UIManager.I.Hint("Recuerdo reconstruido", 2f); }
        else { AudioManager.I.Sfx("glitch", 1f); fragT.text = "El recuerdo se desvanece..."; }
        float t = 0; while (t < 1.8f) { t += Time.unscaledDeltaTime; float k = Mathf.Clamp01((t - 0.9f) / 0.9f); flash.color = ok ? new Color(1, 0.85f, 0.95f, k) : new Color(0.1f, 0, 0.15f, k); yield return null; }
        PuzzleRequest.success = ok; PuzzleRequest.done = true; UIManager.I.hudRoot.gameObject.SetActive(true); AudioManager.I.SetTension(0); AudioManager.I.SetDistortion(0);
        if (PuzzleRequest.additive) { AudioManager.I.PopMusic(); Destroy(gameObject); }
        else GameController.I.ToMenu();
    }
}
