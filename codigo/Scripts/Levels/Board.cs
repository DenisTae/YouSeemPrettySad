using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MPBillboard : MonoBehaviour
{
    public Quaternion extra = Quaternion.identity; public float bob = 0.25f, speed = 3f; Vector3 p0; Camera c; float ph;
    void Start() { p0 = transform.position; ph = Random.value * 6.28f; }
    void LateUpdate()
    {
        if (c == null) c = Camera.main; if (c == null) return;
        transform.position = p0 + Vector3.up * Mathf.Sin(Time.time * speed + ph) * bob; transform.rotation = Quaternion.LookRotation(transform.position - c.transform.position) * extra;
    }
}

/// <summary>
/// Nivel 1 — LESS: tablero estilo Mario Party sobre islas flotantes. 70 casillas, bifurcaciones, portales y rompecabezas.
/// Arivelle y El Eco tiran por turnos; gana quien llegue primero a la salida. El Eco llega primero = derrota.
/// </summary>
public class DiceBoardManager : MonoBehaviour
{
    GameObject world; Camera cam; Humanoid ari, eco; Tile aT, eT; readonly List<Tile> aHist = new List<Tile>(), eHist = new List<Tile>();
    int turn, bonus, puzzleCount; bool playerTurn, overview, rollAgain; Vector3 look, camFwd; float shakeAmt, camDist = 15f; Tile chosen;
    Text tTurn, tPlayer, tEco, tDice, tTile, tSteps, tHint; Image barA, barE; static readonly Vector4 RA = new Vector4(0.02f, 0.825f, 0.3f, 0.838f), RE = new Vector4(0.02f, 0.755f, 0.3f, 0.768f);
    Dice playerDice, ecoDice; Vector3 ariScale, ecoScale; int startDist;

    Vector3 Stand(Tile t, bool player) { return t.pos + Vector3.up * 0.28f + Vector3.right * (player ? -0.6f : 0.6f); }

    void Start()
    {
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        BuildWorld(); BuildHud();
        AudioManager.I.PlayMusic("l1_less", 0.75f, 1.5f); AudioManager.I.SetTension(0.1f);
        StartCoroutine(Run());
    }
    void ApplyLook() { U.Ambient(new Color(0.78f, 0.62f, 0.86f), Pal.H("#E9B6E8"), 0.005f); }

    void BuildWorld()
    {
        MPMap.Build(); world = new GameObject("BoardWorld"); var T = world.transform; startDist = MPMap.Start.dist;
        camFwd = new Vector3(Mathf.Sin(18f * Mathf.Deg2Rad), 0, Mathf.Cos(18f * Mathf.Deg2Rad));
        cam = U.MakeCamera(Pal.H("#E9B6E8"), 55, 700); Fx.Setup(cam, 1.1f, 0.28f); ApplyLook();
        MPWorld.Build(T, MPMap.Tiles);
        var sun = new GameObject("sol").AddComponent<Light>(); sun.transform.SetParent(T, false); sun.type = LightType.Directional; sun.color = Pal.H("#FFE6F4"); sun.intensity = 1.35f; sun.transform.rotation = Quaternion.Euler(55, -25, 0); sun.shadows = LightShadows.None;
        aT = MPMap.Start; eT = MPMap.Start; aHist.Add(aT); eHist.Add(eT);
        ari = Humanoid.CreateArivelle(T, Outfit.Hoodie, 2.1f); ari.transform.position = Stand(aT, true); ari.transform.rotation = Quaternion.Euler(0, 55, 0); ariScale = ari.transform.localScale;
        eco = Humanoid.CreateEco(T, 2.4f); eco.transform.position = Stand(eT, false); eco.transform.rotation = Quaternion.Euler(0, 55, 0); ecoScale = eco.transform.localScale;
        playerDice = new Dice(cam.transform, Pal.H("#F7A8C8"), Color.white, true); ecoDice = new Dice(cam.transform, Pal.H("#FFF4F8"), Pal.H("#F08CB4"), false);
        overview = true; look = MPMap.Center; cam.transform.position = look - camFwd * 38f + Vector3.up * 92f; cam.transform.LookAt(look);
    }

