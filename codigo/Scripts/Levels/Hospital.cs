using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ═════════════════════════ PUERTA ═════════════════════════
/// <summary>Puerta de hospital en el centro de un pasaje: marco azul verdoso, hoja con ventanilla de persiana y relleno de pared a ambos lados.
/// Avisa de su estado a la IA (HospitalScene.Nav).</summary>
public class HDoor : MonoBehaviour
{
    public Vector2Int tile; public bool open; public float sign = -1; Transform pivot; float ang; Interactable inter; HospitalScene h;
    public static HDoor Create(Transform parent, HDecor dec, Vector3 center, bool travelX, Vector2Int tile, HospitalScene h, bool startOpen)
    {
        const float OW = HospitalScene.T - 0.3f, DW = 1.15f, DH = 2.25f, WH = HospitalScene.WALL_H;
        var g = new GameObject("Door"); g.transform.SetParent(parent, false); g.transform.position = center; g.transform.rotation = Quaternion.Euler(0, travelX ? 90 : 0, 0);
        var d = g.AddComponent<HDoor>(); d.h = h; d.tile = tile; d.open = startOpen; var t = g.transform;
        float fx = DW / 2 + (OW - DW) / 4, fw = (OW - DW) / 2;
        for (int s = -1; s <= 1; s += 2) U.Box(t, new Vector3(s * fx, WH / 2, 0), new Vector3(fw, WH, 0.3f), dec.wall[(tile.x + tile.y) % 3]);       // relleno de pared
        U.Box(t, new Vector3(0, DH + (WH - DH) / 2, 0), new Vector3(DW, WH - DH, 0.3f), dec.wall[(tile.x + tile.y) % 3]);                               // dintel
        for (int s = -1; s <= 1; s += 2) U.Box(t, new Vector3(s * (DW / 2 + 0.04f), DH / 2, 0), new Vector3(0.08f, DH, 0.36f), dec.teal, false);      // jambas
        U.Box(t, new Vector3(0, DH + 0.04f, 0), new Vector3(DW + 0.16f, 0.08f, 0.36f), dec.teal, false);
        d.pivot = new GameObject("pivot").transform; d.pivot.SetParent(t, false); d.pivot.localPosition = new Vector3(-DW / 2, 0, 0);
        var leaf = U.Box(d.pivot, new Vector3(DW / 2, DH / 2, 0), new Vector3(DW - 0.02f, DH - 0.02f, 0.07f), dec.tealDark);
        for (int f = -1; f <= 1; f += 2)
        {
            float z = f * 0.045f;
            U.Box(d.pivot, new Vector3(DW / 2, 0.45f, z), new Vector3(DW - 0.2f, 0.7f, 0.02f), dec.teal, false);                                    // panel inferior
            U.Box(d.pivot, new Vector3(DW / 2, 1.5f, z), new Vector3(0.56f, 0.7f, 0.025f), Pal.Lit(Pal.H("#0D1B1D"), 0.8f), false);               // ventanilla oscura
            for (int i = 0; i < 6; i++) U.Box(d.pivot, new Vector3(DW / 2, 1.2f + i * 0.11f, z * 1.5f), new Vector3(0.56f, 0.04f, 0.012f), dec.slat, false).transform.localRotation = Quaternion.Euler(f * 22, 0, 0);   // persiana
            U.Cyl(d.pivot, new Vector3(DW - 0.12f, 1.0f, f * 0.1f), 0.025f, 0.06f, dec.steel, false).transform.localRotation = Quaternion.Euler(90, 0, 0);
            var tm = U.Label(d.pivot, "HAB " + ((tile.x * 3 + tile.y * 7) % 90 + 10), new Vector3(DW / 2, 2.0f, f * 0.05f), 0.11f, Pal.H("#E8DCC4")); if (f > 0) HDecor.Face(tm);
        }
        d.ang = startOpen ? 95 * d.sign : 0; d.pivot.localRotation = Quaternion.Euler(0, d.ang, 0);
        d.inter = leaf.AddComponent<Interactable>(); d.inter.prompt = startOpen ? "Cerrar puerta" : "Abrir puerta"; d.inter.onUse = () => d.PlayerToggle(); d.inter.reach = 2.4f;
        return d;
    }
    void PlayerToggle()
    {
        Vector3 c = Center; if (open && (Flat(h.Player.transform.position, c) < 1.1f || h.AnyEnemyNear(c, 1.3f))) { UIManager.I.Hint("Algo bloquea la puerta.", 1.5f); return; }
        SetOpen(!open, true);
    }
    public Vector3 Center => HospitalScene.Center(tile);
    static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0; return Vector3.Distance(a, b); }
    public void SetOpen(bool o, bool byPlayer) { open = o; inter.prompt = o ? "Cerrar puerta" : "Abrir puerta"; AudioManager.I.Sfx(o ? "door" : "slam", byPlayer ? 0.7f : 1f, Random.Range(0.9f, 1.1f), Center); }
    void Update() { float tg = open ? 95 * sign : 0; ang = Mathf.MoveTowards(ang, tg, 220 * Time.deltaTime); pivot.localRotation = Quaternion.Euler(0, ang, 0); }
}

