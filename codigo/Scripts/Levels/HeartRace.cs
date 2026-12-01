using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ═══════════════════════════════════════════════════════════════════════════
//  NIVEL 4 · CIGARETTE SMOKE — gestor de carrera
//  Solo Arivelle contra el reloj: 5 llaves antes de que se acabe el tiempo (si no, pierde).
//  Obstáculos: cigarros, relojes de arena, encendedores. A los 30 s el corazón de piedra se parte
//  y la pista empieza a romperse tramo a tramo (los tramos vuelven a crecer).
// ═══════════════════════════════════════════════════════════════════════════
public class RaceManager : MonoBehaviour
{
    const float TimeLimit = 150f, DecayAt = 30f, KeyBonus = 6f;
    HeartTrack track; HRSpline sp; VehicleController car; Humanoid ari; Transform carRoot, world; Camera cam;
    Text timerT, keysT, speedT, ctrlT, immT; GameObject aura; float immuneT; Material ledBroken, ledDead; float wobbleT = 6f; HROverlay ov; float shake, flickerAt = 16f; Vector3[] platKey = new Vector3[2]; Light[] carLamps; Image[] keyIcons = new Image[5]; Light[] pool = new Light[6]; Light moonL; CurlyLabel bannerL, objL, warnL;
    float elapsed, penalty, collapseT = 3f, lampT, flick, bannerT, bannerMax = 1f, breakWarnUntil; bool started, ended, lowSaid, low2Said; int keys, idx, stage; Vector3 camPos;
    readonly List<HeartTrack.Chunk> broken = new List<HeartTrack.Chunk>(); readonly System.Random rnd = new System.Random(4);
    static readonly string[] NW = { "cero", "una", "dos", "tres", "cuatro", "cinco" };
    float RemainingNow() { return TimeLimit - elapsed - penalty; }

    void Start()
    {
        Application.runInBackground = true;
        U.Ambient(new Color(0.26f, 0.17f, 0.4f), Pal.H("#3A1658"), 0.0027f); QualitySettings.shadowDistance = 150f;
        cam = U.MakeCamera(Pal.H("#2A0F45"), 64, 3200); Fx.Setup(cam, 1.5f, 0.42f, Pal.H("#F6E8FF"), -3);
        world = new GameObject("RaceWorld").transform; track = new HeartTrack(world); sp = track.sp;
        moonL = new GameObject("luz de luna").AddComponent<Light>(); moonL.type = LightType.Directional; moonL.color = Pal.H("#B9A8FF"); moonL.intensity = 1.1f; moonL.shadows = LightShadows.Soft; moonL.shadowStrength = 0.8f; moonL.transform.rotation = Quaternion.LookRotation(-track.moonDir);
        for (int i = 0; i < pool.Length; i++) { pool[i] = U.Lamp(world, sp.P[0], Pal.H("#FF8CCB"), 3.2f, 30f); pool[i].shadows = LightShadows.None; }
        idx = sp.Wrap(-2);   // el auto espera quieto justo antes de la línea de salida
        ledBroken = Pal.Textured(HRTex2.HeartLedBroken(false), 0.3f, null, 1.2f); ledDead = Pal.Textured(HRTex2.HeartLedBroken(true), 0.3f);
        carRoot = HRCar.Roadster(world); car = carRoot.gameObject.AddComponent<VehicleController>(); car.Init(carRoot);
        YSPSBeatLights.Rig(carRoot, YSPSBeatLights.Party, 4, 6f, 3f, 5f, 18f, 45f);   // luces de colores al ritmo
        Vector3 sp0 = sp.P[idx] + sp.R[idx] * -3.5f + Vector3.up * 0.9f; float yaw0 = Mathf.Atan2(sp.F[idx].x, sp.F[idx].z) * Mathf.Rad2Deg; car.SetState(sp0, yaw0, 0f);
        ari = Humanoid.CreateArivelle(carRoot, Outfit.Gothic, 0.7f); ari.transform.localPosition = new Vector3(0, 0.66f, -0.22f); ari.pose = Pose.Drive; car.driver = ari;
        platKey[0] = track.keyPos[1]; platKey[1] = track.keyPos[4];
        float[] ks = { 0.12f, 0.30f, 0.50f, 0.70f, 0.88f }, kl = { 4f, -4f, 3.2f, -4f, 4f };   // las cinco llaves van TODAS sobre la pista principal
        for (int i = 0; i < 5; i++) track.keyPos[i] = track.At(ks[i] * sp.L, kl[i], 1.9f);
        HRDetail.Build(world, track, sp); carLamps = carRoot.GetComponentsInChildren<Light>();
        ov = HROverlay.Create(); ScreenGrade.Create(transform, 0.25f, false);
        PlaceItems(); BuildParticles(carRoot); BuildHud();
        aura = U.Sph(carRoot, new Vector3(0, 1.0f, 0), 2.9f, Pal.Glass(new Color(0.65f, 0.78f, 1f, 0.22f)), false); aura.SetActive(false);
        AudioManager.I.PlayMusic("l4_cigarette_smoke", 0.5f, 1.2f); AudioManager.I.SetMusicScale(0.55f); AudioManager.I.SetTension(0.2f);
        camPos = car.transform.position + new Vector3(-6, 2.6f, -6); StartCoroutine(Intro());
    }

