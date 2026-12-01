using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum Outfit { Hoodie, Nurse, Lolita, Gothic, Eco }
public enum Pose { Idle, Walk, Run, Jump, Fall, Land, Slide, Interact, Hurt, Celebrate, Defeat, Dice, Door, Flash, Sit, Drive, Look, Lunge }

/// <summary>
/// Personaje con TUS modelos (Resources/Characters/*.bytes: malla + colores + pesos de piel) y esqueleto humanoide completo:
/// Hips, Spine, Chest, Neck, Head, Shoulder/Elbow (x2), Thigh/Knee/Ankle (x2). Las poses se mezclan con suavizado.
/// El mismo rig se usa en todo el juego; cada vestuario es su propio modelo (hoodie, nurse, lolita, gothic) con el mismo esqueleto.
/// </summary>
public class Humanoid : MonoBehaviour
{
    public Pose pose; public float speed = 1; public float steer; public bool flashArm; public bool isEco; public Outfit outfit; public Animator external; public bool hover;
    public Transform hips, spine, chest, neck, head, shL, shR, elL, elR, hpL, hpR, knL, knR, ankL, ankR, handR, body;
    SkinnedMeshRenderer smr; Vector3 hipsRest; float t, ph, curHip, scale = 1f; float ArmRest = 16f;

    class ModelData { public Mesh mesh; public Material mat; public string[] names; public short[] parent; public Vector3[] pos; }
    static readonly Dictionary<string, ModelData> cache = new Dictionary<string, ModelData>();
    static string ModelName(Outfit o) { switch (o) { case Outfit.Nurse: return "nurse"; case Outfit.Lolita: return "lolita"; case Outfit.Gothic: return "gothic"; case Outfit.Eco: return "eco"; default: return "hoodie"; } }

    public static Humanoid CreateArivelle(Transform parent, Outfit o = Outfit.Hoodie, float scale = 1f)
    { var g = new GameObject("Arivelle"); g.transform.SetParent(parent, false); var h = g.AddComponent<Humanoid>(); h.outfit = o; h.Build(false, scale); return h; }
    public static Humanoid CreateEco(Transform parent, float scale = 1.28f)
    { var g = new GameObject("El Eco"); g.transform.SetParent(parent, false); var h = g.AddComponent<Humanoid>(); h.outfit = Outfit.Eco; h.Build(true, scale); h.hover = true; return h; }

    /// <summary>Cambia de vestuario (reconstruye el modelo conservando el mismo rig/animador).</summary>
    public void ApplyOutfit(Outfit o) { if (isEco || (o == outfit && smr != null)) return; outfit = o; if (body != null) Destroy(body.gameObject); Build(false, scale); }