// ═════════════════════════ LINTERNA ═════════════════════════
/// <summary>Linterna potente: haz estrecho muy brillante + haz ancho suave + un pequeño relleno cerca de ti. Espanta a los recuerdos.</summary>
public class FlashlightController : MonoBehaviour
{
    public float battery = 100; public bool on, locked; Light beam, wide, fill; PlayerController pc; Camera cam; Transform rig;
    public void Init(PlayerController p, Camera c)
    {
        pc = p; cam = c; rig = new GameObject("Flashlight").transform; rig.SetParent(c.transform, false); rig.localPosition = new Vector3(0.28f, -0.22f, 0.3f);
        beam = rig.gameObject.AddComponent<Light>(); beam.type = LightType.Spot; beam.spotAngle = 46; beam.innerSpotAngle = 20; beam.range = 30; beam.intensity = 22f; beam.color = Pal.H("#FFF4E0"); beam.shadows = LightShadows.None; beam.enabled = false;
        var w = new GameObject("flashWide").transform; w.SetParent(rig, false); wide = w.gameObject.AddComponent<Light>(); wide.type = LightType.Spot; wide.spotAngle = 88; wide.innerSpotAngle = 40; wide.range = 15; wide.intensity = 5f; wide.color = Pal.H("#F4EEE2"); wide.shadows = LightShadows.None; wide.enabled = false;
        var f = new GameObject("flashFill").transform; f.SetParent(c.transform, false); f.localPosition = new Vector3(0, 0.1f, 0.2f); fill = f.gameObject.AddComponent<Light>(); fill.type = LightType.Point; fill.range = 4.5f; fill.intensity = 0.7f; fill.color = Pal.H("#E8E0D0"); fill.shadows = LightShadows.None; fill.enabled = false;
    }
    /// <summary>Línea de visión libre de paredes y puertas (ignora a la propia jugadora y a los fantasmas).</summary>
    static bool Clear(Vector3 from, Vector3 to, Transform ignoreRoot)
    {
        Vector3 d = to - from; float len = d.magnitude; if (len < 0.01f) return true;
        foreach (var h in Physics.RaycastAll(from, d / len, len, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.transform.root != ignoreRoot) return false;
        return true;
    }
    public void SetFirstPerson(bool fp) { if (rig) rig.localPosition = fp ? new Vector3(0.2f, -0.18f, 0.25f) : new Vector3(0.28f, -0.22f, 0.3f); }
    void Update()
    {
        if (beam == null) return; float dt = Time.deltaTime; bool modal = UIManager.I.Modal || Time.timeScale == 0;
        if (!modal && Inp.Pressed(K.F) && !locked) { on = !on; AudioManager.I.Sfx("flash", 0.7f); }
        if (on) { battery -= 4.5f * dt; if (battery <= 0) { battery = 0; on = false; locked = true; AudioManager.I.Sfx("glitch", 0.5f); UIManager.I.Hint("Batería agotada: espera a que se recargue.", 2.5f); } }
        else { battery = Mathf.Min(100, battery + 7f * dt); if (locked && battery >= 30) locked = false; }
        beam.enabled = wide.enabled = fill.enabled = on; pc.flashlightOn = on; if (!on) return;
        float k = battery < 20 ? (Random.value > 0.35f ? 1 : 0.2f) : 1f; beam.intensity = 22f * k; wide.intensity = 5f * k;
        foreach (var e in new List<HEnemy>(HEnemy.All))
        {
            if (e == null || e.state == HEnemy.S.Gone) continue;
            Vector3 o = beam.transform.position, to = e.Chest - o; float d = to.magnitude; if (d > 24f || Vector3.Angle(beam.transform.forward, to) > 27f) continue;
            if (Clear(o, e.Chest, pc.transform.root)) e.Lit(dt);
        }
    }
}

public class FlickerLight : MonoBehaviour
{
    public Light l; public Material m; public Color em; float b; float t;
    void Start() { b = l.intensity; t = Random.value * 5; }
    void Update()
    {
        t -= Time.deltaTime; if (t > 0) return; float k = Random.value > 0.5f ? 1 : Random.Range(0, 0.25f); l.intensity = b * k; if (m != null) m.SetColor("_EmissionColor", em * k * 2f); t = Random.Range(0.04f, 0.5f) * (Random.value > 0.85f ? 6 : 1);
    }
}

// ═════════════════════════ RECUERDOS (ENEMIGOS) ═════════════════════════
/// <summary>Un recuerdo del hospital hecho fantasma (espectro, novia, niña, enfermera o alma errante).
/// Patrulla, te ve, te persigue; si lo alumbras con la linterna se asusta y huye, y si lo mantienes alumbrado se disipa.</summary>
public class HEnemy : MonoBehaviour
{
    public static readonly List<HEnemy> All = new List<HEnemy>();
    public enum S { Patrol, Spawn, Alert, Chase, Flee, Search, Capture, Gone }
    public S state = S.Spawn; public int kind; HospitalScene h; Humanoid body; GhostVisual gv; Transform vis; List<Vector2Int> path = new List<Vector2Int>(); int pi;
    float timer, repath, lost, breach, stateT, speedMul = 1, litTime, seed; int litFrame = -9; Vector3 lastKnown; float stepT;
    public Vector3 Chest => transform.position + Vector3.up * 1.2f; public bool Threat => state == S.Chase || state == S.Alert;

    public static HEnemy Spawn(HospitalScene h, Vector3 p, int kind, bool patrol)
    {
        var g = new GameObject(HGhostModels.Name(kind)); g.transform.position = p; var e = g.AddComponent<HEnemy>(); e.h = h; e.kind = kind; e.seed = Random.value * 10f;
        if (kind == 0) { e.body = Humanoid.CreateEco(g.transform, 1.15f); e.body.StartCoroutine(e.body.GlitchIn(1.2f)); U.Lamp(g.transform, new Vector3(0, 1.1f, 0), Pal.H("#FF6A8A"), 0.7f, 4.5f); }
        else { e.gv = HGhostModels.Build(kind, g.transform); e.vis = e.gv.transform; e.gv.SetAlpha(0f); e.StartCoroutine(e.FadeIn()); e.speedMul = kind == 1 ? 1.0f : kind == 2 ? 0.95f : kind == 3 ? 1.1f : kind == 4 ? 0.9f : 1.2f; }
        var c = g.AddComponent<CapsuleCollider>(); c.isTrigger = true; c.height = 2.0f; c.radius = 0.45f; c.center = new Vector3(0, 1.0f, 0);
#if UNITY_EDITOR
        Debug.Log("YSPS fantasma " + g.name + " en " + p);
#endif
        e.state = patrol ? S.Patrol : S.Spawn; e.timer = 1.4f; AudioManager.I.Sfx("glitch", 0.7f, 0.8f, p); return e;
    }
    IEnumerator FadeIn() { float t = 0; while (t < 1.2f) { t += Time.deltaTime; gv.SetAlpha(Mathf.Clamp01(t / 1.2f)); yield return null; } gv.SetAlpha(1f); }
    void OnEnable() { All.Add(this); } void OnDisable() { All.Remove(this); }
    void Po(Pose p) { if (body != null) body.pose = p; }

    bool CanSee()
    {
        Vector3 pp = h.Player.transform.position + Vector3.up * 1.2f; Vector3 to = pp - (transform.position + Vector3.up * 1.4f); float d = to.magnitude; if (d > 18f) return false;
        Vector3 f = transform.forward; if (d > 4f && Vector3.Angle(f, new Vector3(to.x, 0, to.z)) > 70f) return false;
        if (Physics.Linecast(transform.position + Vector3.up * 1.4f, pp, out var hit, ~0, QueryTriggerInteraction.Ignore)) return hit.transform.root == h.Player.transform.root;
        return true;
    }
    /// <summary>La linterna lo está alumbrando este fotograma.</summary>
    public void Lit(float dt)
    {
        if (state == S.Gone || state == S.Spawn || state == S.Capture) return; litFrame = Time.frameCount; litTime += dt; Flash();
        if (litTime > 1.5f) Dissolve();
    }
    public void Flash()
    {
        if (state == S.Spawn || state == S.Capture || state == S.Gone) return;
        if (state != S.Flee) { AudioManager.I.Sfx("glitch", 0.6f, 1.3f, transform.position); path = h.Nav.Path(h.Tile(transform.position), h.FarTileFrom(h.Player.transform.position)); pi = 0; Po(Pose.Hurt); }
        state = S.Flee; stateT = 3.8f; lost = 0;
    }
    void Dissolve() { if (state == S.Gone) return; state = S.Gone; h.OnGhostGone(this); StartCoroutine(DissolveRoutine()); }
    IEnumerator DissolveRoutine()
    {
        AudioManager.I.Sfx("done", 0.5f, 1.6f, transform.position); float t = 0;
        while (t < 0.8f) { t += Time.deltaTime; float k = 1f - t / 0.8f; if (gv != null) gv.SetAlpha(k * (Random.value > 0.4f ? 1f : 0.3f)); if (body != null) body.SetVisible(Random.value < k); transform.localScale = Vector3.one * (0.6f + 0.4f * k); yield return null; }
        Destroy(gameObject);
    }
    public void Alert(Vector3 p) { if (state == S.Chase || state == S.Spawn || state == S.Flee || state == S.Gone) return; lastKnown = p; state = S.Alert; stateT = 1.5f; }

