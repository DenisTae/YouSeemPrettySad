using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ═════════════════════════ COCHES (procedurales) ═════════════════════════
public static class CarBuilder
{
    public static Transform Build(Transform parent, bool player)
    {
        var root = U.Empty(parent, player ? "ArivelleCar" : "BlackCar", Vector3.zero).transform; var body = Pal.Lit(player ? Pal.H("#3A1F55") : Pal.H("#14091C"), 0.85f); var trim = Pal.Glow(Pal.PinkHot, 1.8f);
        U.Box(root, new Vector3(0, 0.55f, 0), new Vector3(1.95f, 0.5f, 4.2f), body, false); U.Box(root, new Vector3(0, 0.9f, 1.25f), new Vector3(1.7f, 0.3f, 1.5f), body, false); U.Box(root, new Vector3(0, 0.85f, -1.3f), new Vector3(1.8f, 0.3f, 1.2f), body, false);
        U.Box(root, new Vector3(0, 0.82f, 0.05f), new Vector3(1.75f, 0.12f, 1.3f), Pal.Lit(Pal.H("#241334"), 0.6f), false);   // asiento / cabina abierta
        U.Box(root, new Vector3(0, 1.12f, 0.8f), new Vector3(1.6f, 0.5f, 0.06f), Pal.Glass(new Color(0.8f, 0.7f, 1f, 0.28f)), false).transform.localRotation = Quaternion.Euler(-22, 0, 0);
        U.Box(root, new Vector3(0, 0.62f, 2.12f), new Vector3(1.9f, 0.06f, 0.06f), trim, false); U.Box(root, new Vector3(-0.98f, 0.62f, 0), new Vector3(0.05f, 0.06f, 4.1f), trim, false); U.Box(root, new Vector3(0.98f, 0.62f, 0), new Vector3(0.05f, 0.06f, 4.1f), trim, false);
        U.Box(root, new Vector3(0, 1.2f, -1.9f), new Vector3(1.8f, 0.08f, 0.45f), body, false); U.Box(root, new Vector3(-0.7f, 1.0f, -1.9f), new Vector3(0.06f, 0.4f, 0.3f), body, false); U.Box(root, new Vector3(0.7f, 1.0f, -1.9f), new Vector3(0.06f, 0.4f, 0.3f), body, false);
        U.Box(root, new Vector3(-0.05f, 1.06f, 1.9f), new Vector3(0.1f, 0.05f, 0.1f), Pal.Lit(Pal.PinkHot, 0.5f), false); U.Box(root, new Vector3(0.1f, 1.06f, 1.9f), new Vector3(0.1f, 0.05f, 0.1f), Pal.Lit(Pal.PinkHot, 0.5f), false);   // moño en el capó
        for (int i = 0; i < 4; i++) { var w = U.Cyl(root, new Vector3(i % 2 == 0 ? -0.95f : 0.95f, 0.38f, i < 2 ? 1.3f : -1.3f), 0.38f, 0.3f, Pal.Lit(Pal.H("#0D0912"), 0.4f), false); w.name = "wheel" + i; w.transform.localRotation = Quaternion.Euler(0, 0, 90); U.Cyl(w.transform, new Vector3(0, i % 2 == 0 ? -0.55f : 0.55f, 0), 0.25f, 0.1f, Pal.Glow(Pal.Lav, 1.2f), false); }
        for (int s = -1; s <= 1; s += 2) { U.Sph(root, new Vector3(s * 0.7f, 0.65f, 2.1f), 0.14f, Pal.Glow(Pal.H("#FFEFFA"), 3f)); U.Box(root, new Vector3(s * 0.75f, 0.7f, -2.1f), new Vector3(0.35f, 0.12f, 0.05f), Pal.Glow(Pal.H("#FF2A55"), 2.4f), false); }
        var wheel = U.Cyl(root, new Vector3(0, 1.08f, 0.55f), 0.2f, 0.04f, Pal.Lit(Pal.H("#E8C77A"), 0.7f), false); wheel.name = "steer"; wheel.transform.localRotation = Quaternion.Euler(-60, 0, 0);
        if (player)
        {
            var bc = root.gameObject.AddComponent<BoxCollider>(); bc.size = new Vector3(1.9f, 0.9f, 4.1f); bc.center = new Vector3(0, 0.45f, 0);
            for (int s = -1; s <= 1; s += 2) { var l = U.Lamp(root, new Vector3(s * 0.7f, 0.8f, 2.2f), Pal.H("#FFEFFA"), 5f, 45f, LightType.Spot); l.spotAngle = 55; l.transform.localRotation = Quaternion.Euler(6, 0, 0); }
        }
        return root;
    }
    public static Transform Taxi(Transform parent)
    {
        var r = U.Empty(parent, "taxi", Vector3.zero).transform; var y = Pal.Lit(Pal.H("#F2C94C"), 0.7f);
        U.Box(r, new Vector3(0, 0.6f, 0), new Vector3(2f, 0.8f, 4.4f), y, false); U.Box(r, new Vector3(0, 1.3f, -0.2f), new Vector3(1.7f, 0.65f, 2.2f), y, false); U.Box(r, new Vector3(0, 1.32f, -0.2f), new Vector3(1.75f, 0.4f, 2.0f), Pal.Lit(Pal.H("#1A1228"), 0.9f), false);
        U.Box(r, new Vector3(0, 1.75f, -0.2f), new Vector3(0.6f, 0.2f, 0.3f), Pal.Glow(Pal.H("#FFF3B0"), 2f), false); for (int i = 0; i < 4; i++) U.Cyl(r, new Vector3(i % 2 == 0 ? -1f : 1f, 0.35f, i < 2 ? 1.3f : -1.3f), 0.35f, 0.25f, Pal.Lit(Pal.Black), false).transform.localRotation = Quaternion.Euler(0, 0, 90);
        return r;
    }
}