    // ───────── Dado de corazones ─────────
    class Dice
    {
        public Transform root; Transform body; Vector3[] normals = { Vector3.up, Vector3.forward, Vector3.right, Vector3.left, Vector3.back, Vector3.down };   // caras 1..6 (opuestas suman 7)
        public Collider col;
        public Dice(Transform cam, Color c, Color pip, bool player)
        {
            root = new GameObject(player ? "Dice" : "EcoDice").transform; root.SetParent(cam, false); root.localPosition = new Vector3(0, -0.4f, 6.5f); root.localScale = Vector3.one * 0.62f; body = new GameObject("body").transform; body.SetParent(root, false);
            var core = YSPSSoft.Make(body, Vector3.zero, Vector3.one * 1.8f, Pal.Lit(c, 0.8f), 0.26f, 0.03f, 0f, true, "dado"); col = core.GetComponent<Collider>();
            var pm = Pal.Sprite(MPTex.HeartSprite(), pip);
            float[][] pat = { new[] { 0f, 0f }, new[] { -1f, 1f, 1f, -1f }, new[] { -1f, 1f, 0f, 0f, 1f, -1f }, new[] { -1f, -1f, 1f, 1f, -1f, 1f, 1f, -1f }, new[] { -1f, -1f, 1f, 1f, -1f, 1f, 1f, -1f, 0f, 0f }, new[] { -1f, -1f, -1f, 0f, -1f, 1f, 1f, -1f, 1f, 0f, 1f, 1f } };
            for (int i = 0; i < 6; i++)
            {
                var n = normals[i]; Vector3 up = Mathf.Abs(n.y) > 0.9f ? Vector3.forward : Vector3.up; Vector3 u = Vector3.Cross(up, n).normalized, v = Vector3.Cross(n, u);
                for (int k = 0; k + 1 < pat[i].Length; k += 2)
                { var q = U.Quad(body, n * 0.915f + u * pat[i][k] * 0.46f + v * pat[i][k + 1] * 0.46f, new Vector2(0.46f, 0.46f), pm, Quaternion.LookRotation(-n, up)); }
            }
            root.gameObject.SetActive(false);
        }
        public Quaternion FaceRot(int v) { return Quaternion.Euler(-20, 24, 0) * Quaternion.FromToRotation(normals[v - 1], Vector3.back); }
        public void Idle(float t) { root.localPosition = new Vector3(0, -0.4f + Mathf.Sin(t * 2) * 0.15f, 6.5f); body.localRotation = Quaternion.Euler(-20 + Mathf.Sin(t) * 6, 24 + t * 25, 0); }
        public IEnumerator Roll(int result)
        {
            root.gameObject.SetActive(true); Vector3 av = new Vector3(Random.Range(500, 800), Random.Range(500, 800), Random.Range(200, 500)) * (Random.value > 0.5f ? 1 : -1); float t = 0, dur = 1.5f; float y = 4.5f, vy = 0; AudioManager.I.Sfx("dice", 0.9f);
            while (t < dur) { t += Time.deltaTime; vy -= 26 * Time.deltaTime; y += vy * Time.deltaTime; if (y < -0.4f) { y = -0.4f; vy = -vy * 0.55f; } root.localPosition = new Vector3(Mathf.Sin(t * 5) * 0.4f * (1 - t / dur), y, 6.5f); body.Rotate(av * Time.deltaTime * (1 - t / dur * 0.85f), Space.Self); yield return null; }
            var from = body.localRotation; var to = FaceRot(result); float k = 0; while (k < 0.4f) { k += Time.deltaTime; body.localRotation = Quaternion.Slerp(from, to, U.Ease(k / 0.4f)); root.localPosition = Vector3.Lerp(root.localPosition, new Vector3(0, -0.4f, 6.5f), 0.2f); yield return null; }
            body.localRotation = to; root.localPosition = new Vector3(0, -0.4f, 6.5f); root.localScale = Vector3.one * 0.62f;
        }
        public void Hide() { root.gameObject.SetActive(false); }
        public void Show() { root.gameObject.SetActive(true); }
    }