    // ───────── Llaves, obstáculos, corazones de vida y turbos ─────────
    void PlaceItems()
    {
        for (int i = 0; i < 5; i++) HRProps.Key(world, track.keyPos[i], this, i);
        foreach (float q in new[] { 0.14f, 0.36f, 0.58f, 0.80f }) HRStarPickup.Make(world, track.At(q * sp.L, q > 0.5f ? -2.2f : 2.2f, 1.6f), this);
        HRProps.HeartPickup(world, track.At(0.22f * sp.L, 0f, 1.7f), this); HRProps.HeartPickup(world, track.At(0.66f * sp.L, 0f, 1.7f), this);
        var padS = new List<float>(); for (int k = 0; k < 6; k++)
        {
            float s = k * sp.L / 6f + sp.L / 12f; padS.Add(s); sp.At(s, out var p, out var f, out var r); var g = U.Box(world, p + r * (k % 2 == 0 ? 4.5f : -4.5f) + Vector3.up * 0.1f, new Vector3(4.5f, 0.06f, 7f), Pal.Glow(Pal.H("#7FE3FF"), 1.8f), false);
            g.transform.rotation = Quaternion.LookRotation(f, Vector3.up); var bc = g.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(1, 30, 1); g.AddComponent<BoostPad>();
        }
        float L = sp.L, sl = sp.idxLeft * sp.step, sr = sp.idxRight * sp.step, kc = sp.idxCusp * sp.step; float[] keyS = { 0.12f * L, 0.30f * L, 0.50f * L, 0.70f * L, 0.88f * L };
        float s0 = 55f; var rn = new System.Random(77);
        while (s0 < L - 45f)
        {
            bool skip = (rn.NextDouble() < 0.3) || Mathf.Abs(s0 - sl) < 44f || Mathf.Abs(s0 - sr) < 44f;
            foreach (var k in keyS) if (Mathf.Abs(s0 - k) < 28f) skip = true;
            foreach (var pS in padS) if (Mathf.Abs(s0 - pS) < 12f) skip = true;
            if (!skip)
            {
                double q = rn.NextDouble(); int side = rn.NextDouble() < 0.5 ? -1 : 1;
                if (q < 0.42) Place(0, s0, side * (3.4f + (float)rn.NextDouble() * 0.8f), side * (60f + (float)rn.NextDouble() * 25f));
                else if (q < 0.78) Place(1, s0, side * (2.2f + (float)rn.NextDouble() * 3.4f), (float)rn.NextDouble() * 360f);
                else Place(2, s0, side * (2.4f + (float)rn.NextDouble() * 3.2f), (float)(rn.NextDouble() - 0.5) * 30f);
                if (rn.NextDouble() < 0.06) Place(rn.NextDouble() < 0.5 ? 0 : 1, s0 + 9f, -side * (3.2f + (float)rn.NextDouble() * 2f), -side * 70f);   // par de obstáculos en zigzag
            }
            s0 += 30f + (float)rn.NextDouble() * 14f;
        }
        // las plataformas laterales ya no guardan llaves: solo una recompensa de vida y una estrella
        foreach (var pk in platKey) HRProps.HeartPickup(world, pk, this);
    }
    void Place(int kind, float s, float lat, float ang)
    {
        sp.At(s, out var p, out var f, out var r); Vector3 pos = p + r * lat + Vector3.up * 0.02f; Quaternion rot = Quaternion.LookRotation(new Vector3(f.x, 0, f.z).normalized, Vector3.up) * Quaternion.Euler(0, ang, 0);
        if (kind == 0) HRProps.Cigarette(world, pos, rot, this); else if (kind == 1) HRProps.Hourglass(world, pos, rot, this); else HRProps.Lighter(world, pos, rot, this);
    }
    void BuildParticles(Transform vis)
    {
        var g = new GameObject("Humo y brasas"); g.transform.SetParent(vis, false); g.transform.localPosition = new Vector3(0, 6, 20); var ps = g.AddComponent<ParticleSystem>(); var main = ps.main; main.startSize = 0.28f; main.startLifetime = 6f; main.startSpeed = 0.5f; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 220; main.startColor = new Color(1f, 0.6f, 0.85f, 0.85f);
        var em = ps.emission; em.rateOverTime = 36; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(70, 22, 110); ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Pal.Sprite(Tex.SoftDot());
        var g2 = new GameObject("Neblina"); g2.transform.SetParent(vis, false); g2.transform.localPosition = new Vector3(0, 3, 22); var p2 = g2.AddComponent<ParticleSystem>(); var m2 = p2.main; m2.startSize = 22f; m2.startLifetime = 8f; m2.startSpeed = 0.5f; m2.simulationSpace = ParticleSystemSimulationSpace.World; m2.maxParticles = 90; m2.startColor = new Color(0.62f, 0.38f, 0.82f, 0.07f);
        var e2 = p2.emission; e2.rateOverTime = 12; var s2 = p2.shape; s2.shapeType = ParticleSystemShapeType.Box; s2.scale = new Vector3(70, 6, 110); p2.GetComponent<ParticleSystemRenderer>().sharedMaterial = Pal.Sprite(Tex.SoftDot());
    }