    S dbgPrev;
    void Update()
    {
        if (h == null || h.Player == null || state == S.Gone) return;
#if UNITY_EDITOR
        if (state != dbgPrev) { Debug.Log("YSPS " + name + ": " + dbgPrev + " -> " + state + " lit=" + litTime.ToString("0.0")); dbgPrev = state; }
#endif
        float dt = Time.deltaTime; Vector3 pp = h.Player.transform.position; float dist = Vector3.Distance(transform.position, pp); stateT -= dt;
        if (Time.frameCount - litFrame > 3) litTime = Mathf.Max(0, litTime - dt * 0.6f);
        switch (state)
        {
            case S.Spawn: timer -= dt; Po(Pose.Idle); Face(pp); if (timer <= 0) { state = S.Alert; stateT = 2f; lastKnown = pp; AudioManager.I.Sfx("heart", 0.6f, 1f, transform.position); } break;
            case S.Alert: Face(lastKnown); Po(Pose.Look); if (CanSee()) { state = S.Chase; repath = 0; h.FirstChase(this); } else if (stateT <= 0) { state = S.Search; stateT = 9f; Route(lastKnown); } break;
            case S.Chase:
                Po(Pose.Run); if (body != null) body.speed = 0.9f; if (CanSee()) { lost = 0; lastKnown = pp; } else lost += dt;
                repath -= dt; if (repath <= 0) { repath = 0.4f; Route(CanSee() ? pp : lastKnown); }
                Follow(h.ChaseSpeed); if (dist < 1.2f && h.Vulnerable) { state = S.Capture; h.OnCaught(this); }
                if (lost > 3.5f) { state = S.Search; stateT = 9f; Route(lastKnown); } break;
            case S.Flee: Po(Pose.Run); Follow(5.4f); if (stateT <= 0) { state = S.Search; stateT = 8f; Route(lastKnown = pp); if (gv != null) gv.SetAlpha(1f); } break;
            case S.Search:
                Po(Pose.Walk); if (CanSee()) { state = S.Chase; h.FirstChase(this); break; }
                Follow(2.3f); if (pi >= path.Count && stateT > 0) { Route(h.RandomTileNear(transform.position, 3)); }
                if (stateT <= 0) { state = S.Patrol; path.Clear(); } break;
            case S.Patrol:
                Po(Pose.Walk); if (pi >= path.Count) Route(h.RandomFloorTile()); Follow(1.8f); if (CanSee()) { state = S.Alert; stateT = 1.2f; lastKnown = pp; } break;
            case S.Capture: Po(Pose.Lunge); break;
        }
        if (gv != null)
        {   // flotan, ondulan; si están asustados titilan y tiemblan
            if (state == S.Flee) { gv.SetAlpha(Random.value > 0.5f ? 0.85f : 0.25f); vis.localPosition = new Vector3(Random.Range(-0.05f, 0.05f), 0.15f + Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f)); }
            else vis.localPosition = new Vector3(0, 0.12f + 0.07f * Mathf.Sin(Time.time * 2.2f + seed), 0);
        }
        if (state != S.Spawn && state != S.Capture && dist < 22f) { stepT -= dt; if (stepT <= 0) { stepT = state == S.Chase || state == S.Flee ? 0.3f : 0.6f; AudioManager.I.Sfx(kind == 0 ? "step" : "buzz", Mathf.Clamp01(1 - dist / 22f) * (kind == 0 ? 0.7f : 0.25f), kind == 0 ? 0.75f : Random.Range(0.6f, 0.9f), transform.position); } }
        if (dist > 90f && state != S.Chase && state != S.Spawn) Destroy(gameObject);
    }
    void Face(Vector3 p) { Vector3 d = p - transform.position; d.y = 0; if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), 8 * Time.deltaTime); }
    void Route(Vector3 world) { Route(h.Tile(world)); }
    void Route(Vector2Int to) { path = h.Nav.Path(h.Tile(transform.position), to); pi = path.Count > 1 ? 1 : path.Count; breach = 0; }
    void Follow(float speed)
    {
        if (pi >= path.Count) return; Vector3 tgt = HospitalScene.Center(path[pi]); tgt.y = transform.position.y; var door = h.DoorAt(path[pi]);
        if (door != null && !door.open) { Vector3 dd = tgt - transform.position; if (dd.magnitude < 2.0f) { Face(tgt); Po(Pose.Door); breach += Time.deltaTime; if (breach > h.BreachTime) { door.SetOpen(true, false); breach = 0; } return; } }
        Vector3 d = tgt - transform.position; float step = speed * speedMul * Time.deltaTime; if (d.magnitude <= step) { transform.position = tgt; pi++; } else { transform.position += d.normalized * step; Face(tgt); }
    }
}

// ═════════════════════════ ESCENA ═════════════════════════
public class HospitalScene : MonoBehaviour
{
    public const float T = 3.2f, WALL_H = 3.3f; const int NX = 9, NY = 6, W = NX * 2 + 1, H = NY * 2 + 1;
    public PlayerController Player; [System.NonSerialized] public GridNav Nav; public bool Vulnerable = true; public float BreachTime = 2.8f;
    public float ChaseSpeed => Mathf.Min(4.8f, 3.7f + elapsed * 0.004f);
    readonly bool[,] floor = new bool[W, H]; readonly Dictionary<Vector2Int, HDoor> doors = new Dictionary<Vector2Int, HDoor>();
    List<Vector2Int> solution = new List<Vector2Int>(); List<Vector2Int> nodes = new List<Vector2Int>(); Vector2Int startT, exitT; Camera cam; Humanoid ari; FlashlightController fl; HDecor dec; HospitalMinimap mini;
    float elapsed, hold, holdNeed, invuln, cullT, revealT; bool escapeOpen, finished, seenGhost, doorShut; Vector3 respawn; int lastIdx; Transform exitL, exitR; Image batBar, threatBar; Text objective, holdText, ghostText; Transform consoleT;
    Vector4 batA = new Vector4(0.02f, 0.84f, 0.2f, 0.87f), thrA = new Vector4(0.02f, 0.78f, 0.2f, 0.81f); bool[] ecoDone = new bool[3];
    readonly List<Light> lamps = new List<Light>(); readonly List<KeyValuePair<Transform, Vector3>> cells = new List<KeyValuePair<Transform, Vector3>>();
    static readonly Vector2Int[] DIRS = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    public static Vector3 Center(Vector2Int t) => new Vector3(t.x * T, 0, t.y * T);
    public Vector2Int Tile(Vector3 p) => new Vector2Int(Mathf.Clamp(Mathf.RoundToInt(p.x / T), 0, W - 1), Mathf.Clamp(Mathf.RoundToInt(p.z / T), 0, H - 1));
    public HDoor DoorAt(Vector2Int t) { doors.TryGetValue(t, out var d); return d; }
    public bool AnyEnemyNear(Vector3 p, float r) { foreach (var e in HEnemy.All) if (Vector3.Distance(e.transform.position, p) < r) return true; return false; }
    public Vector2Int RandomFloorTile() { return nodes.Count > 0 ? nodes[Random.Range(0, nodes.Count)] : startT; }
    public Vector2Int RandomTileNear(Vector3 p, int r) { var c = Tile(p); for (int i = 0; i < 30; i++) { var t = new Vector2Int(c.x + Random.Range(-r, r + 1), c.y + Random.Range(-r, r + 1)); if (t.x >= 0 && t.y >= 0 && t.x < W && t.y < H && floor[t.x, t.y]) return t; } return c; }
    public Vector2Int FarTileFrom(Vector3 p) { Vector2Int best = startT; float bd = -1; for (int i = 0; i < 10; i++) { var t = nodes[Random.Range(0, nodes.Count)]; float d = Vector3.Distance(Center(t), p); if (d > bd) { bd = d; best = t; } } return best; }
    bool Open(Vector2Int n) { return n.x >= 0 && n.y >= 0 && n.x < W && n.y < H && floor[n.x, n.y]; }

