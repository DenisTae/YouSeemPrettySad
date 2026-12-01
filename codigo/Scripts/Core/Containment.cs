using UnityEngine;

/// <summary>
/// Red de seguridad para TODOS los niveles: si por cualquier motivo (física, salto, ranura) la jugadora sale de los límites
/// del escenario o cae al vacío, vuelve al último punto seguro. Se suma a las paredes/colisiones propias de cada nivel.
/// </summary>
public class Containment : MonoBehaviour
{
    public Bounds area; public Transform target; public float floorY = -4f; Vector3 safe; float t; CharacterController cc; Rigidbody rb;
    public static Containment Attach(Transform who, Bounds area, float floorY = -4f)
    {
        var c = who.gameObject.AddComponent<Containment>(); c.target = who; c.area = area; c.floorY = floorY; c.safe = who.position; c.cc = who.GetComponent<CharacterController>(); c.rb = who.GetComponent<Rigidbody>(); return c;
    }
    void LateUpdate()
    {
        if (target == null) { Destroy(this); return; }
        Vector3 p = target.position;
        if (area.Contains(new Vector3(p.x, area.center.y, p.z)) && p.y > floorY)
        {
            t -= Time.deltaTime; if (t <= 0) { t = 0.4f; if (cc == null || cc.isGrounded || rb != null) safe = p; }
            return;
        }
        Vector3 q = new Vector3(Mathf.Clamp(p.x, area.min.x, area.max.x), p.y, Mathf.Clamp(p.z, area.min.z, area.max.z));
        if (p.y <= floorY || (q - p).sqrMagnitude > 25f) q = safe + Vector3.up * 0.1f;
        if (cc != null) { cc.enabled = false; target.position = q; cc.enabled = true; }
        else { target.position = q; if (rb != null) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; } }
    }
}