    // ───────── HUD ─────────
    void BuildHud()
    {
        var hud = UIManager.I.NewHud(); UIManager.I.LivesWidget(hud); var pb = new Color(0.1f, 0.03f, 0.16f, 0.55f);
        UIManager.Card(hud, new Vector4(0.4f, 0.865f, 0.6f, 0.995f), "pTimer"); UIManager.Card(hud, new Vector4(0.655f, 0.835f, 0.988f, 0.995f), "pKeys");
        timerT = UIManager.Txt(hud, "1:50", 78, Color.white, TextAnchor.MiddleCenter, new Vector4(0.4f, 0.87f, 0.6f, 0.99f));
        keysT = UIManager.Txt(hud, "LLAVES 0/5", 38, Pal.Pink, TextAnchor.MiddleRight, new Vector4(0.66f, 0.91f, 0.975f, 0.99f));
        for (int i = 0; i < 5; i++) { var im = UIManager.Img(hud, new Color(0.3f, 0.2f, 0.35f, 0.75f), new Vector4(0.78f + i * 0.04f, 0.845f, 0.815f + i * 0.04f, 0.905f), "k" + i); im.sprite = UIManager.I.keySprite; im.preserveAspect = true; keyIcons[i] = im; }
        objL = CurlyLabel.Create(hud, new Vector4(0.12f, 0.775f, 0.88f, 0.86f), 46f, Pal.LavSoft); objL.Set("Las cinco llaves están sobre la pista");
        bannerL = CurlyLabel.Create(hud, new Vector4(0.04f, 0.58f, 0.96f, 0.76f), 112f, Pal.H("#FFD0EA"));
        warnL = CurlyLabel.Create(hud, new Vector4(0.1f, 0.2f, 0.9f, 0.3f), 78f, Pal.H("#FF4F8F"));
        speedT = UIManager.Txt(hud, "0 km/h", 40, Color.white, TextAnchor.LowerRight, new Vector4(0.7f, 0.03f, 0.98f, 0.1f));
        immT = UIManager.Txt(hud, "", 38, Pal.H("#BFD2FF"), TextAnchor.MiddleLeft, new Vector4(0.03f, 0.64f, 0.34f, 0.71f));
        ctrlT = UIManager.Txt(hud, "W / ↑ acelerar   S / ↓ frenar   A D / ← → girar   Espacio derrapar", 26, Pal.LavSoft, TextAnchor.LowerLeft, new Vector4(0.02f, 0.03f, 0.62f, 0.09f));
    }
    void Banner(string s, float sec = 2.6f, Color? c = null) { bannerL.Set(s); bannerL.SetColor(c ?? Pal.H("#FFD0EA")); bannerT = sec; bannerMax = sec; }
    void UpdateHud()
    {
        float rem = Mathf.Max(0f, RemainingNow()); timerT.text = Mathf.FloorToInt(rem / 60) + ":" + Mathf.FloorToInt(rem % 60).ToString("00"); timerT.color = rem < 20 && Mathf.FloorToInt(Time.time * 3) % 2 == 0 ? Pal.H("#FF3A7A") : Color.white;
        speedT.text = Mathf.RoundToInt(car.Speed * 3.6f) + " km/h"; if (started && ctrlT != null && elapsed > 25f) { Destroy(ctrlT.gameObject); ctrlT = null; }
        if (bannerT > 0)
        {
            bannerT -= Time.deltaTime; float a = Mathf.Clamp01(Mathf.Min(bannerT / 0.5f, (bannerMax - bannerT) / 0.12f)); var c = bannerL.color; c.a = a; bannerL.SetColor(c);
            bannerL.transform.localScale = Vector3.one * (1f + 0.1f * (1f - Mathf.Clamp01((bannerMax - bannerT) / 0.25f))); if (bannerT <= 0) bannerL.Set("");
        }
        if (stage >= 1)
        {
            float mind = 1e9f; foreach (var ch in broken) mind = Mathf.Min(mind, Vector3.Distance(ch.home, car.transform.position)); bool blink = Mathf.FloorToInt(Time.time * 3) % 2 == 0;
            warnL.Set(Time.time < breakWarnUntil ? (blink ? "¡El corazón se rompe!" : "") : (mind < 90f && blink ? "¡Pista rota cerca!" : ""));
        }
    }