    // ───────── Navegación en rejilla con puertas ─────────
    public class GridNav
    {
        HospitalScene h; public GridNav(HospitalScene h) { this.h = h; }
        public List<Vector2Int> Path(Vector2Int from, Vector2Int to)
        {
            var dist = new float[W, H]; var prev = new Vector2Int[W, H]; for (int x = 0; x < W; x++) for (int y = 0; y < H; y++) dist[x, y] = 1e9f;
            var open = new List<Vector2Int> { from }; dist[from.x, from.y] = 0;
            while (open.Count > 0)
            {
                int bi = 0; for (int i = 1; i < open.Count; i++) if (dist[open[i].x, open[i].y] < dist[open[bi].x, open[bi].y]) bi = i; var c = open[bi]; open.RemoveAt(bi); if (c == to) break;
                foreach (var d in DIRS)
                {
                    var n = c + d; if (!h.Open(n)) continue; float cost = 1; var door = h.DoorAt(n); if (door != null && !door.open) cost += 10;
                    if (dist[c.x, c.y] + cost < dist[n.x, n.y]) { dist[n.x, n.y] = dist[c.x, c.y] + cost; prev[n.x, n.y] = c; if (!open.Contains(n)) open.Add(n); }
                }
            }
            var res = new List<Vector2Int>(); if (dist[to.x, to.y] > 1e8f) return res; var cur = to; while (cur != from) { res.Add(cur); cur = prev[cur.x, cur.y]; }
            res.Add(from); res.Reverse(); return res;
        }
    }

    void Start()
    {
        Nav = new GridNav(this); Generate(); Build(); SetupPlayer(); BuildHud();
        U.Ambient(new Color(0.06f, 0.07f, 0.08f), Pal.H("#060D0C"), 0.05f); RenderSettings.ambientLight = new Color(0.055f, 0.065f, 0.075f); RenderSettings.fogDensity = 0.048f;
        Fx.Setup(cam, 0.7f, 0.5f, Pal.H("#D6E6E2"), -28);
        AudioManager.I.PlayMusic("l2_the_cure", 0.7f, 1.5f); AudioManager.I.SetTension(0);
        StartCoroutine(Intro()); StartCoroutine(Spawner()); StartCoroutine(Ambience()); StartCoroutine(InitialGhosts(5, 0.4f)); invuln = 7f;
    }

    // ───────── Laberinto: UNA entrada (oeste) y UNA salida (este), con callejones y bucles ─────────
    void Generate()
    {
        var rnd = new System.Random(2718); var seen = new bool[NX, NY]; var stack = new Stack<Vector2Int>(); seen[0, 0] = true; stack.Push(Vector2Int.zero); floor[1, 1] = true;
        while (stack.Count > 0)
        {
            var c = stack.Peek(); var opts = new List<Vector2Int>(); foreach (var d in DIRS) { var n = c + d; if (n.x >= 0 && n.y >= 0 && n.x < NX && n.y < NY && !seen[n.x, n.y]) opts.Add(d); }
            if (opts.Count == 0) { stack.Pop(); continue; }
            var dd = opts[rnd.Next(opts.Count)]; var nn = c + dd; seen[nn.x, nn.y] = true; floor[c.x * 2 + 1 + dd.x, c.y * 2 + 1 + dd.y] = true; floor[nn.x * 2 + 1, nn.y * 2 + 1] = true; stack.Push(nn);
        }
        int loops = 0; for (int tries = 0; tries < 200 && loops < 5; tries++)
        {
            Vector2Int t; if (rnd.Next(2) == 0) t = new Vector2Int(rnd.Next(NX - 1) * 2 + 2, rnd.Next(NY) * 2 + 1); else t = new Vector2Int(rnd.Next(NX) * 2 + 1, rnd.Next(NY - 1) * 2 + 2);
            if (!floor[t.x, t.y]) { floor[t.x, t.y] = true; loops++; }
        }
        for (int x = 0; x < NX; x++) for (int y = 0; y < NY; y++) nodes.Add(new Vector2Int(x * 2 + 1, y * 2 + 1));
        startT = new Vector2Int(0, 1); floor[0, 1] = true;                                  // vestíbulo de entrada (pared oeste sellada)
        var dist = new Dictionary<Vector2Int, int>(); Bfs(new Vector2Int(1, 1), dist);
        int bestY = 1, bd = -1; for (int cy = 0; cy < NY; cy++) { var c = new Vector2Int(NX * 2 - 1, cy * 2 + 1); if (dist.ContainsKey(c) && dist[c] > bd) { bd = dist[c]; bestY = c.y; } }
        exitT = new Vector2Int(W - 1, bestY); floor[exitT.x, exitT.y] = true;              // pasillo de quirófano en el borde este
        var prev = Bfs(startT, new Dictionary<Vector2Int, int>()); var cur = exitT; while (cur != startT) { solution.Add(cur); cur = prev[cur]; } solution.Add(startT); solution.Reverse();
        Debug.Log("YSPS hospital: camino de la entrada a la salida = " + solution.Count + " casillas");
    }
    Dictionary<Vector2Int, Vector2Int> Bfs(Vector2Int from, Dictionary<Vector2Int, int> dist)
    {
        var prev = new Dictionary<Vector2Int, Vector2Int>(); var q = new Queue<Vector2Int>(); q.Enqueue(from); dist[from] = 0;
        while (q.Count > 0) { var c = q.Dequeue(); foreach (var d in DIRS) { var n = c + d; if (!Open(n) || dist.ContainsKey(n)) continue; dist[n] = dist[c] + 1; prev[n] = c; q.Enqueue(n); } }
        return prev;
    }