    static ModelData Load(string name)
    {
        if (cache.TryGetValue(name, out var md) && md != null && md.mesh != null && md.mat != null) return md;
        var ta = Resources.Load<TextAsset>("Characters/" + name); if (ta == null) { Debug.LogError("Falta Resources/Characters/" + name + ".bytes"); return null; }
        using (var r = new BinaryReader(new MemoryStream(ta.bytes)))
        {
            r.ReadBytes(4); r.ReadInt32(); int nv = r.ReadInt32(), nt = r.ReadInt32(), nb = r.ReadInt32(); md = new ModelData { names = new string[nb], parent = new short[nb], pos = new Vector3[nb] };
            for (int i = 0; i < nb; i++) { md.names[i] = System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadByte())); md.parent[i] = r.ReadInt16(); md.pos[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); }
            var P = new Vector3[nv]; for (int i = 0; i < nv; i++) P[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            var N = new Vector3[nv]; for (int i = 0; i < nv; i++) { N[i] = new Vector3((sbyte)r.ReadByte(), (sbyte)r.ReadByte(), (sbyte)r.ReadByte()) / 127f; }
            var C = new Color32[nv]; for (int i = 0; i < nv; i++) C[i] = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), 255);
            var bi = r.ReadBytes(nv * 4); var bw = r.ReadBytes(nv * 4); var W = new BoneWeight[nv];
            for (int i = 0; i < nv; i++) { var w = new BoneWeight(); int k = i * 4; w.boneIndex0 = bi[k]; w.boneIndex1 = bi[k + 1]; w.boneIndex2 = bi[k + 2]; w.boneIndex3 = bi[k + 3]; w.weight0 = bw[k] / 255f; w.weight1 = bw[k + 1] / 255f; w.weight2 = bw[k + 2] / 255f; w.weight3 = bw[k + 3] / 255f; W[i] = w; }
            var tri = new int[nt * 3]; for (int i = 0; i < tri.Length; i++) tri[i] = r.ReadInt32();
            // Pintura por caras: cada triángulo toma el color promedio de sus vértices y se guarda en una paleta (textura) con sus propios vértices,
            // para pintar con el material Lit normal de la pipeline activa (URP Forward/Forward+/Deferred, WebGL, Built-in) sin shader propio.
            // (El shader propio YSPS/VertexLit dejaba al personaje invisible en algunas configuraciones.)
            var m = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            { int nv2 = nt * 3; var P2 = new Vector3[nv2]; var N2 = new Vector3[nv2]; var W2 = new BoneWeight[nv2]; var UV2 = new Vector2[nv2]; var tri2 = new int[nv2];
              var map = new Dictionary<int, int>(); var pal = new List<Color32>(); const int PW = 256;
              for (int tIdx = 0; tIdx < nt; tIdx++)
              {
                  int a = tri[tIdx * 3], b = tri[tIdx * 3 + 1], c = tri[tIdx * 3 + 2];
                  int rr = (C[a].r + C[b].r + C[c].r) / 3, gg = (C[a].g + C[b].g + C[c].g) / 3, bb = (C[a].b + C[b].b + C[c].b) / 3; int key = (rr << 16) | (gg << 8) | bb;
                  if (!map.TryGetValue(key, out int id)) { id = pal.Count; map[key] = id; pal.Add(new Color32((byte)rr, (byte)gg, (byte)bb, 255)); }
                  for (int k = 0; k < 3; k++) { int v = tri[tIdx * 3 + k], j = tIdx * 3 + k; P2[j] = P[v]; N2[j] = N[v]; W2[j] = W[v]; UV2[j] = new Vector2(id % PW, id / PW); tri2[j] = j; }
              }
              int PH = Mathf.Max(1, Mathf.CeilToInt(pal.Count / (float)PW)); var px = new Color32[PW * PH]; for (int i = 0; i < pal.Count; i++) px[i] = pal[i];
              var pt = new Texture2D(PW, PH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = name + "_paleta" }; pt.SetPixels32(px); pt.Apply();
              for (int j = 0; j < nv2; j++) UV2[j] = new Vector2((UV2[j].x + 0.5f) / PW, (UV2[j].y + 0.5f) / PH);
              m.vertices = P2; m.normals = N2; m.boneWeights = W2; m.uv = UV2; m.triangles = tri2; md.mat = Pal.Textured(pt, 0.2f, null, 0.18f); }
            var bind = new Matrix4x4[nb]; for (int i = 0; i < nb; i++) bind[i] = Matrix4x4.Translate(-md.pos[i]); m.bindposes = bind; m.RecalculateBounds(); md.mesh = m;
        }
        cache[name] = md; return md;
    }

    void Build(bool eco, float sc)
    {
        isEco = eco; scale = sc; ArmRest = eco ? 9f : 16f; var md = Load(ModelName(eco ? Outfit.Eco : outfit));
        body = new GameObject("body").transform; body.SetParent(transform, false); body.localScale = Vector3.one * sc;
        if (md == null) { var f = GameObject.CreatePrimitive(PrimitiveType.Capsule); Destroy(f.GetComponent<Collider>()); f.transform.SetParent(body, false); f.transform.localPosition = Vector3.up * 0.85f; f.transform.localScale = new Vector3(0.4f, 0.85f, 0.4f); hips = spine = chest = neck = head = shL = shR = elL = elR = hpL = hpR = knL = knR = ankL = ankR = handR = body; return; }
        var bones = new Transform[md.names.Length];
        for (int i = 0; i < bones.Length; i++) { var g = new GameObject(md.names[i]); bones[i] = g.transform; g.transform.SetParent(md.parent[i] >= 0 ? bones[md.parent[i]] : body, false); g.transform.localPosition = md.pos[i] - (md.parent[i] >= 0 ? md.pos[md.parent[i]] : Vector3.zero); }
        System.Func<string, Transform> B = n => { for (int i = 0; i < md.names.Length; i++) if (md.names[i] == n) return bones[i]; return null; };
        hips = B("Hips"); spine = B("Spine"); chest = B("Chest"); neck = B("Neck"); head = B("Head"); shL = B("ShoulderL"); elL = B("ElbowL"); shR = B("ShoulderR"); elR = B("ElbowR");
        hpL = B("ThighL"); knL = B("KneeL"); ankL = B("AnkleL"); hpR = B("ThighR"); knR = B("KneeR"); ankR = B("AnkleR"); handR = B("WristR"); if (handR == null) handR = elR; hipsRest = hips.localPosition;
        var mg = new GameObject("mesh"); mg.transform.SetParent(body, false); smr = mg.AddComponent<SkinnedMeshRenderer>(); smr.sharedMesh = md.mesh; smr.bones = bones; smr.rootBone = hips; smr.sharedMaterial = md.mat != null ? md.mat : Pal.VertexMat();
        smr.localBounds = new Bounds(new Vector3(0, 0.85f, 0), new Vector3(2.6f, 2.4f, 2.6f)); smr.updateWhenOffscreen = false; smr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; smr.quality = SkinQuality.Bone4;
    }

    public void SetVisible(bool v) { if (smr) smr.enabled = v; }
    public void SetTint(Color c) { }
    /// <summary>Aparición con "glitch" (parpadeo rápido).</summary>
    public IEnumerator GlitchIn(float d = 0.5f) { float t0 = 0; while (t0 < d) { t0 += Time.deltaTime; SetVisible(Random.value > 0.45f); yield return null; } SetVisible(true); }
    public IEnumerator GlitchOut(float d = 0.5f) { float t0 = 0; while (t0 < d) { t0 += Time.deltaTime; SetVisible(Random.value > t0 / d); yield return null; } SetVisible(false); }

    void Rot(Transform tr, Vector3 e, float k) { if (tr) tr.localRotation = Quaternion.Slerp(tr.localRotation, Quaternion.Euler(e), k); }

    void LateUpdate()
    {
        if (hips == null || hips == body) return;
        if (external != null) { external.SetFloat("Speed", speed); external.SetInteger("Pose", (int)pose); return; }
        float dt = Time.deltaTime; if (dt <= 0) return; t += dt;
        Vector3 sp = Vector3.zero, hd = Vector3.zero, sL = Vector3.zero, sR = Vector3.zero, eL = Vector3.zero, eR = Vector3.zero, hL = Vector3.zero, hR = Vector3.zero, kL = Vector3.zero, kR = Vector3.zero, hr = Vector3.zero;
        float hipY = 0, k = 1 - Mathf.Exp(-14 * dt), ankF = 0.45f;
        switch (pose)
        {
            case Pose.Idle: sp.x = Mathf.Sin(t * 1.6f) * 1.5f; sp.z = Mathf.Sin(t * 0.8f) * 1.2f; sL.z = -8; sR.z = 8; eL.x = eR.x = -9; hd.y = Mathf.Sin(t * 0.5f) * 8; hd.x = 3; hr.z = Mathf.Sin(t * 0.8f) * 1.5f; break;
            case Pose.Walk:
            case Pose.Run:
                {
                    bool run = pose == Pose.Run; ph += dt * (run ? 10.0f : 6.2f) * Mathf.Clamp(speed, 0.5f, 1.5f); float s = Mathf.Sin(ph), c = Mathf.Cos(ph);
                    float la = run ? 40 : 26, aa = run ? 44 : 22;
                    hL.x = -s * la; hR.x = s * la; kL.x = Mathf.Max(0, c) * (run ? 78 : 42) + (run ? 12 : 4); kR.x = Mathf.Max(0, -c) * (run ? 78 : 42) + (run ? 12 : 4);
                    sL.x = s * aa; sR.x = -s * aa; float bend = run ? 82 : 14; eL.x = -(bend + (run ? Mathf.Max(0, -s) * 18 : 0)); eR.x = -(bend + (run ? Mathf.Max(0, s) * 18 : 0)); sL.z = run ? -2 : -6; sR.z = run ? 2 : 6;
                    sp.x = run ? 11 : 3; sp.y = s * (run ? 9 : 4); sp.z = -s * (run ? 3 : 1.5f); hd.y = -sp.y * 0.7f; hd.x = run ? -6 : 0; hr.y = -s * (run ? 7 : 5); hr.z = s * (run ? 3 : 2.5f);
                    hipY = -Mathf.Abs(c) * (run ? 0.055f : 0.022f); ankF = run ? 0.55f : 0.35f; break;
                }
            case Pose.Jump: sL.x = sR.x = -28; sL.z = -62; sR.z = 62; eL.x = eR.x = -26; hL.x = -65; hR.x = -22; kL.x = 85; kR.x = 40; sp.x = 6; ankF = 0.2f; break;
            case Pose.Fall: sL.z = -52; sR.z = 52; sL.x = sR.x = -10; hL.x = -22; hR.x = 8; kL.x = 25; kR.x = 30; eL.x = eR.x = -18; break;
            case Pose.Land: hipY = -0.24f; hL.x = hR.x = -72; kL.x = kR.x = 112; sp.x = 26; sL.x = sR.x = -30; eL.x = eR.x = -30; break;
            case Pose.Slide: hr.x = -72; hipY = -0.52f; kL.x = kR.x = 6; sL.x = sR.x = -70; eL.x = eR.x = -15; sp.x = 6; hd.x = -8; break;
            case Pose.Interact: sR.x = -78; eR.x = -35; sR.z = 6; sL.z = -8; eL.x = -12; hd.x = 8; sp.x = 7; sp.y = 8; break;
            case Pose.Hurt: sp.x = -14; hd.x = -14; sL.x = sR.x = -45; eL.x = eR.x = -85; hL.x = 10; kL.x = 20; hd.y = Mathf.Sin(t * 40) * 6; break;
            case Pose.Celebrate: goto case Pose.Idle;   // sin salto ni manos arriba: se queda de pie, tranquila y el juego sigue
            case Pose.Defeat: hipY = -0.43f; hL.x = hR.x = -12; kL.x = kR.x = 140; sp.x = 36; hd.x = 38; sL.x = sR.x = 10; eL.x = eR.x = -20; ankF = 0; break;
            case Pose.Dice: sR.x = -45 + Mathf.Sin(t * 9) * 45; eR.x = -40; sL.z = -8; sp.x = 10; break;
            case Pose.Door: sL.x = sR.x = -80; eL.x = eR.x = -12; sp.x = 8; break;
            case Pose.Flash: sR.x = -80; eR.x = -12; sL.z = -8; break;
            case Pose.Sit: hipY = -0.395f; hL.x = hR.x = -90; kL.x = kR.x = 90; sp.x = 2; sL.x = sR.x = -25; eL.x = eR.x = -55; ankF = 1f; break;
            case Pose.Drive: hipY = -0.46f; hL.x = hR.x = -88; kL.x = kR.x = 92; sL.x = sR.x = -58; eL.x = eR.x = -35; sL.y = sR.y = steer * 22; sp.y = steer * 6; ankF = 1f; break;
            case Pose.Look: hd.y = Mathf.Sin(t * 1.1f) * 60; sp.y = Mathf.Sin(t * 1.1f) * 12; sL.z = -8; sR.z = 8; eL.x = eR.x = -9; break;
            case Pose.Lunge: sp.x = 30; sL.x = sR.x = -95; hL.x = -40; kR.x = 35; hd.x = 10; break;
        }
        if (flashArm) { sR.x = -78; eR.x = -12; }
        if (isEco && pose == Pose.Idle) { sL.z = -3; sR.z = 3; sL.x = sR.x = 3; hd.z = Mathf.Sin(t * 0.4f) * 6; }
        if (isEco && Random.value < 0.01f) hd.y += Random.Range(-15f, 15f);
        // el modelo viene en A-pose (brazos 16° hacia fuera): se compensa para que los ángulos signifiquen "brazo pegado + abducción"
        sL.z += ArmRest; sR.z -= ArmRest;
        Rot(spine, sp * 0.5f, k); Rot(chest, sp * 0.5f, k); Rot(neck, hd * 0.4f, k); Rot(head, hd * 0.6f, k); Rot(shL, sL, k); Rot(shR, sR, k); Rot(elL, eL, k); Rot(elR, eR, k);
        Rot(hpL, hL, k); Rot(hpR, hR, k); Rot(knL, kL, k); Rot(knR, kR, k); Rot(ankL, new Vector3(-(hL.x + kL.x) * ankF, 0, 0), k); Rot(ankR, new Vector3(-(hR.x + kR.x) * ankF, 0, 0), k);
        Rot(hips, hr, k);
        curHip = Mathf.Lerp(curHip, hipY, k); float hv = hover ? Mathf.Sin(t * 1.3f) * 0.04f : 0;
        hips.localPosition = hipsRest + new Vector3(0, curHip + hv, 0);
    }
}

