using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Spin : MonoBehaviour { public Vector3 axis = Vector3.forward; public float speed = 90; void Update() { transform.Rotate(axis * speed * Time.deltaTime, Space.Self); } }

/// <summary>Los pianos guardan aquí sus teclas (se hunden y suenan al pisarlas).</summary>
public class RunnerPart : MonoBehaviour { public List<Transform> keys; }

/// <summary>
/// Nivel 3 — STUPID SONG: NEW YORK RUN (estilo Subway Surfers). Tres carriles, salto y deslizamiento.
/// · Pianos rosa (sustituyen a los trenes): se saltan y se corre sobre su teclado.
/// · Rama con zapatillas de ballet colgando (sustituye a los pasos altos): hay que agacharse (Ctrl / S / ↓).
/// · Vinilos de corazón y bolas de cristal con bailarina: se esquivan de lado (los vinilos pequeños se saltan).
/// A mitad del recorrido la calle termina en la boca de un metro (carril derecho): te teletransporta a la estación, donde sigue la carrera.
/// Los obstáculos se generan con ventanas de reacción medidas en SEGUNDOS y siempre queda una ruta posible.
/// </summary>
public class RunnerController : MonoBehaviour
{
    enum OT { Piano, Vinyl, VinylLow, Globe, Branch }
    class Ob { public float z0, z1, cx, px, hw, y0, y1; public OT type; public int variant, lane; public GameObject go; public List<Transform> keys; public int lastKey = -1; }
    const float LaneW = 2.6f, Gravity = 38f, JumpV = 14.5f, PianoTop = RNProps.PianoTop;
    float streetLen, tunnelZ, subStart, subLen, Length;
    static int attempts; bool assist;   // al 3.er intento sin completar se activa el modo ayuda
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { attempts = 0; }
    float Spd(float t) { return SpeedAtTime(t) * (assist ? 0.82f : 1f); }
    float Gap(float t) { return GapAtTime(t) * (assist ? 1.4f : 1f); }
    readonly List<Ob> obs = new List<Ob>(); readonly List<Ob> live = new List<Ob>(); int nextSpawn;
    Camera cam; Humanoid ari, chaser; Transform world, streetRoot, metroRoot; Light fill, fillG, moon;
    float z, x, y, vy, slideT, invul, hitSlow = 1, gap = 14, shake, hurtT, speed, laneCool; int lane = 1; bool grounded = true, slideQueued, finished, wasGrounded = true, inMetro, teleporting, warned;
    readonly List<Transform> sChunks = new List<Transform>(), mChunks = new List<Transform>(); readonly List<float> sZ = new List<float>(), mZ = new List<float>();
    readonly Dictionary<int, Stack<GameObject>> pool = new Dictionary<int, Stack<GameObject>>(); string lastSpeed = "", lastLane = "";
    Text speedT, laneT; Image gapBar, progBar; Vector4 gapA = new Vector4(0.02f, 0.84f, 0.25f, 0.87f), progA = new Vector4(0.3f, 0.02f, 0.7f, 0.05f);
    static float LaneX(int l) => (l - 1) * LaneW;
    float elapsedRun;
    bool aiAllowed, aiOn; float aiPoll;
    public static float SpeedAtTime(float seconds) => Mathf.Lerp(14f, 24f, Mathf.Clamp01(seconds / 100f));
    public static float GapAtTime(float seconds) => Mathf.Lerp(1.3f, 0.85f, Mathf.Clamp01(seconds / 100f));