    // ───────── Cinemática de inicio y cuenta regresiva ─────────
    IEnumerator Intro()
    {
        yield return UIManager.I.TitleCard("NIVEL 4 · CIGARETTE SMOKE", "Recoge 5 llaves · cada llave suma " + (int)KeyBonus + " s · " + (int)(TimeLimit / 60) + ":" + ((int)TimeLimit % 60).ToString("00"), 2.8f);
        ari.transform.localPosition = new Vector3(-2.2f, 0, 0.2f); ari.transform.localRotation = Quaternion.Euler(0, 90, 0); ari.pose = Pose.Walk; Vector3 a = ari.transform.localPosition, b = new Vector3(-0.95f, 0, 0.2f);
        float t = 0; while (t < 1.0f) { t += Time.deltaTime; ari.transform.localPosition = Vector3.Lerp(a, b, t / 1.0f); yield return null; }
        ari.pose = Pose.Sit; AudioManager.I.Sfx("door", 0.8f); t = 0; Vector3 seat = new Vector3(0, 0.38f, 0.0f);
        while (t < 0.8f) { t += Time.deltaTime; ari.transform.localPosition = Vector3.Lerp(b, seat, U.Ease(t / 0.8f)) + Vector3.up * Mathf.Sin(t / 0.8f * Mathf.PI) * 0.25f; ari.transform.localRotation = Quaternion.Slerp(Quaternion.Euler(0, 90, 0), Quaternion.identity, t / 0.8f); yield return null; }
        ari.pose = Pose.Drive; ari.transform.localPosition = new Vector3(0, 0.66f, -0.22f); ari.transform.localRotation = Quaternion.identity; yield return U.Wait(0.3f);
        var big = UIManager.Txt(UIManager.I.hudRoot, "", 220, Pal.Pink, TextAnchor.MiddleCenter, new Vector4(0.3f, 0.35f, 0.7f, 0.75f));
        // semáforo de corazones: los tres se encienden en rojo y se van rompiendo uno por uno; al romperse el tercero el auto puede partir
        for (int k = 0; k < 3; k++) { track.lightA[k].sharedMaterial = HRMats.ledRed; track.lightB[k].sharedMaterial = HRMats.ledRed; }
        AudioManager.I.Sfx("beep", 0.8f, 0.8f); yield return U.Wait(0.9f);
        string[] c = { "3", "2", "1", "¡YA!" };
        for (int i = 0; i < 4; i++)
        {
            big.text = c[i]; big.color = i < 3 ? Pal.H("#FF2A55") : Pal.H("#5CFF9A");
            if (i < 3) { AudioManager.I.Sfx("beep", 0.9f, i == 2 ? 1.2f : 1f); yield return U.Wait(0.55f); StartCoroutine(BreakHeart(i)); yield return U.Wait(0.95f); }
            else { AudioManager.I.Sfx("go", 1f); started = true; car.control = true; Banner("¡Avanza! Cinco llaves y poco tiempo", 3f); yield return U.Wait(0.7f); }
        }
        Destroy(big.gameObject);
    }

    // un corazón del semáforo (a ambos lados) se agrieta, se apaga y suelta esquirlas
    IEnumerator BreakHeart(int i)
    {
        var rs = new[] { track.lightA[i], track.lightB[i] };
        AudioManager.I.Sfx("crack", 0.9f, 1.15f); AudioManager.I.Sfx("glitch", 0.5f);
        foreach (var r in rs) if (r) r.sharedMaterial = ledBroken;
        for (int k = 0; k < 4; k++) { foreach (var r in rs) if (r) r.enabled = k % 2 == 1; yield return U.Wait(0.05f); }
        foreach (var r in rs) if (r) { r.enabled = true; r.sharedMaterial = ledDead; Shards(r.transform); }
    }
    void Shards(Transform at)
    {
        for (int n = 0; n < 12; n++)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>()); g.transform.position = at.position + at.right * Random.Range(-0.5f, 0.5f) + at.up * Random.Range(-0.5f, 0.5f);
            g.transform.localScale = new Vector3(Random.Range(0.1f, 0.26f), Random.Range(0.1f, 0.26f), 0.04f); g.GetComponent<Renderer>().sharedMaterial = HRMats.crack; StartCoroutine(ShardFly(g.transform, -at.forward * Random.Range(0.8f, 2.4f) + at.right * Random.Range(-1.6f, 1.6f) + Vector3.up * Random.Range(0.5f, 2.2f)));
        }
    }
    IEnumerator ShardFly(Transform t, Vector3 v)
    {
        float life = 1.4f, a = 0; Vector3 spin = Random.insideUnitSphere * 300f; while (a < life && t) { a += Time.deltaTime; v += Vector3.down * 9f * Time.deltaTime; t.position += v * Time.deltaTime; t.Rotate(spin * Time.deltaTime); t.localScale *= 1f - 0.5f * Time.deltaTime; yield return null; }
        if (t) Destroy(t.gameObject);
    }

    // ───────── Bucle ─────────
    void Update()
    {
        if (Time.timeScale == 0) return;
        if (started && !ended)
        {
            elapsed += Time.deltaTime; float rem = RemainingNow();
            if (rem <= 0) { ended = true; car.control = false; GameController.I.Defeat("Se acabó el tiempo: no recogiste las cinco llaves."); return; }
            if (rem < 25f && !lowSaid) { lowSaid = true; Banner("¡Se acaba el tiempo!", 2.6f, Pal.H("#FF6F9F")); AudioManager.I.Sfx("beep", 1f); }
            if (rem < 10f && !low2Said) { low2Said = true; Banner("¡Corre! ¡Faltan las llaves!", 2.6f, Pal.H("#FF4F8F")); AudioManager.I.Sfx("beep", 1f, 1.2f); }
            Progress(); StoneAndCollapse(); Audio(); Immunity();
            flickerAt -= Time.deltaTime; if (flickerAt <= 0) { flickerAt = Random.Range(13f, 22f); StartCoroutine(FlickerFx()); }
            if (car.transform.position.y < sp.P[idx].y - 14f) Fall();
        }
#if UNITY_EDITOR
        { var kb = UnityEngine.InputSystem.Keyboard.current; if (kb != null) { if (kb.f9Key.wasPressedThisFrame) StartCoroutine(LifeFx()); if (kb.f10Key.wasPressedThisFrame) StartCoroutine(FlickerFx()); } }   // pruebas: F9 efecto de vida perdida, F10 parpadeo de luces
        AutoDrive();
#endif
        track.stone.charge = stage >= 1 ? 1f : Mathf.Clamp01(elapsed / DecayAt); track.clock.Set(elapsed + penalty, TimeLimit); UpdateHud(); Lamps();
    }