    void Build()
    {
        var root = new GameObject("Hospital").transform; var rnd = new System.Random(99); dec = new HDecor();
        var walls = new GameObject("walls").transform; walls.SetParent(root, false); var floors = new GameObject("floors").transform; floors.SetParent(root, false); var doorsRoot = new GameObject("puertas").transform; doorsRoot.SetParent(root, false);
        var fixture = Pal.NewLit(Pal.H("#BFE0D0"), 0.2f, 0.7f);
        // puertas: en pasajes lejos de la entrada y de la salida
        var cand = new List<Vector2Int>(); for (int x = 0; x < W; x++) for (int y = 0; y < H; y++) if (floor[x, y] && (x % 2 == 0) != (y % 2 == 0)) cand.Add(new Vector2Int(x, y));
        foreach (var t in cand)
        {
            if (rnd.NextDouble() > 0.42 || Mathf.Abs(t.x - startT.x) + Mathf.Abs(t.y - startT.y) < 4 || Mathf.Abs(t.x - exitT.x) + Mathf.Abs(t.y - exitT.y) < 4) continue;
            bool travelX = t.x % 2 == 0; doors[t] = HDoor.Create(doorsRoot, dec, Center(t), travelX, t, this, rnd.NextDouble() < 0.28);
        }
        for (int x = 0; x < W; x++) for (int y = 0; y < H; y++)
        {
            if (!floor[x, y]) continue; var t = new Vector2Int(x, y); Vector3 c = Center(t); bool cell = x % 2 == 1 && y % 2 == 1; int vw = ((x / 2) + (y / 2) * 3) % 3;
            var grp = new GameObject("t" + x + "_" + y).transform; grp.SetParent(root, false); grp.position = c; cells.Add(new KeyValuePair<Transform, Vector3>(grp, c));
            U.Box(floors, c + new Vector3(0, -0.05f, 0), new Vector3(T, 0.1f, T), dec.floor); U.Box(floors, c + new Vector3(0, WALL_H + 0.05f, 0), new Vector3(T, 0.1f, T), dec.ceil, false);
            int nb = 0; Vector2Int openDir = Vector2Int.zero; foreach (var d in DIRS) if (Open(t + d)) { nb++; openDir = d; }
            foreach (var d in DIRS)
            {
                var n = t + d; if (Open(n)) continue;
                bool exitWall = t == exitT && d == Vector2Int.right, entryWall = t == startT && d == Vector2Int.left; Vector3 dv = new Vector3(d.x, 0, d.y);
                Vector3 e = c + dv * (T / 2f); Vector3 sz = d.x != 0 ? new Vector3(0.3f, WALL_H, T + 0.3f) : new Vector3(T + 0.3f, WALL_H, 0.3f);
                if (!exitWall) U.Box(walls, e + Vector3.up * WALL_H / 2, sz, dec.wall[vw]);
                if (exitWall || entryWall) continue;
                var f = dec.Frame(grp, c, dv, 0.15f); dec.Rail(f);
                double r = rnd.NextDouble();
                if (r < 0.15) dec.Lightbox(f, (float)(rnd.NextDouble() - 0.5) * 0.9f, rnd); else if (r < 0.30) dec.Window(f, (float)(rnd.NextDouble() - 0.5) * 0.9f, rnd); else if (r < 0.38) dec.GlassWall(f, 0);
                else if (r < 0.50) dec.Plaque(f, 0, new[] { "URGENCIAS", "PEDIATRÍA", "LABORATORIO", "FARMACIA", "SILENCIO", "CUIDADOS", "RAYOS X", "ARCHIVO" }[rnd.Next(8)]); else if (r < 0.60 && cell) dec.Curtain(f, rnd);
                if (rnd.NextDouble() < 0.3) dec.WallWires(f, rnd);
            }
            if (cell)
            {   // luz de techo (muchas fundidas o parpadeantes) y mobiliario
                bool dead = rnd.NextDouble() < 0.3; var fm = dead ? Pal.Lit(Pal.H("#3A403E"), 0.2f) : new Material(fixture);
                U.Box(grp, new Vector3(0, WALL_H - 0.05f, 0), new Vector3(1.8f, 0.06f, 0.4f), fm, false);
                if (!dead)
                {
                    bool red = rnd.NextDouble() < 0.12; var l = U.Lamp(grp, new Vector3(0, WALL_H - 0.4f, 0), red ? Pal.H("#FF2A3A") : Pal.H("#B5E6D2"), red ? 1.6f : 1.5f, red ? 7f : 8f); lamps.Add(l);
                    if (rnd.NextDouble() < 0.5) { var fk = l.gameObject.AddComponent<FlickerLight>(); fk.l = l; fk.m = fm; fk.em = Pal.H("#BFE0D0"); }
                }
                if (nb == 1) BuildRoom(grp, openDir, rnd); else Furnish(grp, rnd);
                dec.Papers(grp, rnd, Vector3.zero, rnd.Next(1, 5));
            }
            else if (t != startT && t != exitT && rnd.NextDouble() < 0.5) dec.Pipes(grp, Vector3.zero, x % 2 == 0);
        }
        BuildEntrance(root); BuildExit(root);
        U.Static(walls.gameObject); U.Static(floors.gameObject);
        respawn = Center(startT);
    }
    void BuildRoom(Transform g, Vector2Int od, System.Random rnd)
    {   // habitación sin salida: cama de hierro con hilo rojo, carrito con máquinas retro, lámpara de calor
        Vector3 o = new Vector3(od.x, 0, od.y), perp = new Vector3(-o.z, 0, o.x); float yaw = Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg; float sgn = rnd.Next(2) == 0 ? 1 : -1;
        dec.Bed(g, -o * (T / 2 - 0.15f - 1.02f) + perp * 0.85f * sgn, yaw, rnd);
        dec.Cart(g, -o * (T / 2 - 0.15f - 0.45f) - perp * 0.9f * sgn, yaw + 90, rnd, lamps);
        dec.HeatLamp(g, new Vector3(0, WALL_H - 0.3f, 0), lamps);
        var back = dec.Frame(g, g.position, -o, 0.15f); if (rnd.Next(2) == 0) dec.Lightbox(back, 0, rnd); else dec.GlassWall(back, 0);
        var side = dec.Frame(g, g.position, perp * sgn, 0.15f); dec.Window(side, 0, rnd); dec.WallWires(back, rnd);
    }
    void Furnish(Transform g, System.Random rnd)
    {
        for (int i = 0; i < 4; i++)
        {
            if (rnd.NextDouble() > 0.22) continue; float sx = (i % 2 == 0 ? 1 : -1) * 1.05f, sz = (i < 2 ? 1 : -1) * 1.05f; int k = rnd.Next(3);
            if (k == 0) dec.Wheelchair(g, new Vector3(sx, 0, sz), rnd.Next(360)); else if (k == 1) dec.IVStand(g, new Vector3(sx, 0, sz), rnd, true); else dec.Cart(g, new Vector3(sx * 0.9f, 0, sz * 0.9f), rnd.Next(4) * 90, rnd, lamps);
        }
    }
    void BuildEntrance(Transform root)
    {   // vestíbulo: portón de entrada sellado con tablones y cadenas
        Vector3 c = Center(startT); var f = dec.Frame(root, c, Vector3.left, 0.15f);
        for (int s = -1; s <= 1; s += 2) { U.Box(f, new Vector3(s * 0.7f, 1.3f, 0.06f), new Vector3(1.35f, 2.6f, 0.08f), dec.tealDark, false); U.Box(f, new Vector3(s * 0.7f, 1.7f, 0.1f), new Vector3(0.9f, 1.1f, 0.02f), Pal.Lit(Pal.H("#0D1B1D"), 0.8f), false); }
        for (int i = 0; i < 4; i++) U.Box(f, new Vector3((i - 1.5f) * 0.12f, 1.3f + (i % 2) * 0.2f, 0.15f), new Vector3(2.7f, 0.2f, 0.04f), dec.wood, false).transform.localRotation = Quaternion.Euler(0, 0, (i - 1.5f) * 9f);
        var tm = U.Label(f, "ENTRADA", new Vector3(0, 2.95f, 0.05f), 0.4f, Pal.H("#D86A7A")); HDecor.Face(tm);
        for (int i = 0; i < 3; i++) dec.Yarn(f, new Vector3(-1.3f, 0.9f + i * 0.5f, 0.2f), new Vector3(1.3f, 1.1f + i * 0.4f, 0.2f), new System.Random(i + 3), 0.25f, 0.015f);
        U.Box(root, c + new Vector3(0.2f, 0.45f, 1.0f), new Vector3(0.7f, 0.9f, 0.7f), dec.wood); U.Box(root, c + new Vector3(0.2f, 0.95f, 1.0f), new Vector3(0.85f, 0.06f, 0.85f), dec.cream, false);   // mostrador
        var l = U.Lamp(root, c + new Vector3(0, 2.8f, 0), Pal.H("#FFD9A0"), 1.2f, 7f); lamps.Add(l); var fk = l.gameObject.AddComponent<FlickerLight>(); fk.l = l;
        var tm2 = U.Label(root, "RECEPCIÓN", c + new Vector3(0, 2.75f, -1.2f), 0.45f, Pal.H("#E6B0C4")); tm2.transform.rotation = Quaternion.Euler(0, 90, 0);
    }
    void BuildExit(Transform root)
    {   // quirófano: puertas dobles rosas "O R" con luz de alarma roja, consola del mecanismo y antesala de salida
        Vector3 c = Center(exitT); var f = dec.Frame(root, c, Vector3.right, 0.15f); var leafM = Pal.Lit(Pal.H("#D99AB4"), 0.35f);
        exitL = new GameObject("hojaIzq").transform; exitL.SetParent(f, false); exitR = new GameObject("hojaDer").transform; exitR.SetParent(f, false);
        for (int s = -1; s <= 1; s += 2)
        {
            var lf = s < 0 ? exitL : exitR; U.Box(lf, new Vector3(s * 0.72f, 1.3f, 0.06f), new Vector3(1.43f, 2.6f, 0.1f), leafM);
            U.Box(lf, new Vector3(s * 0.72f, 1.75f, 0.12f), new Vector3(0.5f, 0.5f, 0.03f), Pal.Lit(Pal.H("#0D2A2C"), 0.9f), false); U.Box(lf, new Vector3(s * 0.72f, 0.35f, 0.12f), new Vector3(1.2f, 0.5f, 0.02f), dec.steel, false);
            U.Box(lf, new Vector3(s * 0.18f, 1.1f, 0.15f), new Vector3(0.05f, 0.5f, 0.05f), dec.steel, false);
        }
        U.Box(f, new Vector3(0, 2.6f + (WALL_H - 2.6f) / 2, 0.06f), new Vector3(T - 0.3f, WALL_H - 2.6f, 0.3f), dec.wall[1]);
        var o = U.Label(f, "O R", new Vector3(0, 3.0f, 0.2f), 0.55f, Pal.H("#F2A0C0")); HDecor.Face(o);
        var lampM = new Material(dec.redGlow); U.Box(f, new Vector3(0, 2.72f, 0.2f), new Vector3(0.34f, 0.12f, 0.1f), lampM, false);
        var rl = U.Lamp(f, new Vector3(0, 2.5f, 0.8f), Pal.H("#FF2A3A"), 2.2f, 9f); lamps.Add(rl); var rk = rl.gameObject.AddComponent<FlickerLight>(); rk.l = rl; rk.m = lampM; rk.em = Pal.H("#FF2A3A");
        consoleT = U.Box(root, c + new Vector3(-0.3f, 0.6f, T / 2 - 0.15f - 0.3f), new Vector3(1.1f, 1.2f, 0.5f), Pal.Lit(Pal.H("#34283F"), 0.5f)).transform;
        U.Box(consoleT, new Vector3(0, 0.62f, 0), new Vector3(0.9f, 0.05f, 0.35f), Pal.Glow(Pal.PinkHot, 2f), false);
        var ci = consoleT.gameObject.AddComponent<Interactable>(); ci.prompt = "Activar mecanismo (mantén E)"; ci.reach = 2.6f; ci.onUse = () => { if (!escapeOpen) UIManager.I.Hint("Mantén E para activar el mecanismo de escape.", 2.5f); };
        // antesala de salida (cerrada: no se puede salir del escenario)
        Vector3 b = c + new Vector3(T, 0, 0); var glow = Pal.Glow(Pal.H("#FFD6EC"), 0.8f); var wm = dec.wall[1];
        U.Box(root, b + new Vector3(0, -0.05f, 0), new Vector3(T, 0.1f, T), glow); U.Box(root, b + new Vector3(0, WALL_H + 0.05f, 0), new Vector3(T, 0.1f, T), dec.ceil, false);
        U.Box(root, b + new Vector3(0, WALL_H / 2, T / 2), new Vector3(T + 0.3f, WALL_H, 0.3f), wm); U.Box(root, b + new Vector3(0, WALL_H / 2, -T / 2), new Vector3(T + 0.3f, WALL_H, 0.3f), wm); U.Box(root, b + new Vector3(T / 2, WALL_H / 2, 0), new Vector3(0.3f, WALL_H, T + 0.3f), wm);
        U.Lamp(root, b + Vector3.up * 2.6f, Pal.H("#FFE0F0"), 2.5f, 7f);
        var trig = new GameObject("ExitTrigger"); trig.transform.SetParent(root, false); trig.transform.position = b + Vector3.up; var bc = trig.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(2.4f, 2, 2.4f); trig.AddComponent<ExitTrigger>().h = this;
    }