    void Start()
    {
        aiAllowed = Application.isEditor; attempts++; assist = attempts >= 3;
        streetLen = assist ? 800f : 1120f; tunnelZ = streetLen; subStart = streetLen + 520f; subLen = assist ? 650f : 900f; Length = subStart + subLen;
        BuildWorld(); Pattern(); Prewarm(); BuildHud();
        AudioManager.I.PlayMusic("l3_stupid_song", 0.8f, 1.2f); AudioManager.I.SetTension(0.1f);
        YSPSBeatLights.Rig(ari.transform, YSPSBeatLights.Party, 4, 5.5f, 2.8f, 4.5f, 15f, 55f);   // luces de colores al ritmo
        StartCoroutine(Intro());
    }
    bool started;
    IEnumerator Intro()
    {
        yield return UIManager.I.TitleCard("NIVEL 3 · STUPID SONG", "New York Run", 3f);
        UIManager.I.Hint(assist ? "Modo ayuda (intento " + attempts + "): ritmo más suave y recorrido más corto. ¡Tú puedes!" : "A/D: carril · Espacio: saltar (sube a los pianos) · Ctrl o S: agacharte bajo las zapatillas · esquiva los vinilos y las bolas de cristal. El recorrido es siempre el mismo.", 8f);
        yield return NarrativeManager.I.Say(Who.Eco, "Corre, Arivelle. Esa canción tonta... todavía te sabes la letra.", 3.4f);
        started = true;
    }

    // ───────── Mundo ─────────
    void BuildWorld()
    {
        world = new GameObject("NYC").transform; cam = U.MakeCamera(Pal.H("#0C0620"), 65, 420); Fx.Setup(cam, 1.5f, 0.35f, Pal.H("#FFE8FA"), 10);
        U.Ambient(new Color(0.28f, 0.2f, 0.42f), Pal.H("#1A0B33"), 0.0042f);
        moon = new GameObject("moon").AddComponent<Light>(); moon.type = LightType.Directional; moon.color = Pal.H("#A89CFF"); moon.intensity = 0.95f; moon.transform.rotation = Quaternion.Euler(50, 20, 0); moon.shadows = LightShadows.None; moon.transform.SetParent(world, false);
        fill = U.Lamp(world, Vector3.zero, Pal.H("#FF8FD0"), 1.8f, 16f); fillG = U.Lamp(world, Vector3.zero, Pal.H("#6BFFC8"), 0f, 16f);
        ari = Humanoid.CreateArivelle(world, Outfit.Lolita, 1f); ari.pose = Pose.Run; chaser = Humanoid.CreateEco(world, 1.3f); chaser.pose = Pose.Run; chaser.hover = false;
        var win = new[] { Pal.Textured(Tex.Windows(1, Pal.H("#1C1030"), Pal.H("#FFB6DA"), Pal.H("#C9B3F0")), 0.3f, null, 1.2f), Pal.Textured(Tex.Windows(2, Pal.H("#241440"), Pal.H("#FFE29A"), Pal.H("#FF9BD2")), 0.3f, null, 1.2f), Pal.Textured(Tex.Windows(3, Pal.H("#150C28"), Pal.H("#9A7BFF"), Pal.H("#FFB6DA")), 0.3f, null, 1.2f) };
        var rnd = new System.Random(5); var kit = YSPSScenery.MakeNycKit(); YSPSScenery.NycSky(world); RNWorld.Skyline(world);
        // calle: tramos de 40 m que se reciclan hasta la boca del metro
        streetRoot = new GameObject("street").transform; streetRoot.SetParent(world, false);
        for (int c = 0; c < 10; c++) { var ch = RNWorld.StreetChunk(streetRoot, c, rnd, kit, win); float cz = -80f + c * 40f; ch.position = new Vector3(0, 0, cz); sChunks.Add(ch); sZ.Add(cz); }
        RNWorld.Facade(streetRoot, tunnelZ, kit); RNWorld.TunnelArrows(streetRoot, tunnelZ);
        var rain = new GameObject("rain").AddComponent<RNRain>(); rain.transform.SetParent(streetRoot, false);
        // estación de metro (oculta hasta el teletransporte)
        metroRoot = new GameObject("metroStation").transform; metroRoot.SetParent(world, false); var mr = new System.Random(11);
        for (int c = 0; c < 10; c++) { var ch = RNWorld.MetroChunk(metroRoot, c, mr); float cz = subStart - 80f + c * 40f; ch.position = new Vector3(0, 0, cz); mChunks.Add(ch); mZ.Add(cz); }
        RNWorld.Exit(metroRoot, Length + 40f);
        metroRoot.gameObject.SetActive(false);
    }