// ═════════════════════════ VEHÍCULO (arcade) ═════════════════════════
public class VehicleController : MonoBehaviour
{
    public Rigidbody rb; public bool control; public float maxSpeed = 36f, accel = 24f, brakeF = 42f; public float yaw; public bool ai; public float aiSteer; public float Speed, steer; public bool drifting, grounded;
    float f, l, driftT, boostT, stuckT, pushT, contactT, prevF; Vector3 contactN = Vector3.up, upSm = Vector3.up; public Humanoid driver; Transform[] wheels = new Transform[4]; Transform steerW; AudioSource engine, skid; float spin;
    public void Init(Transform vis)
    {
        rb = gameObject.AddComponent<Rigidbody>(); rb.mass = 900; rb.constraints = RigidbodyConstraints.FreezeRotation; rb.interpolation = RigidbodyInterpolation.Interpolate; rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; rb.centerOfMass = new Vector3(0, 0.3f, 0);
        var pm = new PhysicsMaterial("YSPSCar"); pm.dynamicFriction = 0f; pm.staticFriction = 0f; pm.bounciness = 0f; pm.frictionCombine = PhysicsMaterialCombine.Minimum; pm.bounceCombine = PhysicsMaterialCombine.Minimum;   // sin fricción: la velocidad la controla el script (con fricción el coche no arrancaba)
        foreach (var cc in GetComponentsInChildren<Collider>()) cc.sharedMaterial = pm;
        for (int i = 0; i < 4; i++) wheels[i] = vis.Find("wheel" + i); steerW = vis.Find("steer");
        engine = AudioManager.I.Loop("engine", transform, 0.0f); skid = AudioManager.I.Loop("drift", transform, 0f);
    }
    void OnCollisionStay(Collision c)
    {
        for (int i = 0; i < c.contactCount; i++) { var nn = c.GetContact(i).normal; if (nn.y < 0.6f) { contactN = nn; contactT = 0.25f; } }   // solo paredes/obstáculos, no el suelo
    }
    public void Slow(float k) { f *= k; if (rb) rb.linearVelocity *= k; boostT = 0; }
    public void AddBoost(float s) { boostT = s; AudioManager.I.Sfx("boost", 0.8f); }
    public void SetState(Vector3 pos, float yawDeg, float speed) { rb.position = pos; transform.position = pos; yaw = yawDeg; f = speed; l = 0; rb.linearVelocity = Quaternion.Euler(0, yawDeg, 0) * Vector3.forward * speed; upSm = Vector3.up; transform.rotation = Quaternion.Euler(0, yawDeg, 0); }
    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime; bool th = control && (ai || Inp.Held(K.W) || Inp.Held(K.Up)), br = control && (Inp.Held(K.S) || Inp.Held(K.Down)), dr = control && Inp.Held(K.Space);
        steer = control ? (ai ? aiSteer : (Inp.Held(K.D) || Inp.Held(K.Right) ? 1f : 0f) - (Inp.Held(K.A) || Inp.Held(K.Left) ? 1f : 0f)) : 0f; boostT -= dt;
        grounded = Physics.Raycast(transform.position + Vector3.up * 1f, Vector3.down, out var hit, 3.0f, ~0, QueryTriggerInteraction.Ignore); Vector3 n = grounded ? hit.normal : Vector3.up;
        Vector3 fwd = Vector3.ProjectOnPlane(Quaternion.Euler(0, yaw, 0) * Vector3.forward, n).normalized, right = Vector3.Cross(n, fwd);
        Vector3 v = rb.linearVelocity; float top = maxSpeed + (boostT > 0 ? 10 : 0);
        if (grounded)
        {
            f = Vector3.Dot(v, fwd); l = Vector3.Dot(v, right);
            if (th) f += (accel * (f < 6f ? 1.7f : 1f) + (boostT > 0 ? 30 : 0)) * dt * Mathf.Clamp01(1.2f - f / (top + 4));   // arranque con empuje
            else if (!br) { f = Mathf.MoveTowards(f, 0f, (Mathf.Abs(f) > 9f ? 6f : 13f) * dt); if (Mathf.Abs(f) < 0.5f) f = 0f; }   // mantiene el impulso un rato y luego se detiene sin retroceder                           // soltar = el auto se detiene donde estás, sin irse hacia atrás
            if (br) f -= (f > 1 ? brakeF : accel * 0.5f) * dt; f = Mathf.Clamp(f, -10f, top);
            drifting = dr && Mathf.Abs(steer) > 0.2f && f > 14f;
            float rate = steer * (1.75f + (drifting ? 1.0f : 0f)) * Mathf.Clamp01(Mathf.Abs(f) / 7f) * Mathf.Sign(f) * (1f - 0.3f * Mathf.Abs(f) / maxSpeed); yaw += rate * Mathf.Rad2Deg * dt;
            l *= Mathf.Exp(-(drifting ? 1.5f : 7.5f) * dt);
            if (drifting) driftT += dt; else { if (driftT > 1.0f) AddBoost(1.1f); driftT = 0; }
            if (contactT > 0 && th) { Vector3 t1 = Vector3.Cross(Vector3.up, contactN); if (Vector3.Dot(t1, fwd) < 0) t1 = -t1; yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(t1.x, t1.z) * Mathf.Rad2Deg, 85f * dt); f = Mathf.Max(f, Mathf.Min(top * 0.55f, prevF * 0.96f)); }   // al rozar una pared el auto se alinea y resbala sin perder fuerza
            prevF = f;
            rb.linearVelocity = fwd * f + right * l - n * 3f;
            // anti-atasco: si aceleras pero estás pegado a algo, el auto se despega solo hacia atrás-afuera y sigue
            contactT -= dt; if (th && contactT > 0 && rb.linearVelocity.magnitude < 1.4f) stuckT += dt; else if (!th || contactT <= 0) stuckT = 0;
            if (stuckT > 0.35f) { stuckT = 0; pushT = 0.4f; }
            if (pushT > 0) { pushT -= dt; Vector3 away = Vector3.ProjectOnPlane(contactN, n); if (away.sqrMagnitude < 0.01f) away = -fwd; away.Normalize(); f = Mathf.Max(f, 3f); rb.linearVelocity = away * 6f + fwd * 3f - n * 3f; yaw += Vector3.SignedAngle(fwd, away, n) * 0.04f; }
        }
        else { yaw += steer * 0.8f * Mathf.Rad2Deg * dt * 0.5f; drifting = false; }
        upSm = Vector3.Slerp(upSm, grounded ? n : Vector3.up, 7f * dt);
        rb.MoveRotation(Quaternion.LookRotation(Vector3.ProjectOnPlane(Quaternion.Euler(0, yaw, 0) * Vector3.forward, upSm), upSm)); Speed = rb.linearVelocity.magnitude;
    }
    void Update()
    {
        spin += f * Time.deltaTime / 0.38f * Mathf.Rad2Deg;
        for (int i = 0; i < 4; i++) if (wheels[i]) { var e = new Vector3(spin, i < 2 ? steer * 25f : 0, 90); wheels[i].localRotation = Quaternion.Euler(0, i < 2 ? steer * 25f : 0, 90) * Quaternion.Euler(0, spin, 0); }
        if (steerW) steerW.localRotation = Quaternion.Euler(-60, 0, -steer * 80f);
        if (driver) { driver.steer = steer; }
        if (engine) { engine.volume = Time.timeScale == 0 ? 0 : (0.12f + Mathf.Clamp01(Speed / 40f) * 0.3f) * GameController.I.VolSfx; engine.pitch = 0.6f + Speed / 38f; }
        if (skid) skid.volume = Time.timeScale == 0 ? 0 : (drifting ? 0.4f : 0f) * GameController.I.VolSfx;
    }
}

public class BoostPad : MonoBehaviour { void OnTriggerEnter(Collider c) { var v = c.GetComponentInParent<VehicleController>(); if (v) v.AddBoost(1.4f); } }