    // ───────── HUD ─────────
    void BuildHud()
    {
        var hud = UIManager.I.NewHud(); UIManager.I.LivesWidget(hud);
        UIManager.Card(hud, new Vector4(0.012f, 0.74f, 0.325f, 0.9f), "panelJugadores"); UIManager.Card(hud, new Vector4(0.28f, 0.895f, 0.68f, 0.99f), "panelTurno"); UIManager.Card(hud, new Vector4(0.69f, 0.895f, 0.988f, 0.99f), "panelDado");
        tTurn = UIManager.Txt(hud, "", 40, Color.white, TextAnchor.UpperCenter, new Vector4(0.28f, 0.9f, 0.72f, 0.99f));
        tPlayer = UIManager.Txt(hud, "", 28, Pal.Pink, TextAnchor.UpperLeft, new Vector4(0.02f, 0.84f, 0.42f, 0.9f)); barA = UIManager.I.HudBar(hud, RA, Pal.PinkHot);
        tEco = UIManager.Txt(hud, "", 28, Pal.Lav, TextAnchor.UpperLeft, new Vector4(0.02f, 0.77f, 0.42f, 0.825f)); barE = UIManager.I.HudBar(hud, RE, Pal.Lav);
        tDice = UIManager.Txt(hud, "", 40, Color.white, TextAnchor.UpperRight, new Vector4(0.7f, 0.9f, 0.98f, 0.99f));
        tTile = UIManager.Txt(hud, "", 30, Pal.Cream, TextAnchor.UpperRight, new Vector4(0.5f, 0.83f, 0.98f, 0.9f));
        tSteps = UIManager.Txt(hud, "", 130, Color.white, TextAnchor.MiddleCenter, new Vector4(0.4f, 0.5f, 0.6f, 0.78f));
        tHint = UIManager.Txt(hud, "", 30, Pal.Cream, TextAnchor.LowerCenter, new Vector4(0.12f, 0.02f, 0.82f, 0.12f));
        UIManager.Btn(hud, "Mapa (V)", new Vector4(0.85f, 0.02f, 0.98f, 0.1f), () => { overview = !overview; }, 24);
        Refresh();
    }
    void Refresh()
    {
        if (tPlayer == null) return;
        tPlayer.text = "Arivelle · a " + aT.dist + " casillas de la salida"; tEco.text = "El Eco · a " + eT.dist + " casillas de la salida";
        UIManager.SetBar(barA, RA, 1f - aT.dist / (float)startDist); UIManager.SetBar(barE, RE, 1f - eT.dist / (float)startDist);
        tTurn.text = "TURNO " + Mathf.Max(1, turn) + " · " + (playerTurn ? "ARIVELLE" : "EL ECO"); tTurn.color = playerTurn ? Pal.Pink : Pal.Lav;
    }
    static string TileName(TT t)
    {
        switch (t)
        {
            case TT.Heart: return "Casilla segura (+1 corazón si te falta)"; case TT.Star: return "Estrella: avanzas 2 casillas"; case TT.Broken: return "Corazón roto: pierdes una vida";
            case TT.Memory: return "Recuerdo: arma el rompecabezas"; case TT.Portal: return "Portal: ¡atajo!"; case TT.PortalOut: return "Salida del portal"; case TT.Eco: return "Sombra del Eco: retrocedes 3";
            case TT.Dice: return "Dado extra: vuelves a tirar"; case TT.Used: return "Recuerdo ya reconstruido"; case TT.Goal: return "¡La salida!"; default: return "Inicio";
        }
    }