    // ───────── Generador de patrones justos ─────────
    struct Beat { public int[] lanes; public OT[] types; public int[] vars; public float[] dz; public int free; public float len; }
    Beat MakeBeat(System.Random r, int tier)
    {
        int[][] pools = { new[] { 0, 2, 4, 7, 6 }, new[] { 0, 1, 2, 4, 5, 6, 7, 8 }, new[] { 1, 2, 3, 5, 7, 8, 9, 10, 4 }, new[] { 1, 3, 5, 7, 8, 9, 10, 2, 4, 6 } };
        int id = pools[tier][r.Next(pools[tier].Length)]; int a = r.Next(3), b = (a + 1 + r.Next(2)) % 3, c = 3 - a - b; int pl = tier == 0 ? (r.Next(2) == 0 ? 12 : 16) : new[] { 12, 16, 22 }[r.Next(3)];
        var B = new Beat { free = 7, dz = new float[] { 0, 0, 0 } };
        switch (id)
        {
            case 0: B.lanes = new[] { a }; B.types = new[] { OT.Vinyl }; B.vars = new[] { 0 }; B.free = 7 & ~(1 << a); break;
            case 1: B.lanes = new[] { a, b }; B.types = new[] { OT.Vinyl, OT.Vinyl }; B.vars = new[] { 0, 0 }; B.free = 1 << c; break;
            case 2: B.lanes = new[] { a }; B.types = new[] { OT.Globe }; B.vars = new[] { 0 }; B.free = 7 & ~(1 << a); break;
            case 3: B.lanes = new[] { a, b }; B.types = new[] { OT.Globe, OT.Vinyl }; B.vars = new[] { 0, 0 }; B.free = 1 << c; break;
            case 4: B.lanes = new[] { 1 }; B.types = new[] { OT.Branch }; B.vars = new[] { r.Next(2) == 0 ? 7 : 15 }; break;
            case 5: { int[] ms = { 3, 6, 1, 4 }; B.lanes = new[] { 1 }; B.types = new[] { OT.Branch }; B.vars = new[] { ms[r.Next(4)] }; break; }
            case 6: B.lanes = r.Next(2) == 0 ? new[] { a } : new[] { a, b }; B.types = B.lanes.Length == 1 ? new[] { OT.VinylLow } : new[] { OT.VinylLow, OT.VinylLow }; B.vars = new[] { 0, 0 }; break;
            case 7: B.lanes = new[] { a }; B.types = new[] { OT.Piano }; B.vars = new[] { pl }; B.len = pl; break;
            case 8: B.lanes = new[] { a, b }; B.types = new[] { OT.Piano, OT.Piano }; B.vars = new[] { pl, pl }; B.free = 1 << c; B.len = pl; break;
            case 9: B.lanes = new[] { a, b }; B.types = new[] { OT.Piano, OT.Globe }; B.vars = new[] { pl, 0 }; B.free = 1 << c; B.len = pl; break;
            default: B.lanes = new[] { a, a }; B.types = new[] { OT.Piano, OT.Piano }; B.vars = new[] { 10, 10 }; B.dz = new float[] { 0, 14f, 0 }; B.len = 24f; break;
        }
        return B;
    }
    static bool Feasible(int prev, int next, float gapSec)
    {
        for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) if ((prev & (1 << a)) != 0 && (next & (1 << b)) != 0 && Mathf.Abs(a - b) * 0.28f + 0.35f <= gapSec) return true;
        return false;
    }
    /// <summary>Patrón FIJO: se calcula entero al empezar con una semilla constante, así cada intento es idéntico y se puede aprender de memoria.</summary>
    void Pattern()
    {
        var rnd = new System.Random(assist ? 1077 : 77); float t = 0f; int prevFree = 7;
        float zz = 70f; GenSegment(rnd, ref zz, ref t, ref prevFree, tunnelZ - 120f);   // calle (los últimos 120 m quedan libres para ir hacia el metro)
        zz = subStart + 70f; prevFree = 7; GenSegment(rnd, ref zz, ref t, ref prevFree, Length - 90f);   // estación
    }
    void GenSegment(System.Random rnd, ref float zz, ref float t, ref int prevFree, float end)
    {
        while (zz < end)
        {
            int tier = Mathf.Min(assist ? 2 : 3, Mathf.FloorToInt(t / 30f)); float g = Gap(t); Beat B = default; bool ok = false;
            for (int k = 0; k < 12 && !ok; k++) { B = MakeBeat(rnd, tier); ok = Feasible(prevFree, B.free, g); }
            if (!ok) B = new Beat { lanes = new[] { 1 }, types = new[] { OT.Vinyl }, vars = new[] { 0 }, dz = new float[] { 0 }, free = 6 };
            for (int i = 0; i < B.lanes.Length; i++) AddOb(B.types[i], B.lanes[i], zz + B.dz[i], B.vars[i]);
            float dz = Spd(t) * g + B.len; zz += dz; t += dz / Mathf.Max(8f, Spd(t)); prevFree = B.free;
        }
    }
    void AddOb(OT t, int lane, float z, int v)
    {
        var o = new Ob { type = t, variant = v, lane = lane, cx = LaneX(lane), px = LaneX(lane), hw = 1.1f, z0 = z, z1 = z + 0.6f, y0 = 0, y1 = 0.9f };
        switch (t)
        {
            case OT.Piano: o.z1 = z + v; o.y1 = PianoTop; o.hw = 1.2f; break;
            case OT.Vinyl: o.z1 = z + 0.55f; o.y0 = 0.05f; o.y1 = 2.6f; o.hw = 1.05f; break;
            case OT.VinylLow: o.z1 = z + 0.5f; o.y0 = 0f; o.y1 = 1.1f; o.hw = 0.8f; break;
            case OT.Globe: o.z1 = z + 1.7f; o.y0 = 0f; o.y1 = 3.3f; o.hw = 1.05f; break;
            case OT.Branch:
                int lo = 2, hi = 0; for (int l = 0; l < 3; l++) if ((v & (1 << l)) != 0) { lo = Mathf.Min(lo, l); hi = Mathf.Max(hi, l); }
                o.px = 0; o.cx = (LaneX(lo) + LaneX(hi)) * 0.5f; o.hw = (LaneX(hi) - LaneX(lo)) * 0.5f + 1.1f; o.z1 = z + 0.8f; o.y0 = 1.0f; o.y1 = 4.2f; break;
        }
        obs.Add(o);
    }
    static int Key(OT t, int v) => (int)t * 1000 + v;
    void Prewarm()
    {
        var seen = new Dictionary<int, int>(); foreach (var o in obs) { int k = Key(o.type, o.variant); seen.TryGetValue(k, out int n); seen[k] = n + 1; }
        foreach (var kv in seen) { var t = (OT)(kv.Key / 1000); int v = kv.Key % 1000; int cnt = t == OT.Branch ? 1 : 2; for (int i = 0; i < cnt; i++) Release(kv.Key, BuildOb(t, v)); }
        AudioManager.I.Prewarm("whoosh", "jump", "slide", "land", "hit", "heart", "done", "door", "piano0", "piano1", "piano2", "piano3", "piano4", "piano5", "piano6", "piano7");
    }
    void Release(int key, GameObject g) { g.SetActive(false); if (!pool.TryGetValue(key, out var st)) { st = new Stack<GameObject>(); pool[key] = st; } st.Push(g); }
    void Spawn(Ob o)
    {
        int key = Key(o.type, o.variant); GameObject g; if (pool.TryGetValue(key, out var st) && st.Count > 0) { g = st.Pop(); g.SetActive(true); } else g = BuildOb(o.type, o.variant);
        g.transform.position = new Vector3(o.px, 0, o.z0); o.go = g; o.lastKey = -1;
        var part = g.GetComponent<RunnerPart>(); if (part != null && part.keys != null) { o.keys = part.keys; foreach (var k in o.keys) { var kp = k.localPosition; kp.y = RNProps.KeyRest; k.localPosition = kp; } }
    }
    GameObject BuildOb(OT type, int v)
    {
        GameObject g;
        switch (type)
        {
            case OT.Piano: { var keys = new List<Transform>(); g = RNProps.Piano(world, v, keys); g.AddComponent<RunnerPart>().keys = keys; break; }
            case OT.Vinyl: g = RNProps.HeartVinyl(world, 2.4f); break;
            case OT.VinylLow: g = RNProps.HeartVinyl(world, 1.05f, "HeartVinylLow"); break;
            case OT.Globe: g = RNProps.SnowGlobe(world); break;
            default: g = RNProps.BranchTree(world, v & 7, (v & 8) != 0); break;
        }
        return g;
    }

    // ───────── HUD ─────────
    void BuildHud()
    {
        var hud = UIManager.I.NewHud(); UIManager.Card(hud, new Vector4(0.012f, 0.825f, 0.27f, 0.99f), "panelPerseguidor"); UIManager.Card(hud, new Vector4(0.285f, 0.012f, 0.715f, 0.105f), "panelProgreso");   // sin vidas: aquí el Eco se acerca con cada golpe y la barra PERSEGUIDOR ya hace de vida
        UIManager.Txt(hud, "PERSEGUIDOR", 22, Color.white, TextAnchor.MiddleLeft, new Vector4(0.02f, 0.9f, 0.25f, 0.96f)); gapBar = UIManager.I.HudBar(hud, gapA, Pal.H("#C9B3F0"));
        speedT = UIManager.Txt(hud, "", 30, Color.white, TextAnchor.UpperRight, new Vector4(0.7f, 0.92f, 0.98f, 0.99f)); laneT = UIManager.Txt(hud, "", 40, Pal.Pink, TextAnchor.MiddleCenter, new Vector4(0.4f, 0.9f, 0.6f, 0.98f));
        UIManager.Txt(hud, "PROGRESO", 22, Color.white, TextAnchor.LowerCenter, new Vector4(0.3f, 0.05f, 0.7f, 0.09f)); progBar = UIManager.I.HudBar(hud, progA, Pal.PinkHot);
    }

    // ───────── Bucle ─────────
    void Update()
    {
        if (Time.timeScale == 0) return; float dt = Mathf.Min(Time.deltaTime, 0.05f);
        DevKeys();
        if (started && !finished) Step(dt);
        else if (finished) { speed = Mathf.MoveTowards(speed, 6, 12 * dt); z += speed * dt; PlaceActors(); }
        Environment(); Camera_(dt);
    }
    void DevKeys()   // atajos de desarrollo (solo en el editor): F9 salta a la boca del metro, F10 al teletransporte
    {
        if (!Application.isEditor || !started || finished || teleporting) return; var kb = UnityEngine.InputSystem.Keyboard.current; if (kb == null) return;
        if (kb.f9Key.wasPressedThisFrame && !inMetro) { z = tunnelZ - 150f; }
        if (kb.f10Key.wasPressedThisFrame && !inMetro) { z = tunnelZ + 3f; lane = 2; x = LaneX(2); }
        if (kb.f11Key.wasPressedThisFrame && inMetro) { z = Length - 160f; }
    }
    void Step(float dt)
    {
        elapsedRun += dt;
        invul -= dt; hurtT -= dt; laneCool -= dt; hitSlow = Mathf.MoveTowards(hitSlow, 1, dt * 0.7f); speed = Spd(elapsedRun) * hitSlow; z += speed * dt;
        // entrada (teclado o piloto automático de pruebas)
        bool pL = Inp.Pressed(K.A) || Inp.Pressed(K.Left), pR = Inp.Pressed(K.D) || Inp.Pressed(K.Right), pJ = Inp.Pressed(K.Space) || Inp.Pressed(K.Up) || Inp.Pressed(K.W), pS = Inp.Pressed(K.Ctrl) || Inp.Pressed(K.Down) || Inp.Pressed(K.S);
        if (aiAllowed) { aiPoll -= dt; if (aiPoll <= 0) { aiPoll = 0.5f; try { string fp = System.IO.Path.Combine(Application.dataPath, "..", "autodrive.txt"); bool was = aiOn; aiOn = System.IO.File.Exists(fp) && System.IO.File.ReadAllText(fp).Trim() == "1"; if (was != aiOn) Debug.Log("RN autopilot " + aiOn); } catch (System.Exception e) { aiOn = false; Debug.Log("RN autopilot error " + e.Message); } } if (aiOn) AutoPilot(ref pL, ref pR, ref pJ, ref pS); }
        if (pL) { lane = Mathf.Max(0, lane - 1); AudioManager.I.Sfx("whoosh", 0.25f, 1.2f); }
        if (pR) { lane = Mathf.Min(2, lane + 1); AudioManager.I.Sfx("whoosh", 0.25f, 1.2f); }
        // la calle termina en la boca del metro (carril derecho): la multitud te empuja hacia allí
        if (!inMetro && z > tunnelZ - 130f && !warned) { warned = true; UIManager.I.Hint("¡Túnel del metro a la DERECHA! Sigue las flechas verdes.", 6f); }
        if (!inMetro && z > tunnelZ - 26f) lane = 2;
        x = Mathf.MoveTowards(x, LaneX(lane), 24f * dt);
        if (pJ && grounded) { vy = JumpV; grounded = false; slideT = 0; AudioManager.I.Sfx("jump", 0.5f); }
        if (pS) { if (grounded) { slideT = 0.7f; AudioManager.I.Sfx("slide", 0.5f); } else { vy = -28f; slideQueued = true; } }
        if (slideT > 0) slideT -= dt;
        // física vertical con plataformas (teclado de los pianos)
        float ground = GroundAt(x, z, y); vy -= Gravity * dt; y += vy * dt;
        if (y <= ground && vy <= 0) { y = ground; vy = 0; grounded = true; } else grounded = false;
        if (grounded && !wasGrounded) { AudioManager.I.Sfx("land", 0.5f); if (slideQueued) { slideT = 0.6f; slideQueued = false; } }
        wasGrounded = grounded;
        float h = slideT > 0 ? 0.8f : 1.75f;
        // generación / reciclado
        while (nextSpawn < obs.Count && obs[nextSpawn].z0 < z + 170f) { Spawn(obs[nextSpawn]); live.Add(obs[nextSpawn]); nextSpawn++; }
        for (int i = live.Count - 1; i >= 0; i--)
        {
            var o = live[i]; if (o.z1 < z - 15f) { Release(Key(o.type, o.variant), o.go); o.go = null; live.RemoveAt(i); continue; }
            if (!teleporting && Mathf.Abs(o.cx - x) < o.hw + 0.35f && z + 0.35f > o.z0 && z - 0.35f < o.z1 && y + h > o.y0 && y < o.y1)
            {
                if (o.type == OT.Piano && y >= PianoTop - 0.6f) continue;
                if (invul <= 0) Hit(o);
            }
            if (o.type == OT.Piano && o.keys != null) AnimateKeys(o);
        }
        gap = Mathf.Min(16f, gap + (invul <= 0 ? 0.35f : 0f) * dt);
        AudioManager.I.SetTension(1f - gap / 16f); AudioManager.I.SetDistortion((1f - gap / 16f) * 0.3f);
        PlaceActors();
        if (!inMetro && !teleporting && z >= tunnelZ + 2f) StartCoroutine(EnterMetro());
        // HUD
        float prog = inMetro ? (streetLen + (z - subStart)) / (streetLen + subLen) : z / (streetLen + subLen);
        UIManager.SetBar(gapBar, gapA, gap / 16f); UIManager.SetBar(progBar, progA, prog); string sp = Mathf.RoundToInt(speed * 3.6f) + " km/h"; if (sp != lastSpeed) { lastSpeed = sp; speedT.text = sp; } string ln = lane == 0 ? "[X][ ][ ]" : lane == 1 ? "[ ][X][ ]" : "[ ][ ][X]"; if (ln != lastLane) { lastLane = ln; laneT.text = ln; }
        if (inMetro && z >= Length) StartCoroutine(Finish());
    }

    /// <summary>Piloto automático de pruebas (solo editor, con autodrive.txt = 1): esquiva, salta y se agacha.</summary>
    void AutoPilot(ref bool pL, ref bool pR, ref bool pJ, ref bool pS)
    {
        if (teleporting) return; float look = speed * 1.15f + 6f; int pick = lane; float best = 1e9f;
        for (int l = 0; l < 3; l++)
        {
            float cost = Mathf.Abs(l - lane) * 0.4f + (l == 1 ? 0f : 0.2f);
            foreach (var o in live)
            {
                if (o.z1 < z - 0.5f || o.z0 > z + look) continue;
                if (Mathf.Abs(o.cx - LaneX(l)) > o.hw + (o.type == OT.Branch ? 0f : 0.45f)) continue;
                if (o.type == OT.Branch) { cost += 0.3f; continue; }
                float d = Mathf.Max(0.5f, o.z0 - z); cost += (o.type == OT.Piano || o.type == OT.VinylLow) ? 0.6f : 6f + 20f / d;
            }
            if (cost < best) { best = cost; pick = l; }
        }
        if (!inMetro && z > tunnelZ - 26f) pick = 2;
        if (pick != lane && laneCool <= 0) { if (pick < lane) pL = true; else pR = true; laneCool = 0.17f; }
        foreach (var o in live)
        {
            if (o.z1 < z || o.z0 > z + speed * 0.5f || Mathf.Abs(o.cx - x) > o.hw + 0.05f) continue; float d = o.z0 - z; if (d <= 0) continue;
            if ((o.type == OT.Piano && d < speed * 0.26f && y < 0.1f) || (o.type == OT.VinylLow && d < speed * 0.24f)) pJ = true;
            if (o.type == OT.Branch && d < speed * 0.42f && slideT <= 0) pS = true;
        }
    }
    float GroundAt(float px, float pz, float feetY)
    {
        float g = 0; foreach (var o in live) if (o.type == OT.Piano && pz >= o.z0 && pz <= o.z1 && Mathf.Abs(px - o.cx) < 1.15f && feetY >= PianoTop - 0.6f) g = PianoTop; return g;
    }
    void AnimateKeys(Ob o)
    {
        bool on = grounded && y > 1.0f && z >= o.z0 && z <= o.z1 && Mathf.Abs(x - o.cx) < 1.2f; int ki = on ? Mathf.Clamp((int)((z - o.z0 - 0.35f) / 0.55f), 0, o.keys.Count - 1) : -1;
        if (ki != o.lastKey && ki >= 0) AudioManager.I.Sfx("piano" + (ki % 8), 0.5f); o.lastKey = ki;
        for (int i = 0; i < o.keys.Count; i++) { var p = o.keys[i].localPosition; p.y = Mathf.Lerp(p.y, i == ki ? RNProps.KeyDown : RNProps.KeyRest, 20 * Time.deltaTime); o.keys[i].localPosition = p; }
    }
    public void QaMetro() { if (!inMetro) { z = tunnelZ + 3f; lane = 2; x = LaneX(2); } }   // solo pruebas
    void Hit(Ob o)
    {
        if (YSPSDebug.God) return;
        Debug.Log("RN hit " + o.type + " v" + o.variant + " lane" + o.lane + " z0=" + o.z0.ToString("F0") + " playerZ=" + z.ToString("F1") + " x=" + x.ToString("F1") + " y=" + y.ToString("F2") + " slide=" + slideT.ToString("F2") + " grounded=" + grounded);
        invul = assist ? 2f : 1.4f; hitSlow = assist ? 0.7f : 0.55f; gap -= assist ? 2.5f : 4f; hurtT = 0.5f; shake = 0.5f; AudioManager.I.Sfx("hit", 1f); StartCoroutine(Fx.Glitch(0.4f)); UIManager.I.Damage();
        if (gap <= 2.5f) GameController.I.Defeat("El Eco te alcanzó en las calles de Nueva York.");
    }
    void PlaceActors()
    {
        ari.transform.position = new Vector3(x, y, z); ari.transform.rotation = Quaternion.identity;
        ari.pose = hurtT > 0 ? Pose.Hurt : slideT > 0 ? Pose.Slide : !grounded ? (vy > 2 ? Pose.Jump : Pose.Fall) : Pose.Run; ari.speed = speed / 16f;
        ari.SetVisible(invul <= 0 || Mathf.FloorToInt(Time.time * 14) % 2 == 0);
        chaser.transform.position = new Vector3(Mathf.Lerp(chaser.transform.position.x, x, 4 * Time.deltaTime), 0, z - gap); chaser.speed = speed / 14f;
    }
    void Recycle(List<Transform> list, List<float> zs, float limitEnd)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (!list[i].gameObject.activeSelf || zs[i] + 40f >= z - 60f) continue;
            float far = zs[0]; for (int j = 1; j < zs.Count; j++) far = Mathf.Max(far, zs[j]); float nz = far + 40f;
            if (nz + 40f <= limitEnd + 0.01f) { zs[i] = nz; list[i].position = new Vector3(0, 0, nz); } else list[i].gameObject.SetActive(false);
        }
    }
    void Environment()
    {
        if (!inMetro) Recycle(sChunks, sZ, tunnelZ); else Recycle(mChunks, mZ, Length + 200f);
        fill.transform.position = new Vector3(0, 4, z + 6); fillG.transform.position = new Vector3(-6.5f, 2.6f, z + 14);
    }
    void Camera_(float dt)
    {
        shake = Mathf.MoveTowards(shake, 0, dt * 1.6f); Vector3 sh = Random.insideUnitSphere * shake * 0.3f * U.Shake;
        Vector3 want = new Vector3(x * 0.55f, 4.7f + y * 0.35f, z - 8.6f); cam.transform.position = Vector3.Lerp(cam.transform.position, want, 12 * dt) + sh;
        cam.transform.rotation = Quaternion.LookRotation(new Vector3(x * 0.4f, 1.3f, z + 14f) - cam.transform.position); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 62 + speed * 0.35f + (teleporting ? 14f : 0f), 3 * dt);
    }

    // ───────── Teletransporte al metro ─────────
    IEnumerator EnterMetro()
    {
        teleporting = true; AudioManager.I.Sfx("door", 0.9f); AudioManager.I.Sfx("whoosh", 0.7f, 0.7f);
        yield return UIManager.I.Fade(1f, 0.42f);
        for (int i = live.Count - 1; i >= 0; i--) { var o = live[i]; if (o.go) Release(Key(o.type, o.variant), o.go); o.go = null; }
        live.Clear(); while (nextSpawn < obs.Count && obs[nextSpawn].z0 < subStart) nextSpawn++;
        streetRoot.gameObject.SetActive(false); metroRoot.gameObject.SetActive(true); inMetro = true;
        foreach (var sf in world.GetComponentsInChildren<SkyFollow>(true)) sf.gameObject.SetActive(false);
        U.Ambient(new Color(0.38f, 0.22f, 0.52f), Pal.H("#2A0F3F"), 0.0052f); cam.backgroundColor = Pal.H("#1A0A2A"); moon.intensity = 0.28f; moon.color = Pal.H("#D68CFF"); fill.color = Pal.H("#FF4FD0"); fill.intensity = 3.2f; fill.range = 22f; fillG.intensity = 2.4f; fillG.range = 18f;
        z = subStart; lane = 1; x = LaneX(1); y = 0; vy = 0; slideT = 0; gap = Mathf.Max(gap, 10f); chaser.transform.position = new Vector3(x, 0, z - gap);
        cam.transform.position = new Vector3(x * 0.55f, 4.7f, z - 8.6f); shake = 0.6f;
        yield return U.Wait(0.4f);
        UIManager.I.Hint("¡Estación de metro! Sigue corriendo: pianos, zapatillas, vinilos y bolas de cristal.", 5.5f); AudioManager.I.Sfx("heart", 0.8f);
        invul = Mathf.Max(invul, 1.5f); teleporting = false;
        yield return UIManager.I.Fade(0f, 0.7f);
    }

    IEnumerator Finish()
    {
        if (finished) yield break; finished = true; lane = 1; AudioManager.I.SetTension(0); AudioManager.I.Sfx("done", 1f);
        while (z < Length + 24f) { x = Mathf.MoveTowards(x, 0, 6 * Time.deltaTime); yield return null; }
        ari.pose = Pose.Celebrate; ari.SetVisible(true); chaser.gameObject.SetActive(false);
        yield return NarrativeManager.I.Say(Who.Ari, "La canción termina... pero yo sigo. Vamos.", 3f);
        ari.gameObject.SetActive(false); AudioManager.I.Sfx("door", 0.8f); yield return U.Wait(0.5f);
        attempts = 0; GameController.I.CompleteChapter();
    }
}