    void SetupPlayer()
    {
        cam = U.MakeCamera(Pal.H("#030204"), 62, 120);
        var pg = new GameObject("Player"); pg.transform.position = Center(startT); Player = pg.AddComponent<PlayerController>(); Player.cam = cam; Player.allowRun = true; Player.walk = 2.8f; Player.run = 5.3f; Player.camDist = 2.4f; Player.pivot = new Vector3(0, 1.55f, 0);
        ari = Humanoid.CreateArivelle(pg.transform, Outfit.Nurse); Player.body = ari;
        YSPSBeatLights.Rig(pg.transform, YSPSBeatLights.Alarm, 2, 3.5f, 2.3f, 1.6f, 8f, 20f);   // luces de emergencia rojas y azules al ritmo (suaves)
        Player.Teleport(Center(startT), 90f); Player.firstPerson = false; Player.pitch = 8; cam.nearClipPlane = 0.05f; ari.SetVisible(true);
        fl = pg.AddComponent<FlashlightController>(); fl.Init(Player, cam);
        var aura = U.Lamp(pg.transform, new Vector3(0, 1.8f, 0), Pal.H("#C9D8D2"), 0.35f, 4f);
        Containment.Attach(pg.transform, new Bounds(new Vector3((W + 1) * T * 0.5f - T * 0.5f, 1.6f, (H - 1) * T * 0.5f), new Vector3((W + 2) * T - 0.6f, 8f, H * T - 0.6f)));
    }
    void ToggleView()
    {
        Player.firstPerson = !Player.firstPerson; ari.SetVisible(!Player.firstPerson); fl.SetFirstPerson(Player.firstPerson); Player.pitch = Mathf.Clamp(Player.pitch, Player.firstPerson ? -82 : -20, Player.firstPerson ? 82 : 65);
        UIManager.I.Hint(Player.firstPerson ? "Primera persona (V para cambiar)" : "Tercera persona (V para cambiar)", 1.6f); AudioManager.I.Sfx("click", 0.4f);
    }
    void BuildHud()
    {
        var hud = UIManager.I.NewHud();
        UIManager.Card(hud, new Vector4(0.012f, 0.755f, 0.325f, 0.9f), "panelLinterna"); UIManager.Card(hud, new Vector4(0.47f, 0.895f, 0.988f, 0.99f), "panelObjetivo");
        UIManager.Txt(hud, "LINTERNA [F]", 24, Color.white, TextAnchor.MiddleLeft, new Vector4(0.02f, 0.875f, 0.2f, 0.9f)); batBar = UIManager.I.HudBar(hud, batA, Pal.H("#EFE6FF"));
        UIManager.Txt(hud, "AMENAZA", 24, Color.white, TextAnchor.MiddleLeft, new Vector4(0.215f, 0.78f, 0.32f, 0.81f)); threatBar = UIManager.I.HudBar(hud, thrA, Pal.PinkHot);
        objective = UIManager.Txt(hud, "Objetivo: encuentra el quirófano al otro lado del hospital y activa el mecanismo.", 24, Pal.Cream, TextAnchor.UpperRight, new Vector4(0.48f, 0.9f, 0.98f, 0.985f));
        ghostText = UIManager.Txt(hud, "", 24, Pal.Pink, TextAnchor.LowerRight, new Vector4(0.6f, 0.855f, 0.98f, 0.895f));
        holdText = UIManager.Txt(hud, "", 36, Pal.Pink, TextAnchor.MiddleCenter, new Vector4(0.3f, 0.3f, 0.7f, 0.4f));
        UIManager.Txt(hud, "V cámara · M mapa · Shift correr", 22, new Color(1, 1, 1, 0.6f), TextAnchor.LowerRight, new Vector4(0.6f, 0.02f, 0.98f, 0.06f));
        mini = gameObject.AddComponent<HospitalMinimap>(); mini.Init(Player, floor, T, startT, exitT);
    }