#if UNITY_EDITOR
    bool[] got = new bool[5]; float aiPoll;
    void AutoDrive()
    {
        aiPoll -= Time.deltaTime; if (aiPoll <= 0) { aiPoll = 0.5f; try { string fp = System.IO.Path.Combine(Application.dataPath, "..", "autodrive.txt"); if (System.IO.File.Exists(fp)) car.ai = System.IO.File.ReadAllText(fp).Trim() == "1"; } catch { } }
        if (!car.ai) return;
        Vector3 tgt = sp.P[sp.Wrap(idx + 9)]; for (int i = 0; i < 5; i++) if (!got[i] && Vector3.Distance(track.keyPos[i], car.transform.position) < 60f) tgt = track.keyPos[i];
        Vector3 d = tgt - car.transform.position; d.y = 0; Vector3 f = car.transform.forward; f.y = 0; float ang = Vector3.SignedAngle(f, d, Vector3.up); car.aiSteer = Mathf.Clamp(ang / 18f, -1f, 1f);
    }
#endif
    void LateUpdate()
    {
        var t = car.transform; float spd = car.Speed; Vector3 want = t.position - t.forward * 8.5f + Vector3.up * 3.6f; if (!started) want = t.position - t.forward * 9.5f + t.right * -1.2f + Vector3.up * 3.9f;
        camPos = Vector3.Lerp(camPos, want, (started ? 7f : 2f) * Time.deltaTime); Vector3 shake = stage >= 1 ? Random.insideUnitSphere * 0.03f * U.Shake : Vector3.zero;
        cam.transform.position = camPos + shake + Random.insideUnitSphere * 0.22f * this.shake * (GameController.I.ReduceShake ? 0.3f : 1f); Quaternion r = Quaternion.LookRotation((started ? (t.position + Vector3.up * 1.3f + t.forward * 7f) : (t.position + Vector3.up * 3.6f + t.forward * 11f)) - cam.transform.position); cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, r, 9f * Time.deltaTime); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 64 + spd * 0.5f, 3 * Time.deltaTime);
        this.shake = Mathf.MoveTowards(this.shake, 0f, Time.deltaTime * 0.9f); if (this.shake > 0.01f) cam.transform.Rotate(0, 0, Random.Range(-1f, 1f) * 5f * this.shake * (GameController.I.ReduceShake ? 0.3f : 1f));
        track.sky.position = cam.transform.position; track.moon.position = cam.transform.position + track.moonDir * 1250f; track.moon.rotation = Quaternion.LookRotation(track.moonDir);
    }
    void Immunity()
    {
        if (immuneT > 0)
        {
            immuneT -= Time.deltaTime; bool last = immuneT < 3f; bool vis = !last || Mathf.FloorToInt(Time.time * 6) % 2 == 0;
            aura.SetActive(vis); aura.transform.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.time * 7f)); immT.text = "ESTRELLA  " + Mathf.CeilToInt(immuneT) + " s";
            if (immuneT <= 0) { aura.SetActive(false); immT.text = ""; Banner("La estrella se apagó", 1.6f, Pal.H("#BFD2FF")); }
        }
    }
    public void Star()
    {
        immuneT = 10f; AudioManager.I.Sfx("sparkle", 1f); AudioManager.I.Sfx("boost", 0.5f, 1.4f); Banner("¡Estrella! Inmune por 10 segundos", 2.6f, Pal.H("#BFD2FF"));
    }
    void Progress()
    {
        Vector3 cp = car.transform.position; int best = idx; float bd = 1e18f;
        for (int d = -12; d <= 36; d++) { int i = sp.Wrap(idx + d); float q = (sp.P[i] - cp).sqrMagnitude; if (q < bd) { bd = q; best = i; } }
        idx = best;
    }
    void Lamps()
    {
        lampT -= Time.deltaTime; if (lampT > 0 || track.lamps.Count == 0) return; lampT = 0.2f; Vector3 c = car.transform.position + car.transform.forward * 25f;
        var used = new bool[track.lamps.Count]; for (int k = 0; k < pool.Length; k++)
        {
            int bi = -1; float bd = 1e18f; for (int i = 0; i < track.lamps.Count; i++) { if (used[i]) continue; float d = (track.lamps[i] - c).sqrMagnitude; if (d < bd) { bd = d; bi = i; } }
            if (bi >= 0) { used[bi] = true; pool[k].transform.position = track.lamps[bi]; }
        }
    }

    // ───────── El corazón se rompe y la pista con él ─────────
    void StoneAndCollapse()
    {
        if (elapsed >= DecayAt && stage < 1)
        {
            stage = 1; breakWarnUntil = Time.time + 6f; Banner("¡El corazón se rompe!", 3.6f, Pal.H("#FF6FA8")); AudioManager.I.Sfx("crack", 1f); AudioManager.I.Sfx("crumble", 0.8f); StartCoroutine(Fx.Glitch(0.7f)); StartCoroutine(SplitStone());
            objL.Set("¡La pista se rompe! Corre por las llaves");
        }
        if (elapsed >= 60f && stage < 2) { stage = 2; Banner("¡Caen trozos de pista!", 2.8f, Pal.H("#FF8FBF")); AudioManager.I.Sfx("crumble", 1f); }
        if (stage < 1) return;
        RenderSettings.fogDensity = Mathf.Lerp(0.0016f, 0.0034f, Mathf.Clamp01((elapsed - DecayAt) / 80f));
        flick -= Time.deltaTime; if (flick <= 0) { flick = Random.Range(0.05f, 0.5f); moonL.intensity = Random.value > 0.3f ? 1.1f : 0.55f; }
        collapseT -= Time.deltaTime; if (collapseT <= 0) { collapseT = Mathf.Lerp(6f, 3.2f, Mathf.Clamp01((elapsed - DecayAt) / 70f)); StartCollapse(); }
        wobbleT -= Time.deltaTime; if (wobbleT <= 0) { wobbleT = Random.Range(2.2f, 3.6f); Wobble(); }
    }
    IEnumerator SplitStone()
    {
        yield return U.Tween(4f, k => track.stone.split = 6f * k);
        while (!ended) { track.stone.split += 0.035f * Time.deltaTime; yield return null; }
    }
    void StartCollapse()
    {
        // solo se rompe un costado (nunca los dos a la vez): la pista sigue y el auto puede pasar por el otro lado
        int M = sp.M; int ahead = 7 + rnd.Next(0, 5); int c0 = sp.Wrap(idx) / HRSpline.CK + ahead; int len = 1 + rnd.Next(0, 2); int side = rnd.Next(0, 2);
        for (int k = 0; k < len; k++)
        {
            int c = ((c0 + k) % M + M) % M; int dg = Mathf.Min(c, M - c); if (dg <= 4) continue; if (Mathf.Abs(c * HRSpline.CK - sp.idxLeft) < 6 * HRSpline.CK || Mathf.Abs(c * HRSpline.CK - sp.idxRight) < 6 * HRSpline.CK) continue;
            bool ok = true; for (int d = -2; d <= 2; d++) { int cc = ((c + d) % M + M) % M; if (track.chunks[cc, 1 - side].state != 0) ok = false; }
            var ch = track.chunks[c, side]; if (ok && ch.state == 0) StartCoroutine(CollapseRoutine(ch, k * 0.16f));
        }
    }
    // la pista tiembla y se mueve un poco para intentar hacerte caer, pero no se rompe
    void Wobble()
    {
        int M = sp.M; int c0 = sp.Wrap(idx) / HRSpline.CK + 3 + rnd.Next(0, 4); int n = 4 + rnd.Next(0, 3);
        for (int k = 0; k < n; k++) { int c = ((c0 + k) % M + M) % M; if (Mathf.Min(c, M - c) <= 4) continue; StartCoroutine(WobbleRoutine(c, (float)rnd.NextDouble() * 6.28f)); }
        AudioManager.I.Sfx("crumble", 0.35f, 0.7f);
    }
    IEnumerator WobbleRoutine(int c, float ph)
    {
        float t = 0, dur = 2.2f; var a = track.chunks[c, 0]; var b = track.chunks[c, 1];
        while (t < dur)
        {
            t += Time.deltaTime; if (a.state != 0 || b.state != 0) break; float e = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI); float y = Mathf.Sin(t * 13f + ph) * 0.1f * e, x = Mathf.Sin(t * 9f + ph) * 0.12f * e;
            a.t.position = a.home + new Vector3(x, y, 0); b.t.position = b.home + new Vector3(x, y, 0); yield return null;
        }
        if (a.state == 0) a.t.position = a.home; if (b.state == 0) b.t.position = b.home;
    }
    IEnumerator CollapseRoutine(HeartTrack.Chunk ch, float delay)
    {
        ch.state = 1; broken.Add(ch); if (delay > 0) yield return U.Wait(delay); var mats = ch.rend.sharedMaterials; var crackM = new[] { HRMats.crack, mats[1], mats[2] }; ch.rend.sharedMaterials = crackM; AudioManager.I.Sfx("crack", 0.7f, 1f, ch.home);
        float t = 0; while (t < 1.2f) { t += Time.deltaTime; ch.t.position = ch.home + Random.insideUnitSphere * 0.07f; yield return null; }
        ch.mc.enabled = false; ch.state = 2; AudioManager.I.Sfx("crumble", 0.9f, 1f, ch.home); t = 0; Vector3 ax = new Vector3(Random.value - 0.5f, 0, Random.value - 0.5f).normalized; float spin = Random.Range(10f, 30f);
        while (t < 2.6f) { t += Time.deltaTime; ch.t.position = ch.home + Vector3.down * (7f * t * t); ch.t.rotation = Quaternion.AngleAxis(spin * t, ax); yield return null; }
        ch.rend.enabled = false; foreach (var e in ch.extra) if (e) e.enabled = false; yield return U.Wait(Random.Range(9f, 13f));
        while (!ended && Vector3.Distance(car.transform.position, ch.home) < 28f) yield return null;
        ch.t.rotation = Quaternion.identity; ch.rend.sharedMaterials = mats; ch.t.position = ch.home + Vector3.down * 30f; ch.rend.enabled = true; foreach (var e in ch.extra) if (e) e.enabled = true; ch.state = 3; Vector3 from = ch.t.position;
        yield return U.Tween(1.4f, k => ch.t.position = Vector3.Lerp(from, ch.home, k)); ch.t.position = ch.home; ch.mc.enabled = true; ch.state = 0; broken.Remove(ch);
    }

    // ───────── Pantalla de terror ─────────
    // al perder una vida: parpadeo de colores invertidos, la pantalla se pone toda negra, destello rojo y sacudida
    IEnumerator LifeFx()
    {
        bool soft = GameController.I.ReduceFlash; shake = 1.2f; AudioManager.I.Saturate(1.8f); AudioManager.I.Sfx("heart", 1f); AudioManager.I.Sfx("glitch", 0.9f);
        if (!soft)
        {
            for (int k = 0; k < 6; k++) { ov.Invert(true); ov.Black(0); yield return U.Wait(0.07f); ov.Invert(false); ov.Black(k % 3 == 2 ? 0.9f : 0f); yield return U.Wait(0.05f); }
            ov.Invert(true); yield return U.Wait(0.28f); ov.Invert(false);
            ov.Black(1f); AudioManager.I.Sfx("crumble", 0.8f, 0.6f); yield return U.Wait(0.38f); ov.Red(0.55f); ov.Black(0.35f); yield return U.Wait(0.08f);
            for (int k = 0; k < 4; k++) { ov.Black(k % 2 == 0 ? 0.9f : 0f); ov.Invert(k % 2 == 1); yield return U.Wait(0.06f); }
            ov.Invert(false); yield return U.Tween(0.7f, k => { ov.Black(0.35f * (1 - k)); ov.Red(0.55f * (1 - k)); }); ov.Black(0); ov.Red(0);
        }
        else { ov.Black(0.4f); ov.Red(0.25f); yield return U.Wait(0.35f); yield return U.Tween(0.5f, k => { ov.Black(0.4f * (1 - k)); ov.Red(0.25f * (1 - k)); }); ov.Black(0); ov.Red(0); }
    }
    // las luces de la pista parpadean y la pantalla se va a negro un instante (fácil de pasar, pero da miedo)
    IEnumerator FlickerFx()
    {
        bool soft = GameController.I.ReduceFlash; AudioManager.I.Sfx("glitch", 0.6f, 0.7f); AudioManager.I.Sfx("whoosh", 0.4f, 0.5f);
        for (int n = 0; n < 16 && !ended; n++)
        {
            float v = Random.value < 0.4f ? 0f : Random.Range(0.1f, 1f); moonL.intensity = 1.1f * v; foreach (var pl in pool) if (pl) pl.intensity = 3.2f * (Random.value < 0.4f ? 0f : 1f); foreach (var cl in carLamps) if (cl) cl.intensity = 5f * (Random.value < 0.5f ? 0.1f : 1f);
            RenderSettings.ambientIntensity = Random.Range(0.1f, 1f);
            if (!soft && (n == 4 || n == 9 || n == 13)) { ov.Black(0.92f); yield return U.Wait(Random.Range(0.06f, 0.12f)); ov.Black(0); } else if (soft && n == 6) { ov.Black(0.3f); yield return U.Wait(0.08f); ov.Black(0); }
            yield return U.Wait(Random.Range(0.04f, 0.11f));
        }
        moonL.intensity = 1.1f; foreach (var pl in pool) if (pl) pl.intensity = 3.2f; foreach (var cl in carLamps) if (cl) cl.intensity = 5f; RenderSettings.ambientIntensity = 1f;
    }
    // ───────── Eventos ─────────
    public bool CarNear(Vector3 p, float r) { return Vector3.Distance(car.transform.position, p) < r; }
    public void Hit(HRHazard h)
    {
#if UNITY_EDITOR
        if (car.ai) return;   // el piloto de pruebas no sufre daño
#endif
        if (ended || h.cooldown > 0) return;
        if (immuneT > 0) { h.cooldown = 0.8f; AudioManager.I.Sfx("sparkle", 0.6f, 1.3f); return; }   // con la estrella no pasa nada
        h.cooldown = 3f; StartCoroutine(HazardRoutine(h)); AudioManager.I.Sfx("hit", 1f); StartCoroutine(Fx.Glitch(0.25f));
        if (h.kind == 1) { penalty += 3f; car.Slow(0.7f); Banner("¡Deadline! Menos tres segundos", 2.4f, Pal.H("#FFB0D8")); return; }
        string why = h.kind == 0 ? "Un cigarro te aplastó." : "El encendedor te quemó."; car.Slow(h.kind == 0 ? 0.55f : 0.5f); Banner(h.kind == 0 ? "¡Cigarro! Pierdes una vida" : "¡Llama! Pierdes una vida", 2.4f, Pal.H("#FF6F9F"));
        if (!GameController.I.LoseLife(why)) { ended = true; car.control = false; } else StartCoroutine(LifeFx());
    }
    IEnumerator HazardRoutine(HRHazard h) { yield return U.Wait(0.05f); if (h.visual) h.visual.SetActive(false); yield return U.Wait(4f); if (h) { h.cooldown = 0; if (h.visual) h.visual.SetActive(true); } }
    public void Collect(HRKey k)
    {
        keys++; penalty -= KeyBonus; AudioManager.I.Sfx("key", 1f); UIManager.I.Cue("tintineo de llave", 1.5f); keysT.text = "LLAVES " + keys + "/5"; if (keys - 1 < 5) keyIcons[keys - 1].color = Pal.H("#FF5FB8"); StartCoroutine(KeyFx());
#if UNITY_EDITOR
        if (k.index >= 0 && k.index < 5) got[k.index] = true;
#endif
        if (keys >= 5) { ended = true; car.control = false; StartCoroutine(Win()); return; }
        int left = 5 - keys; Banner((left == 1 ? "¡Llave! Falta una" : "¡Llave! Faltan " + NW[left]) + "  (+" + (int)KeyBonus + " s)", 2.4f, Pal.H("#FFE08F"));
    }
    IEnumerator KeyFx() { for (int i = 0; i < 3; i++) { keysT.color = Color.white; yield return U.Wait(0.08f); keysT.color = Pal.Pink; yield return U.Wait(0.08f); } }
    public void Heal() { GameController.I.GainLife(); AudioManager.I.Sfx("sparkle", 1f); Banner("¡Una vida más!", 2.2f, Pal.H("#FF8FC8")); }
    IEnumerator Win()
    {
        AudioManager.I.Sfx("done", 1f); AudioManager.I.SetTension(0); AudioManager.I.SetDistortion(0); Banner("¡Las cinco llaves! Lo lograste", 3.5f, Pal.H("#9FFFC0")); car.Slow(0.4f); StartCoroutine(Fx.Glitch(1f));
        yield return U.Wait(1.2f); yield return NarrativeManager.I.Say(Who.Ari, "Ya no necesito huir de ti.", 3f); GameController.I.CompleteChapter();
    }
    void Fall()
    {
        bool god = false;
#if UNITY_EDITOR
        god = car.ai;
#endif
        if (!god && !GameController.I.LoseLife("Caíste al vacío.")) { car.control = false; ended = true; return; }
        if (!god) StartCoroutine(LifeFx());
        AudioManager.I.Sfx("whoosh", 1f); int c = sp.Wrap(idx) / HRSpline.CK; int tries = 0; while (tries < 14 && !track.ChunkOK(c)) { c--; tries++; }
        int ni = sp.Wrap(c * HRSpline.CK + 1); idx = ni; Vector3 d = sp.F[ni]; car.SetState(sp.P[ni] + Vector3.up * 1.6f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 10f); penalty += 2f; camPos = car.transform.position - d * 8 + Vector3.up * 4; Banner("¡Caíste! Menos dos segundos", 2.4f, Pal.H("#FF8FBF"));
    }
    void Audio()
    {
        float k = Mathf.Clamp01(elapsed / (TimeLimit * 0.8f)); AudioManager.I.SetMusicScale(Mathf.Lerp(0.55f, 1f, k)); AudioManager.I.SetDistortion(k * 0.6f); AudioManager.I.SetTension(0.2f + k * 0.5f);
    }
}