    // ───────── Cámara ─────────
    int forceRoll; bool goalCam;
    void Update()
    {
        if (Inp.Pressed(K.V) && Time.timeScale > 0) overview = !overview;
#if UNITY_EDITOR && ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && playerTurn)
        {
            if (kb.gKey.wasPressedThisFrame) goalCam = !goalCam; if (kb.f9Key.wasPressedThisFrame) Warp(TT.Memory); if (kb.f10Key.wasPressedThisFrame) Warp(TT.Portal); if (kb.f11Key.wasPressedThisFrame) Warp(TT.Goal); if (kb.backquoteKey.wasPressedThisFrame) Warp(TT.Broken);
        }
#endif
    }
    void Warp(TT target)   // solo editor: coloca a Arivelle justo antes de la casilla indicada y fuerza un 1
    {
        foreach (var t in MPMap.Tiles) if (t.next.Count == 1 && t.next[0].type == target && t != aT) { aT = t; aHist.Add(t); ari.transform.position = Stand(t, true); forceRoll = 1; Refresh(); return; }
    }
    bool lastOv, diceHid;
    void LateUpdate()
    {
        if (overview != lastOv) { lastOv = overview; if (overview) { if (playerDice != null && playerDice.root != null && playerDice.root.gameObject.activeSelf) { playerDice.Hide(); diceHid = true; } } else if (diceHid && playerDice != null) { playerDice.Show(); diceHid = false; } }   // el dado no tapa el mapa
        if (cam == null || !cam.gameObject.activeInHierarchy || ari == null || eco == null) return;
        Vector3 tgt, want;
        if (goalCam) { tgt = MPMap.Goal.pos + new Vector3(2.5f, 9f, 3.5f); want = tgt + new Vector3(0, 2f, -26f); }
        else if (overview) { tgt = MPMap.Center; want = tgt - camFwd * 38f + Vector3.up * 92f; }
        else { Vector3 f = (playerTurn ? ari : eco).transform.position + Vector3.up * 1.2f; float cd = camDist; if (Vector3.Distance(f, MPMap.Goal.pos) < 16f) { cd = 28f; f += Vector3.up * 4.5f; } tgt = f; want = tgt - camFwd * cd * 0.85f + Vector3.up * cd * 0.8f; }
        float k = 1f - Mathf.Exp(-Time.deltaTime * 3f); look = Vector3.Lerp(look, tgt, k);
        cam.transform.position = Vector3.Lerp(cam.transform.position, want, 1f - Mathf.Exp(-Time.deltaTime * 2.4f)) + Random.insideUnitSphere * shakeAmt * U.Shake;
        cam.transform.rotation = Quaternion.LookRotation(look - cam.transform.position);
    }
    IEnumerator Shake(float d) { shakeAmt = 0.35f; yield return U.Wait(d); shakeAmt = 0; }
    bool HitCol(Collider c) { if (c == null) return false; var ray = cam.ScreenPointToRay(Inp.MousePos); return Physics.Raycast(ray, out var h, 400f) && h.collider == c; }

    // ───────── Flujo del nivel ─────────
    IEnumerator Run()
    {
        var N = NarrativeManager.I; GameController.I.CanPause = true;
        yield return UIManager.I.TitleCard("NIVEL 1 · LESS", "El tablero de los recuerdos", 3.2f);
        overview = false; yield return U.Wait(1.0f);
        yield return N.Say(Who.Eco, "Juguemos, Arivelle. Llega a la salida antes que yo... o te quedas aquí.", 3.8f);
        UIManager.I.Hint("Haz clic en el dado para tirar. En las bifurcaciones eliges camino (← → y ENTER). V = ver el mapa completo.", 9f);
        while (true)
        {
            turn++;
            yield return PlayerTurn(); if (GameController.I.Defeated) yield break;
            if (aT.type == TT.Goal) { yield return Win(); yield break; }
            yield return EcoTurn(); if (GameController.I.Defeated) yield break;
            if (eT.type == TT.Goal) { yield return Lost(); yield break; }
        }
    }

    IEnumerator PlayerTurn()
    {
        playerTurn = true; Refresh(); int guard = 0;
        do
        {
            rollAgain = false; tDice.text = ""; playerDice.Show(); playerDice.col.enabled = true; float it = 0; tHint.text = "Haz clic en el dado (o pulsa ESPACIO) para tirar";
            while (true) { it += Time.deltaTime; playerDice.Idle(it); if (Time.timeScale > 0 && ((Inp.Click && HitCol(playerDice.col)) || Inp.Pressed(K.Space) || Inp.Pressed(K.Enter))) break; yield return null; }
            tHint.text = ""; int roll = forceRoll > 0 ? forceRoll : Random.Range(1, 7); forceRoll = 0; ari.pose = Pose.Dice; yield return playerDice.Roll(roll);
            int total = roll + bonus; tDice.text = bonus > 0 ? "Dado: " + roll + " +" + bonus : "Dado: " + roll; bonus = 0;
            yield return U.Wait(0.7f); playerDice.Hide(); ari.pose = Pose.Idle;
            yield return MoveAlong(true, total); if (GameController.I.Defeated) yield break;
            yield return ResolvePlayer(0); if (GameController.I.Defeated) yield break;
            if (aT.type == TT.Goal) yield break;
        } while (rollAgain && guard++ < 3);
        tTile.text = "";
    }