    IEnumerator Intro()
    {
        UIManager.I.Hint("F: linterna · E: abrir/cerrar puertas · Shift: correr · V: primera persona", 7f);
        yield return UIManager.I.TitleCard("NIVEL 2 · THE CURE", "Un laberinto con una sola entrada y una sola salida", 3f);
        yield return NarrativeManager.I.Say(Who.Eco, "Siempre quisiste que alguien te curara. Nadie llegó.", 3.4f);
        yield return NarrativeManager.I.Say(Who.Ari, "No necesito que me curen. Necesito salir.", 3f);
    }
    IEnumerator Ambience()
    {
        while (true) { yield return U.Wait(Random.Range(5f, 12f)); Vector3 p = Player.transform.position + Random.onUnitSphere * 14f; AudioManager.I.Sfx(Random.value > 0.5f ? "buzz" : "door", 0.4f, Random.Range(0.6f, 1.0f), p); }
    }
    public void FirstChase(HEnemy e)
    {
        if (seenGhost) return; seenGhost = true; UIManager.I.Hint("¡Alúmbralos con la linterna (F): se asustan y huyen!", 4f);
        NarrativeManager.I.SayAsync(Who.Ari, "Son fantasmas... mis recuerdos, y vienen por mí.", 3.4f);
    }
    IEnumerator InitialGhosts(int n, float delay)
    {
        yield return U.Wait(delay); Physics.SyncTransforms();
        for (int i = 0; i < n; i++) { var t = PickSpawn(30f); if (t.HasValue) HEnemy.Spawn(this, Center(t.Value), PickKind(), true); yield return null; }
    }
    int PickKind() { int[] w = { 1, 1, 1, 2, 2, 3, 3, 4, 4, 5 }; return w[Random.Range(0, w.Length)]; }   // solo fantasmas: espectro, novia, niña, enfermera y alma errante
    IEnumerator Spawner()
    {
        yield return U.Wait(14f);
        while (!finished)
        {
            int max = Mathf.Min(9, 5 + (int)(elapsed / 40f)) + (hold > 0.1f ? 1 : 0);
            if (HEnemy.All.Count < max && invuln <= 0) { var t = PickSpawn(22f); if (t.HasValue) HEnemy.Spawn(this, Center(t.Value), PickKind(), false); }
            yield return U.Wait(Mathf.Lerp(9f, 4.5f, Mathf.Clamp01(elapsed / 150f)));
        }
    }
    Vector2Int? PickSpawn(float minDist)
    {
        for (int i = 0; i < 40; i++)
        {
            var t = nodes[Random.Range(0, nodes.Count)]; Vector3 p = Center(t); float d = Vector3.Distance(p, Player.transform.position); if (d < minDist || d > 90f) continue;
            if (!Physics.Linecast(Player.transform.position + Vector3.up * 1.5f, p + Vector3.up * 1.5f, ~0, QueryTriggerInteraction.Ignore)) continue;   // nunca a la vista
            return t;
        }
        return null;
    }
    public void OnGhostGone(HEnemy e) { if (fl != null) fl.battery = Mathf.Min(100, fl.battery + 8f); AudioManager.I.Sfx("click", 0.4f, 1.5f); }