/// <summary>Objeto interactuable con la tecla E.</summary>
public class Interactable : MonoBehaviour
{
    public static readonly List<Interactable> All = new List<Interactable>();
    public string prompt = "Examinar"; public System.Action onUse; public bool usable = true; public float reach = 2.3f; public Vector3 focus; public bool skipLos;
    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }
    public Vector3 Point => transform.position + focus;
    public void Use() { if (usable && onUse != null) onUse(); }
}

/// <summary>Movimiento en tercera persona, cámara con colisión e interacción por raycast. Usado en habitación y hospital.</summary>
public class PlayerController : MonoBehaviour
{
    public Humanoid body; public Camera cam; public bool control = true, driveCamera = true, allowRun, flashlightOn;
    public bool firstPerson;
    public float walk = 2.6f, run = 5.3f, camDist = 3.1f, sens = 2.2f; public Vector3 pivot = new Vector3(0, 1.55f, 0);
    public CharacterController cc; public float yaw, pitch = 12; float vy; public float MoveSpeed; public Interactable best;
    public Vector3 Chest => transform.position + Vector3.up * 1.2f;
    public Vector3 AimDir => cam ? cam.transform.forward : transform.forward;

    // Evita dos CharacterController si el prefab ya contenía uno.
    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (cc == null) cc = gameObject.AddComponent<CharacterController>();
        cc.height = 1.7f; cc.radius = 0.28f;
        cc.center = new Vector3(0, 0.9f, 0);
        cc.stepOffset = 0.25f; cc.skinWidth = 0.03f;
    }
    public void Teleport(Vector3 p, float yawDeg) { cc.enabled = false; transform.position = p; yaw = yawDeg; transform.rotation = Quaternion.Euler(0, yawDeg, 0); cc.enabled = true; }

    void Update()
    {
        bool modal = UIManager.I != null && UIManager.I.Modal; bool act = control && !modal && Time.timeScale > 0;
        bool lockC = control && driveCamera && !modal && Time.timeScale > 0;
        Cursor.lockState = lockC ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !lockC;
        if (act && driveCamera) { var d = Inp.MouseDelta * sens; yaw += d.x; pitch = Mathf.Clamp(pitch - d.y, firstPerson ? -82 : -20, firstPerson ? 82 : 65); }
        Vector2 m = act ? Inp.Move() : Vector2.zero;
        Vector3 fwd = Quaternion.Euler(0, yaw, 0) * Vector3.forward, rgt = Quaternion.Euler(0, yaw, 0) * Vector3.right;
        Vector3 mv = fwd * m.y + rgt * m.x; if (mv.sqrMagnitude > 1) mv.Normalize();
        float sp = (allowRun && act && Inp.Held(K.Shift)) ? run : walk;
        Vector3 beforeMove = transform.position;
        if (cc != null && cc.enabled)
        {
            vy = cc.isGrounded ? -1f : vy - 20f * Time.deltaTime;
            cc.Move((mv * sp + Vector3.up * vy) * Time.deltaTime);
        }
        if (firstPerson) transform.rotation = Quaternion.Euler(0, yaw, 0);
        else if (mv.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(mv), 12f * Time.deltaTime);
        // Animación según DESPLAZAMIENTO REAL, no entrada contra una pared.
        Vector3 traveled = transform.position - beforeMove;
        traveled.y = 0f;
        MoveSpeed = Time.deltaTime > 0.0001f ? traveled.magnitude / Time.deltaTime : 0f;
        if (body != null && body.pose != Pose.Sit && body.pose != Pose.Hurt && body.pose != Pose.Look && body.pose != Pose.Interact && body.pose != Pose.Defeat && body.pose != Pose.Celebrate)
        { body.pose = MoveSpeed > 0.1f ? (sp > walk + 0.1f ? Pose.Run : Pose.Walk) : Pose.Idle; body.speed = MoveSpeed / walk; body.flashArm = flashlightOn; }
        // interacción
        best = null; if (act) best = FindBest();
        if (UIManager.I != null && control) UIManager.I.SetPrompt(best != null ? "[E] " + best.prompt : null);
        if (act && best != null && Inp.Pressed(K.E)) best.Use();
        if (driveCamera && cam != null && control) PlaceCamera();
        footT -= Time.deltaTime; if (MoveSpeed > 0.5f && footT <= 0 && cc.isGrounded) { footT = sp > walk + 0.1f ? 0.3f : 0.46f; if (AudioManager.I) AudioManager.I.Sfx("step", 0.25f, Random.Range(0.9f, 1.1f)); }
    }
    float footT;

    Interactable FindBest()
    {
        Interactable b = null; float bs = 1e9f; Vector3 f = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
        foreach (var i in Interactable.All)
        {
            if (!i.usable) continue; Vector3 p = i.Point; Vector3 d = p - Chest; float dist = new Vector2(d.x, d.z).magnitude; if (dist > i.reach || Mathf.Abs(d.y) > 1.8f) continue;
            float ang = Vector3.Angle(f, new Vector3(d.x, 0, d.z)); if (ang > 80 && dist > 0.9f) continue;
            if (!i.skipLos && Physics.Linecast(Chest, p, out var hit, ~0, QueryTriggerInteraction.Ignore) && hit.transform != null && !hit.transform.IsChildOf(i.transform) && !i.transform.IsChildOf(hit.transform) && hit.distance < d.magnitude - 0.7f) continue;
            float score = dist + ang * 0.02f; if (score < bs) { bs = score; b = i; }
        }
        return b;
    }

    readonly RaycastHit[] cameraHits = new RaycastHit[24];

    public void PlaceCamera()
    {
        if (cam == null) return;
        Vector3 eye = transform.position + pivot;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        if (firstPerson)
        {
            cam.transform.SetPositionAndRotation(eye, rot);
            return;
        }
        Vector3 desired = eye - rot * Vector3.forward * camDist + rot * Vector3.right * 0.35f;
        Vector3 delta = desired - eye;
        float distance = delta.magnitude;
        if (distance < 0.001f) return;
        Vector3 direction = delta / distance;
        float permitted = distance;
        // SphereCast protege contra clipping y descarta el CharacterController de Arivelle.
        int count = Physics.SphereCastNonAlloc(eye, 0.16f, direction,
            cameraHits, distance, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Collider hitCollider = cameraHits[i].collider;
            if (hitCollider == null) continue;
            Transform hitTransform = hitCollider.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
            permitted = Mathf.Min(permitted, cameraHits[i].distance - 0.12f);
        }
        Vector3 safe = eye + direction * Mathf.Clamp(permitted, 0.35f, distance);
        cam.transform.SetPositionAndRotation(safe, rot);
    }

}