    IEnumerator EcoTurn()
    {
        playerTurn = false; Refresh(); tTile.text = ""; tDice.text = ""; yield return U.Wait(0.6f);
        if (Random.value < 0.3f) yield return NarrativeManager.I.Say(Who.Eco, NarrativeManager.EcoTaunts[Random.Range(0, 4)], 2.6f);
        int er = Random.Range(1, 6); eco.pose = Pose.Dice; ecoDice.Show(); yield return ecoDice.Roll(er); tDice.text = "Dado del Eco: " + er; yield return U.Wait(0.7f); ecoDice.Hide(); eco.pose = Pose.Idle;
        yield return MoveAlong(false, er);
        if (eT.type == TT.Portal && eT.link != null) yield return Teleport(false, eT);
        if (eT == aT && eT.type != TT.Goal && eT.type != TT.Start)
        {
            eco.pose = Pose.Lunge; AudioManager.I.Sfx("hit", 0.9f); StartCoroutine(Shake(0.5f)); tHint.text = "¡El Eco te alcanzó! Pierdes una vida";
            bool alive = GameController.I.LoseLife("El Eco te alcanzó en el tablero."); yield return U.Wait(0.8f); eco.pose = Pose.Idle; tHint.text = ""; if (!alive) yield break;
            yield return Retreat(false, 2);
        }
        Refresh();
    }

    // ───────── Movimiento ─────────
    IEnumerator Hop(Humanoid h, Vector3 to, float dur = 0.38f)
    {
        Vector3 from = h.transform.position; Vector3 dir = to - from; dir.y = 0; if (dir.sqrMagnitude > 0.01f) h.transform.rotation = Quaternion.LookRotation(dir);
        h.pose = Pose.Jump; float t = 0; AudioManager.I.Sfx("jump", 0.3f, 0.8f);
        while (t < dur) { t += Time.deltaTime; float k = t / dur; h.transform.position = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.3f; yield return null; }
        h.transform.position = to; h.pose = Pose.Land; AudioManager.I.Sfx("land", 0.5f); yield return U.Wait(0.1f); h.pose = Pose.Idle;
    }
    IEnumerator MoveAlong(bool player, int steps)
    {
        var h = player ? ari : eco;
        while (steps > 0)
        {
            var cur = player ? aT : eT; if (cur.next.Count == 0) break; Tile nxt = cur.next[0];
            if (cur.next.Count > 1) { if (player) { yield return Choose(cur, steps); nxt = chosen; } else nxt = EcoPick(cur); }
            tSteps.text = steps.ToString(); yield return Hop(h, Stand(nxt, player));
            if (player) { aT = nxt; aHist.Add(nxt); } else { eT = nxt; eHist.Add(nxt); }
            steps--; Refresh(); if (nxt.type == TT.Goal) break;
        }
        tSteps.text = "";
    }
    Tile EcoPick(Tile cur)
    {
        Tile best = cur.next[0]; foreach (var n in cur.next) if (n.dist < best.dist) best = n;
        return Random.value < 0.7f ? best : cur.next[Random.Range(0, cur.next.Count)];
    }
    IEnumerator Choose(Tile cur, int steps)
    {
        var opts = new List<Tile>(cur.next); opts.Sort((a, b) => cam.WorldToScreenPoint(a.pos).x.CompareTo(cam.WorldToScreenPoint(b.pos).x));
        var marks = new List<GameObject>(); var mats = new List<Material>(); var labels = new List<TextMesh>();
        foreach (var o in opts)
        {
            var g = new GameObject("flecha"); g.transform.position = o.pos + Vector3.up * 3.6f; var bb = g.AddComponent<MPBillboard>(); bb.extra = Quaternion.Euler(0, 0, 180); bb.bob = 0.3f;
            var m = Pal.Sprite(MPTex.Arrow(), Color.white); var q = U.Quad(g.transform, Vector3.zero, new Vector2(3.4f, 3.4f), m, Quaternion.identity); marks.Add(g); mats.Add(q.GetComponent<Renderer>().sharedMaterial);
            var lab = U.Label(g.transform, "a " + o.dist + " casillas", new Vector3(0, 2.2f, 0), 1.1f, Pal.H("#3E1470")); bb.extra = Quaternion.identity; q.transform.localRotation = Quaternion.Euler(0, 0, 180); labels.Add(lab);
        }
        int sel = 0; tHint.text = "Elige el camino: ← → y ENTER (o haz clic en una casilla). Te quedan " + steps + " pasos.";
        Vector3 mid = Vector3.zero; foreach (var o in opts) mid += o.pos; mid /= opts.Count; float saveDist = camDist; camDist = 21f;
        yield return null;
        while (true)
        {
            if (Inp.Pressed(K.Left) || Inp.Pressed(K.A)) { sel = (sel - 1 + opts.Count) % opts.Count; AudioManager.I.Sfx("click", 0.5f, 1.2f); }
            if (Inp.Pressed(K.Right) || Inp.Pressed(K.D)) { sel = (sel + 1) % opts.Count; AudioManager.I.Sfx("click", 0.5f, 1.2f); }
            bool click = false;
            for (int i = 0; i < opts.Count; i++) if (HitCol(opts[i].col)) { if (sel != i) AudioManager.I.Sfx("click", 0.3f, 1.4f); sel = i; if (Inp.Click) click = true; }
            for (int i = 0; i < opts.Count; i++) { bool on = i == sel; mats[i].color = on ? Pal.H("#FF2E8A") : new Color(0.5f, 0.35f, 0.9f, 0.85f); marks[i].transform.localScale = Vector3.one * (on ? 1.35f : 0.9f); labels[i].color = on ? Pal.H("#3E1470") : Pal.H("#7A5AAE"); }
            if (Time.timeScale > 0 && (click || Inp.Pressed(K.Enter) || Inp.Pressed(K.Space))) break;
            yield return null;
        }
        chosen = opts[sel]; foreach (var g in marks) Destroy(g); camDist = saveDist; tHint.text = ""; AudioManager.I.Sfx("sparkle", 0.4f);
    }