    void Update()
    {
        if (finished || Time.timeScale == 0) return; float dt = Time.deltaTime; elapsed += dt; invuln -= dt; Vulnerable = invuln <= 0;
        if (!UIManager.I.Modal && Inp.Pressed(K.V)) ToggleView();
#if UNITY_EDITOR && ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;   // pruebas: F10 invoca un recuerdo delante de ti (rota el tipo)
        if (kb != null && kb.f10Key.wasPressedThisFrame) { dbgKind = (dbgKind + 1) % 6; HEnemy.Spawn(this, Player.transform.position + Quaternion.Euler(0, Player.yaw, 0) * Vector3.forward * 6f, dbgKind, false); }
#endif
        UIManager.SetBar(batBar, batA, fl.battery / 100f); batBar.color = fl.locked ? Pal.PinkHot : Pal.H("#EFE6FF");
        ghostText.text = "RECUERDOS: " + HEnemy.All.Count;
        // tensión por cercanía (audio dinámico)
        float near = 99; foreach (var e in HEnemy.All) if (e.Threat) near = Mathf.Min(near, Vector3.Distance(e.transform.position, Player.transform.position));
        float tension = Mathf.Clamp01(1 - (near - 4f) / 24f); AudioManager.I.SetTension(tension); AudioManager.I.SetMusicScale(1f + tension * 0.3f); AudioManager.I.SetDistortion(tension * 0.4f);
        UIManager.SetBar(threatBar, thrA, tension);
        // luces y decorado: solo lo cercano está activo (rendimiento) y como mucho 6 luces
        cullT -= dt; if (cullT <= 0)
        {
            cullT = 0.3f; Vector3 pp = Player.transform.position; foreach (var kv in cells) { bool on = (kv.Value - pp).sqrMagnitude < 34f * 34f; if (kv.Key.gameObject.activeSelf != on) kv.Key.gameObject.SetActive(on); }
            lamps.Sort((a, b) => (a.transform.position - pp).sqrMagnitude.CompareTo((b.transform.position - pp).sqrMagnitude)); int cnt = 0;
            foreach (var l in lamps) { if (l == null) continue; bool on = cnt < 6 && l.gameObject.activeInHierarchy && (l.transform.position - pp).sqrMagnitude < 18f * 18f; if (l.enabled != on) l.enabled = on; if (on) cnt++; }
        }
        // mapa con niebla: solo se dibuja lo explorado
        revealT -= dt; var pt = Tile(Player.transform.position); if (revealT <= 0 && mini != null)
        {
            revealT = 0.2f; mini.Reveal(pt); foreach (var d in DIRS) { var q = pt; for (int i = 0; i < 3; i++) { q += d; if (!Open(q)) break; mini.Reveal(q); } }
        }
        if (!doorShut && pt.x >= 2) { doorShut = true; AudioManager.I.Sfx("slam", 1f); NarrativeManager.I.SayAsync(Who.Ari, "La entrada se selló. Solo hay una salida: al otro lado.", 3.4f); }
        // checkpoints sobre el camino solución
        int idx = solution.IndexOf(pt); if (idx >= 0 && idx - lastIdx >= 8 && !HasThreat()) { lastIdx = idx; respawn = Center(pt); }
        for (int i = 0; i < 3; i++) if (!ecoDone[i] && idx >= solution.Count * (0.18f + i * 0.32f)) { ecoDone[i] = true; StartCoroutine(EcoAppears(i)); }
        // mecanismo (mantener E)
        if (!escapeOpen && !UIManager.I.Modal && Vector3.Distance(Player.transform.position, consoleT.position) < 2.7f && Inp.Held(K.E))
        {
            if (hold <= 0) { holdNeed = Mathf.Clamp(120f - elapsed, 8f, 26f); foreach (var e in new List<HEnemy>(HEnemy.All)) e.Alert(Player.transform.position); AudioManager.I.Sfx("buzz", 1f); NarrativeManager.I.SayAsync(Who.Eco, "No... no, no, no. ¡Deténte!", 2.5f); }
            hold += dt; holdText.text = "Activando mecanismo... " + Mathf.CeilToInt(Mathf.Max(0, holdNeed - hold)) + " s"; Player.control = true;
            if (Mathf.FloorToInt(hold * 2) != Mathf.FloorToInt((hold - dt) * 2)) AudioManager.I.Sfx("click", 0.5f, 0.6f);
            foreach (var e in new List<HEnemy>(HEnemy.All)) e.Alert(Player.transform.position);
            if (hold >= holdNeed) StartCoroutine(OpenExit());
        }
        else if (!escapeOpen) { hold = Mathf.Max(0, hold - dt * 1.5f); holdText.text = hold > 0.1f ? "Mecanismo interrumpido: " + Mathf.CeilToInt(hold / holdNeed * 100) + "%" : ""; }
    }
    int dbgKind = -1;
    bool HasThreat() { foreach (var e in HEnemy.All) if (e.Threat) return true; return false; }

    IEnumerator OpenExit()
    {
        escapeOpen = true; holdText.text = ""; objective.text = "¡Las puertas del quirófano se abren! Corre."; AudioManager.I.Sfx("boost", 1f); AudioManager.I.Sfx("crumble", 0.6f);
        foreach (var c in exitL.GetComponentsInChildren<Collider>()) c.enabled = false; foreach (var c in exitR.GetComponentsInChildren<Collider>()) c.enabled = false;
        yield return U.Tween(1.6f, k => { exitL.localPosition = new Vector3(-1.45f * k, 0, 0); exitR.localPosition = new Vector3(1.45f * k, 0, 0); });
        NarrativeManager.I.SayAsync(Who.Ari, "¡Ahora!", 1.5f);
    }
    public void OnExit()
    {
        if (!escapeOpen || finished) return; finished = true; Player.control = false; ari.pose = Pose.Celebrate; AudioManager.I.Sfx("done", 1f); AudioManager.I.SetTension(0);
        foreach (var e in new List<HEnemy>(HEnemy.All)) Destroy(e.gameObject);
        StartCoroutine(Finish());
    }
    IEnumerator Finish() { yield return NarrativeManager.I.Say(Who.Ari, "Salí. Las heridas siguen ahí... pero ya no me persiguen.", 3.6f); GameController.I.CompleteChapter(); }

    IEnumerator EcoAppears(int i)
    {
        string[] lines = { "Mírate: vestida de enfermera, pidiendo ser curada.", "¿Cuánto tiempo más vas a correr de pasillo en pasillo?", "Casi llegas. Y yo seguiré aquí cuando salgas." };
        int idx = Mathf.Min(solution.IndexOf(Tile(Player.transform.position)) + 8, solution.Count - 1); var eco = Humanoid.CreateEco(transform, 1.28f); eco.transform.position = Center(solution[Mathf.Max(0, idx)]);
        eco.transform.rotation = Quaternion.LookRotation(Player.transform.position - eco.transform.position); yield return eco.GlitchIn(0.6f); AudioManager.I.Sfx("heart", 0.8f);
        NarrativeManager.I.SayAsync(Who.Eco, lines[i], 3.4f); float t = 0;
        while (t < 4f && Vector3.Distance(Player.transform.position, eco.transform.position) > 6f) { t += Time.deltaTime; eco.transform.rotation = Quaternion.LookRotation(Player.transform.position - eco.transform.position); yield return null; }
        yield return eco.GlitchOut(0.5f); Destroy(eco.gameObject);
    }

    public void OnCaught(HEnemy e) { StartCoroutine(CaughtRoutine(e)); }
    IEnumerator CaughtRoutine(HEnemy e)
    {
        Player.control = false; ari.pose = Pose.Hurt; AudioManager.I.Sfx("hit", 1f); UIManager.I.Damage();   // sin vidas: el recuerdo te alcanza, la imagen y la música se saturan y vuelves al inicio
        yield return UIManager.I.Fade(1, 0.5f); foreach (var en in new List<HEnemy>(HEnemy.All)) Destroy(en.gameObject);
        Player.Teleport(respawn, Player.yaw); invuln = 5f; hold = 0; ari.pose = Pose.Idle; yield return U.Wait(0.4f); yield return UIManager.I.Fade(0, 0.6f); Player.control = true;
        StartCoroutine(InitialGhosts(4, 6f)); NarrativeManager.I.SayAsync(Who.Eco, "Otra vez al principio del pasillo, Arivelle.", 2.6f);
    }
}

public class ExitTrigger : MonoBehaviour { public HospitalScene h; void OnTriggerEnter(Collider c) { if (c.GetComponentInParent<PlayerController>() != null) h.OnExit(); } }