    IEnumerator Teleport(bool player, Tile from)
    {
        var h = player ? ari : eco; var to = from.link; Vector3 s0 = h.transform.localScale; AudioManager.I.Sfx("glitch", 0.7f); StartCoroutine(Fx.Glitch(0.7f)); h.pose = Pose.Jump;
        yield return U.Tween(0.45f, k => h.transform.localScale = s0 * Mathf.Max(0.02f, 1f - k));
        if (player) { aT = to; aHist.Add(to); } else { eT = to; eHist.Add(to); }
        h.transform.position = Stand(to, player); yield return U.Wait(0.5f); AudioManager.I.Sfx("sparkle", 0.6f);
        yield return U.Tween(0.45f, k => h.transform.localScale = s0 * k); h.transform.localScale = s0; h.pose = Pose.Idle; Refresh();
    }
    IEnumerator Retreat(bool player, int n)
    {
        var hist = player ? aHist : eHist; var h = player ? ari : eco;
        for (int i = 0; i < n && hist.Count > 1; i++)
        {
            hist.RemoveAt(hist.Count - 1); var to = hist[hist.Count - 1]; yield return Hop(h, Stand(to, player), 0.3f);
            if (player) aT = to; else eT = to; Refresh();
        }
    }

    // ───────── Casillas ─────────
    IEnumerator ResolvePlayer(int depth)
    {
        var tl = aT; var N = NarrativeManager.I; tTile.text = TileName(tl.type);
        switch (tl.type)
        {
            case TT.Heart:
                AudioManager.I.Sfx("sparkle", 0.5f); ari.pose = Pose.Celebrate;
                if (GameController.I.Lives < GameController.MaxLives) { GameController.I.GainLife(); tHint.text = "+1 corazón"; }
                if (Random.value < 0.4f) yield return N.Say(Who.Narr, NarrativeManager.SafePhrases[Random.Range(0, 3)], 3.2f); else yield return U.Wait(0.9f);
                tHint.text = ""; ari.pose = Pose.Idle; break;
            case TT.Star:
                AudioManager.I.Sfx("done", 0.6f); ari.pose = Pose.Celebrate; tHint.text = "¡Estrella! Avanzas 2 casillas más"; yield return U.Wait(1.0f); ari.pose = Pose.Idle; tHint.text = "";
                yield return MoveAlong(true, 2);
                if (aT.type != TT.Goal && depth < 2 && aT.type != TT.Star) yield return ResolvePlayer(depth + 1);
                break;
            case TT.Broken:
                ari.pose = Pose.Hurt; AudioManager.I.Sfx("glitch", 0.9f); StartCoroutine(Shake(0.6f)); bool alive = GameController.I.LoseLife("Un corazón roto te arrebató la última vida.");
                yield return U.Wait(0.9f); if (alive) { ari.pose = Pose.Idle; if (Random.value < 0.5f) yield return N.Say(Who.Eco, "Cada paso cuesta algo, Arivelle.", 2.6f); } break;
            case TT.Memory:
                yield return PlayPuzzle(puzzleCount++ % 5); SetTileUsed(tl); break;
            case TT.Portal:
                if (tl.link != null) { tHint.text = "¡Un portal! Te lleva más adelante"; yield return Teleport(true, tl); tHint.text = ""; } break;
            case TT.PortalOut:
                AudioManager.I.Sfx("sparkle", 0.5f); yield return U.Wait(0.5f); break;
            case TT.Eco:
                ari.pose = Pose.Hurt; AudioManager.I.Sfx("glitch", 0.8f); tHint.text = "La sombra del Eco te empuja hacia atrás"; yield return U.Wait(0.9f); ari.pose = Pose.Idle; yield return Retreat(true, 3); tHint.text = ""; break;
            case TT.Dice:
                AudioManager.I.Sfx("dice", 0.5f); tHint.text = "¡Dado extra! Vuelves a tirar"; yield return U.Wait(1.0f); tHint.text = ""; rollAgain = true; break;
        }
    }
    void SetTileUsed(Tile t) { MPWorld.SetTileType(t, TT.Used); }

    IEnumerator PlayPuzzle(int idx)
    {
        yield return NarrativeManager.I.Say(Who.Ari, "Un recuerdo... tengo que reconstruirlo.", 2.4f);
        yield return UIManager.I.Fade(1, 0.5f);
        PuzzleRequest.index = idx; PuzzleRequest.additive = true; PuzzleRequest.done = false;
        cam.gameObject.SetActive(false); world.SetActive(false);
        new GameObject("PuzzleRoot").AddComponent<MemoryPuzzleManager>();
        yield return UIManager.I.Fade(0, 0.5f);
        while (!PuzzleRequest.done) yield return null;
        yield return UIManager.I.Fade(1, 0.4f); yield return null;
        world.SetActive(true); cam.gameObject.SetActive(true); ApplyLook(); Fx.Setup(cam, 1.1f, 0.28f); AudioManager.I.SetTension(0.1f); look = ari.transform.position;
        BuildHud(); yield return UIManager.I.Fade(0, 0.6f);
        if (PuzzleRequest.success) { AudioManager.I.Sfx("done", 0.7f); bonus = 2; tHint.text = "Recuerdo reconstruido: +2 en tu próxima tirada"; yield return U.Wait(1.8f); tHint.text = ""; }
        else { ari.pose = Pose.Hurt; GameController.I.LoseLife("El recuerdo se desvaneció y te llevó la última vida."); yield return U.Wait(0.8f); ari.pose = Pose.Idle; }
    }

    // ───────── Final ─────────
    IEnumerator Lost()
    {
        tTurn.text = "EL ECO LLEGÓ PRIMERO"; eco.pose = Pose.Lunge; AudioManager.I.Sfx("hit", 1f); AudioManager.I.SetTension(1f); StartCoroutine(Fx.Glitch(0.8f)); StartCoroutine(Shake(0.8f));
        ari.pose = Pose.Defeat; yield return NarrativeManager.I.Say(Who.Eco, "Te lo dije. Siempre estaré aquí.", 2.4f);
        GameController.I.Defeat("El Eco llegó a la salida antes que tú.");
    }
    IEnumerator Win()
    {
        ari.pose = Pose.Celebrate; AudioManager.I.Sfx("done", 1f); tTile.text = "¡La salida!"; AudioManager.I.SetTension(0); playerTurn = true; Refresh();
        yield return NarrativeManager.I.Say(Who.Ari, "Llegué. Dejar atrás... también es avanzar.", 3.4f);
        Vector3 p0 = ari.transform.position, s0 = ari.transform.localScale; ari.pose = Pose.Walk; ari.speed = 0.7f; AudioManager.I.Sfx("sparkle", 0.8f);   // camina tranquila hacia la luz, sin saltos
        Vector3 fwd = ari.transform.forward; fwd.y = 0; Vector3 p1 = p0 + fwd.normalized * 3.2f;
        yield return U.Tween(2.2f, k => { ari.transform.position = Vector3.Lerp(p0, p1, k); ari.transform.localScale = s0 * Mathf.Max(0.05f, 1f - k * k * 0.95f); });
        StartCoroutine(Fx.Glitch(0.6f)); yield return NarrativeManager.I.Say(Who.Eco, "Esto no ha terminado.", 2f);
        GameController.I.CompleteChapter();
    }
}
