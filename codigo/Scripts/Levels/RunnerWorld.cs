using System.Collections.Generic;
using UnityEngine;

/// <summary>Escenarios del nivel 3: calle de Nueva York de noche con pantallas gigantes, el túnel del metro y la estación (andén morado con tren rosa).</summary>
public static class RNWorld
{
    static bool init;
    static Material road, walk, dark, glowPink, glowCyan, glowAmber, glowMint, glowWhite, glowMag, steelM, lineM, wallTile, floorTile, tactileM, trainPink, trainYel, trainWin, trainDoor, doorGlow, ribM, benchM, stickerM, skinM;
    static readonly Dictionary<string, Material> sprites = new Dictionary<string, Material>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { init = false; sprites.Clear(); }
    static readonly string[] Hex = { "#FF5FB8", "#7FE3FF", "#FFB86B", "#B58CFF", "#7DFFB5", "#FF8FC6" };

    static void Init()
    {
        if (init && road != null && dark != null) return; init = true;
        road = Pal.Textured(RNTex.Road(), 0.9f, new Vector2(3, 12)); walk = Pal.Textured(RNTex.Sidewalk(), 0.6f, new Vector2(3, 14)); dark = Pal.Lit(Pal.H("#120C1A"), 0.7f);
        glowPink = Pal.Glow(Pal.H("#FF4FB0"), 1.15f); glowCyan = Pal.Glow(Pal.H("#5FD8FF"), 1.1f); glowAmber = Pal.Glow(Pal.H("#FF9A4A"), 0.9f); glowMint = Pal.Glow(Pal.H("#5CF0A0"), 1.1f); glowWhite = Pal.Glow(Pal.H("#F7F2FF"), 2.2f); glowMag = Pal.Glow(Pal.H("#FF2FD0"), 1.3f);
        steelM = Pal.Lit(Pal.H("#5A5470"), 0.8f); lineM = Pal.Lit(Pal.Cream * 0.9f, 0.3f);
        wallTile = Pal.Textured(RNTex.Tile("wall", Pal.H("#A765C2"), Pal.H("#5E3A7A")), 0.82f, new Vector2(12, 3), 0.14f); floorTile = Pal.Textured(RNTex.Tile("floor", Pal.H("#5A3470"), Pal.H("#2D1A3A")), 0.85f, new Vector2(8, 16), 0.1f);
        tactileM = Pal.Textured(RNTex.Tactile(), 0.5f, new Vector2(1.5f, 50), 0.15f);
        trainPink = Pal.Lit(Pal.H("#F2A8C8"), 0.72f, 0.12f); trainYel = Pal.Lit(Pal.H("#E8C55A"), 0.6f, 0.1f); trainWin = Pal.Glow(Pal.H("#B9A0F5"), 0.75f); trainDoor = Pal.Lit(Pal.H("#F9C4DD"), 0.7f, 0.1f); doorGlow = Pal.Glow(Pal.H("#4CE890"), 1.0f);
        ribM = Pal.Lit(Pal.H("#4D2A66"), 0.5f); benchM = Pal.Lit(Pal.H("#2A1B3A"), 0.5f); stickerM = Pal.Lit(Pal.H("#2EA05A"), 0.4f, 0.3f); skinM = Pal.Lit(Pal.H("#E8C8B0"), 0.4f);
    }
    static Material Spr(string hex, float a)
    {
        string k = hex + a.ToString("F2"); if (sprites.TryGetValue(k, out var m) && m != null) return m;
        var c = Pal.H(hex); c.a = a; m = Pal.Sprite(RNTex.Streak(hex), c); sprites[k] = m; return m;
    }
    static Material Puddle(string hex, float a)
    {
        string k = "p" + hex + a.ToString("F2"); if (sprites.TryGetValue(k, out var m) && m != null) return m;
        var c = Pal.H(hex); c.a = a; m = Pal.Sprite(RNTex.Dot(), c); sprites[k] = m; return m;
    }

    // ───────────────── pantallas ─────────────────
    static void Frame(Transform g, float w, float h, Material m, float z)
    {
        U.Box(g, new Vector3(0, h / 2 + 0.2f, z), new Vector3(w + 0.55f, 0.16f, 0.12f), m, false); U.Box(g, new Vector3(0, -h / 2 - 0.2f, z), new Vector3(w + 0.55f, 0.16f, 0.12f), m, false);
        U.Box(g, new Vector3(w / 2 + 0.2f, 0, z), new Vector3(0.16f, h + 0.55f, 0.12f), m, false); U.Box(g, new Vector3(-w / 2 - 0.2f, 0, z), new Vector3(0.16f, h + 0.55f, 0.12f), m, false);
    }
    /// <summary>Pantalla gigante pegada a una pared (side +1 = edificio a la derecha, mira hacia -X).</summary>
    public static void Billboard(Transform p, Vector3 pos, float w, float h, int side, Texture2D tex, Material frame, List<Texture2D> cycle = null)
    {
        var g = U.Empty(p, "screen", pos); g.transform.localRotation = Quaternion.Euler(0, side > 0 ? 90 : -90, 0);
        U.Box(g.transform, new Vector3(0, 0, 0.14f), new Vector3(w + 0.5f, h + 0.5f, 0.26f), dark, false);
        var q = U.Quad(g.transform, new Vector3(0, 0, -0.02f), new Vector2(w, h), RNTex.ScreenMat(tex), Quaternion.identity); Frame(g.transform, w, h, frame, -0.04f);
        if (cycle != null) { var s = q.AddComponent<RNScreen>(); s.rend = q.GetComponent<Renderer>(); s.texs = cycle; s.period = 2.6f + Random.value * 2.2f; }
    }

    // ───────────────── calle ─────────────────
    static void Ped(Transform p, Vector3 pos, System.Random r)
    {
        var cols = new[] { "#1B1426", "#2A1B3A", "#3B2350", "#201830" }; var um = new[] { "#FF5FB8", "#7FE3FF", "#B58CFF", "#FFB86B", "#1A1426" }; var g = U.Empty(p, "ped", pos);
        var body = Pal.Lit(Pal.H(cols[r.Next(cols.Length)]), 0.3f); U.Cyl(g.transform, new Vector3(0, 0.85f, 0), 0.2f, 1.3f, body, false); U.Sph(g.transform, new Vector3(0, 1.62f, 0), 0.14f, skinM, false);
        if (r.NextDouble() < 0.7)
        {
            var um1 = Pal.Lit(Pal.H(um[r.Next(um.Length)]), 0.5f, 0.12f); U.Cyl(g.transform, new Vector3(0.12f, 1.75f, 0), 0.015f, 0.9f, steelM, false);
            var c = U.Sph(g.transform, new Vector3(0.12f, 2.2f, 0), 0.5f, um1, false); c.transform.localScale = new Vector3(1.1f, 0.36f, 1.1f);
        }
    }
    static void Steam(Transform p, Vector3 pos)
    {
        U.Cyl(p, pos + new Vector3(0, 0.02f, 0), 0.38f, 0.04f, Pal.Lit(Pal.H("#2A2036"), 0.6f), false);
        var go = U.Empty(p, "steam", pos); var ps = go.AddComponent<ParticleSystem>(); var m = ps.main; m.loop = true; m.startLifetime = 3.2f; m.startSpeed = 1.1f; m.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.8f); m.maxParticles = 30; m.startColor = new Color(1f, 0.85f, 0.95f, 0.16f); m.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = ps.emission; em.rateOverTime = 7; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 9f; sh.radius = 0.25f; sh.rotation = new Vector3(-90, 0, 0);
        var col = ps.colorOverLifetime; col.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.25f), new GradientAlphaKey(0, 1) }); col.color = gr;
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Pal.Sprite(RNTex.Dot(), Color.white);
    }

    public static Transform StreetChunk(Transform world, int c, System.Random rnd, YSPSScenery.NycKit kit, Material[] win)
    {
        Init(); var ch = new GameObject("chunk").transform; ch.SetParent(world, false); var scr = RNTex.Screens(); var frames = new[] { glowPink, glowCyan, glowAmber, glowMag };
        // calzada mojada, aceras y bordes de neón
        U.Box(ch, new Vector3(0, -0.1f, 20), new Vector3(8.6f, 0.2f, 40), road, false); U.Box(ch, new Vector3(-6.2f, 0, 20), new Vector3(3.6f, 0.4f, 40), walk, false); U.Box(ch, new Vector3(6.2f, 0, 20), new Vector3(3.6f, 0.4f, 40), walk, false);
        U.Box(ch, new Vector3(-4.38f, 0.22f, 20), new Vector3(0.07f, 0.05f, 40), c % 2 == 0 ? glowPink : glowCyan, false); U.Box(ch, new Vector3(4.38f, 0.22f, 20), new Vector3(0.07f, 0.05f, 40), c % 2 == 0 ? glowCyan : glowPink, false);
        for (int b = 0; b < 2; b++) for (int i = 0; i < 5; i++) U.Box(ch, new Vector3((b == 0 ? -1 : 1) * 1.3f, 0.02f, 4 + i * 8), new Vector3(0.12f, 0.02f, 2.2f), lineM, false);
        // reflejos de neón en el asfalto mojado y charcos
        for (int i = 0; i < 8; i++) { string hx = Hex[rnd.Next(Hex.Length)]; U.Quad(ch, new Vector3((float)(rnd.NextDouble() * 8 - 4), 0.025f, 3 + (float)rnd.NextDouble() * 34), new Vector2(0.9f + (float)rnd.NextDouble() * 1.4f, 7 + (float)rnd.NextDouble() * 15), Spr(hx, 0.22f + (float)rnd.NextDouble() * 0.2f), Quaternion.Euler(90, 0, 0)); }
        for (int p = 0; p < 4; p++) U.Quad(ch, new Vector3((float)(rnd.NextDouble() * 7 - 3.5f), 0.03f, 4 + (float)rnd.NextDouble() * 32), new Vector2(2.4f + (float)rnd.NextDouble() * 2.2f, 3.5f), Puddle(Hex[rnd.Next(Hex.Length)], 0.3f), Quaternion.Euler(90, 0, 0));
        // edificios con pantallas
        int sideAnim = c % 2 == 0 ? 1 : -1;
        for (int s = -1; s <= 1; s += 2)
        {
            for (int k = 0; k < 3; k++)
            {
                float bw = 9f + (float)rnd.NextDouble() * 4f, h = 26f + (float)rnd.NextDouble() * 46f, zc = 6 + k * 13; var bm = win[rnd.Next(win.Length)];
                var bld = U.Box(ch, new Vector3(s * (8.6f + bw / 2), h / 2, zc), new Vector3(bw, h, 11), bm, false); bld.name = "bld";
                float fx = s * 8.55f;
                // letreros de neón en el borde del tejado y esquina
                U.Box(ch, new Vector3(fx, h + 0.1f, zc), new Vector3(0.3f, 0.18f, 11f), frames[rnd.Next(frames.Length)], false); U.Box(ch, new Vector3(fx, h * 0.5f, zc - 5.4f), new Vector3(0.22f, h, 0.22f), frames[rnd.Next(frames.Length)], false);
                // pantallas gigantes
                int nb = 1 + rnd.Next(2); float y = 7f + (float)rnd.NextDouble() * 5f;
                for (int i = 0; i < nb; i++)
                {
                    var tex = scr[(c * 7 + (s + 1) * 3 + k * 5 + i * 11) % scr.Count]; bool anim = (s == sideAnim && k == 1 && i == 0);
                    Billboard(ch, new Vector3(fx - s * 0.02f, y + i * 11.5f, zc), 7.4f, 9.8f, s, tex, frames[(c + k + i) % frames.Length], anim ? scr : null);
                }
                // escaparates a pie de calle
                var wm = new[] { glowAmber, glowPink, glowCyan }[rnd.Next(3)]; U.Box(ch, new Vector3(fx - s * 0.04f, 1.9f, zc), new Vector3(0.08f, 2.4f, 8.6f), wm, false);
                for (int pl = -1; pl <= 1; pl++) U.Box(ch, new Vector3(fx - s * 0.1f, 1.9f, zc + pl * 3.2f), new Vector3(0.16f, 2.6f, 0.22f), dark, false);
                U.Box(ch, new Vector3(fx - s * 0.5f, 3.35f, zc), new Vector3(1.0f, 0.12f, 9f), Pal.Lit(Pal.H("#2A1B3A"), 0.5f), false);   // toldo
            }
            for (int pd = 0; pd < 3; pd++) Ped(ch, new Vector3(s * (5.2f + (float)rnd.NextDouble() * 2.6f), 0.2f, 3 + (float)rnd.NextDouble() * 34), rnd);
            // farolas
            var lamp = U.Cyl(ch, new Vector3(s * 4.8f, 2.2f, 10 + (c % 2) * 18), 0.08f, 4.4f, steelM, false); lamp.name = "lamp"; U.Sph(ch, new Vector3(s * 4.3f, 4.4f, 10 + (c % 2) * 18), 0.3f, rnd.Next(2) == 0 ? glowPink : glowAmber, false);
        }
        if (c % 2 == 0) { Steam(ch, new Vector3(-4.7f, 0.2f, 14 + (float)rnd.NextDouble() * 10)); } else { Steam(ch, new Vector3(4.7f, 0.2f, 12 + (float)rnd.NextDouble() * 12)); }
        YSPSScenery.NycChunk(ch, kit, rnd, c);
        YSPSCombine.Chunk(ch); return ch;
    }

    /// <summary>Fachada que cierra la calle: solo deja pasar el carril derecho por la boca del metro.</summary>
    public static GameObject Facade(Transform world, float z, YSPSScenery.NycKit kit)
    {
        Init(); var g = U.Empty(world, "facade", new Vector3(0, 0, z)); var T = g.transform; var scr = RNTex.Screens(); var wm = Pal.Textured(Tex.Windows(21, Pal.H("#1C1030"), Pal.H("#FFB6DA"), Pal.H("#C9B3F0")), 0.3f, null, 1.2f); wm.mainTextureScale = new Vector2(3, 3);
        const float x0 = 0.9f, x1 = 4.3f, oh = 4.7f;
        U.Box(T, new Vector3((x0 - 60) / 2, 30, 3), new Vector3(x0 + 60, 60, 6), wm, false); U.Box(T, new Vector3((x1 + 60) / 2, 30, 3), new Vector3(60 - x1, 60, 6), wm, false); U.Box(T, new Vector3((x0 + x1) / 2, oh + (60 - oh) / 2, 3), new Vector3(x1 - x0, 60 - oh, 6), wm, false);
        // marco de neón y rótulo
        U.Box(T, new Vector3(x0 - 0.12f, oh / 2, -0.1f), new Vector3(0.24f, oh + 0.3f, 0.3f), glowMint, false); U.Box(T, new Vector3(x1 + 0.12f, oh / 2, -0.1f), new Vector3(0.24f, oh + 0.3f, 0.3f), glowMint, false); U.Box(T, new Vector3((x0 + x1) / 2, oh + 0.12f, -0.1f), new Vector3(x1 - x0 + 0.5f, 0.24f, 0.3f), glowMint, false);
        Sign(T, "METRO", new Vector3(2.6f, 7.1f, -0.3f), new Vector2(6.2f, 2.0f), Pal.H("#FFF1FA"), Pal.H("#3A1F6B"), Pal.H("#47E08A"), 3.0f);
        Sign(T, "SUBWAY · ENTRA AQUÍ", new Vector3(2.6f, 5.55f, -0.3f), new Vector2(5.6f, 0.9f), Pal.H("#3A1F6B"), Pal.H("#FFF1FA"), Pal.H("#47E08A"), 0.95f);
        for (int s = -1; s <= 1; s += 2) { U.Cyl(T, new Vector3(2.6f + s * 2.5f, 2.6f, -0.5f), 0.07f, 5.2f, steelM, false); U.Sph(T, new Vector3(2.6f + s * 2.5f, 5.35f, -0.5f), 0.34f, glowMint, false); U.Lamp(T, new Vector3(2.6f + s * 2.5f, 5.2f, -1.2f), Pal.H("#47E08A"), 2.2f, 12f); }
        for (int i = 0; i < 5; i++) U.Box(T, new Vector3((x0 + x1) / 2, 0.02f + i * 0.0f, -1.2f - i * 0.6f), new Vector3(x1 - x0 - 0.3f, 0.03f, 0.08f), Pal.Lit(Pal.H("#6A5E80"), 0.3f), false);
        // pantallas en la fachada
        Billboard(T, new Vector3(-9f, 10f, -0.02f), 8f, 10.6f, 1, scr[3 % scr.Count], glowPink); Billboard(T, new Vector3(-20f, 14f, -0.02f), 8f, 10.6f, 1, scr[8 % scr.Count], glowCyan); Billboard(T, new Vector3(12f, 12f, -0.02f), 8f, 10.6f, 1, scr[6 % scr.Count], glowAmber); Billboard(T, new Vector3(24f, 16f, -0.02f), 8f, 10.6f, 1, scr[9 % scr.Count], glowMag);
        foreach (Transform t in T) if (t.name == "screen") t.localRotation = Quaternion.identity;
        // interior del túnel
        var tm = Pal.Lit(Pal.H("#2B1A3A"), 0.6f); U.Box(T, new Vector3(2.6f, -0.1f, 12f), new Vector3(3.5f, 0.2f, 24f), tm, false); U.Box(T, new Vector3(2.6f, 4.9f, 12f), new Vector3(3.5f, 0.2f, 24f), tm, false); U.Box(T, new Vector3(x0 - 0.1f, 2.4f, 12f), new Vector3(0.2f, 5f, 24f), wallTile, false); U.Box(T, new Vector3(x1 + 0.1f, 2.4f, 12f), new Vector3(0.2f, 5f, 24f), wallTile, false);
        for (int i = 0; i < 8; i++) { var gm = i % 2 == 0 ? glowMag : glowCyan; U.Box(T, new Vector3(2.6f, 4.75f, 2.5f + i * 3f), new Vector3(1.6f, 0.05f, 0.35f), gm, false); U.Box(T, new Vector3(x0 + 0.02f, 0.5f, 2.5f + i * 3f), new Vector3(0.04f, 0.3f, 0.8f), gm, false); U.Box(T, new Vector3(x1 - 0.02f, 0.5f, 2.5f + i * 3f), new Vector3(0.04f, 0.3f, 0.8f), gm, false); }
        U.Box(T, new Vector3(2.6f, 2.4f, 24f), new Vector3(3.6f, 5f, 0.3f), Pal.Lit(Pal.H("#08040E"), 0.1f), false);
        return g;
    }
    /// <summary>Flechas verdes en el suelo que llevan al carril derecho.</summary>
    public static void TunnelArrows(Transform world, float z)
    {
        Init(); var g = U.Empty(world, "arrows", Vector3.zero).transform;
        for (int i = 0; i < 9; i++) { float zz = z - 14f - i * 7f; for (int s = -1; s <= 1; s += 2) { var b = U.Box(g, new Vector3(2.6f + s * 0.35f, 0.03f, zz), new Vector3(1.0f, 0.03f, 0.16f), glowMint, false); b.transform.localRotation = Quaternion.Euler(0, s * 35f, 0); } }
    }

    static Font signFont;
    /// <summary>Letra gruesa y recta para los carteles (se lee de lejos). En el navegador usa la letra incluida en el juego.</summary>
    static Font SignFont()
    {
        if (signFont != null) return signFont;
        if (Application.platform != RuntimePlatform.WebGLPlayer) { try { signFont = Font.CreateDynamicFontFromOSFont(new[] { "Avenir Next Condensed Heavy", "Arial Rounded MT Bold", "Helvetica Neue Bold", "Arial Bold", "Arial" }, 120); } catch { } }
        if (signFont == null) signFont = U.UIFont; return signFont;
    }
    /// <summary>Cartel de estación: placa con marco neón, franja de color y letras gruesas que se reducen solas para caber.</summary>
    public static GameObject Sign(Transform p, string text, Vector3 pos, Vector2 size, Color plate, Color ink, Color frame, float textSize, Quaternion? rot = null)
    {
        var g = U.Empty(p, "cartel", pos); if (rot.HasValue) g.transform.localRotation = rot.Value; var T = g.transform;
        U.Box(T, new Vector3(0, 0, 0.10f), new Vector3(size.x + 0.34f, size.y + 0.34f, 0.1f), Pal.Glow(frame, 1.7f), false);
        U.Box(T, new Vector3(0, 0, 0.03f), new Vector3(size.x, size.y, 0.12f), Pal.Lit(plate, 0.15f, 0.2f), false);
        U.Box(T, new Vector3(0, -size.y * 0.5f + size.y * 0.09f, -0.04f), new Vector3(size.x * 0.96f, size.y * 0.1f, 0.03f), Pal.Glow(frame, 1.2f), false);   // franja inferior de color
        var lb = U.Label(T, text.ToUpperInvariant(), new Vector3(0, size.y * 0.04f, -0.08f), textSize, ink);
        var sf = SignFont(); sf.RequestCharactersInTexture(lb.text, 120, FontStyle.Bold); lb.font = sf; lb.fontStyle = FontStyle.Bold; lb.fontSize = 120; lb.characterSize = textSize * 0.1f * 64f / 120f; lb.GetComponent<WorldTextMaterial>().ApplyFont();
        var mr = lb.GetComponent<MeshRenderer>(); if (mr != null) { float w = mr.bounds.size.x, h = mr.bounds.size.y; float k = Mathf.Min(1f, size.x * 0.9f / Mathf.Max(0.01f, w), size.y * 0.62f / Mathf.Max(0.01f, h)); lb.transform.localScale = Vector3.one * k; }
        lb.transform.localRotation = Quaternion.identity; return g;
    }

    // ───────────────── estación de metro ─────────────────
    const float XC = -3f, R = 12f;
    public static Transform MetroChunk(Transform parent, int c, System.Random rnd)
    {
        Init(); var ch = new GameObject("metro").transform; ch.SetParent(parent, false); var scr = RNTex.Screens();
        U.Box(ch, new Vector3(0.2f, -0.1f, 20), new Vector3(16.4f, 0.2f, 40), floorTile, false);
        U.Box(ch, new Vector3(-8.5f, 0.015f, 20), new Vector3(1.1f, 0.05f, 40), tactileM, false); U.Box(ch, new Vector3(-7.8f, 0.04f, 20), new Vector3(0.2f, 0.04f, 40), glowMag, false); U.Box(ch, new Vector3(-0.3f, 0.02f, 20), new Vector3(0.05f, 0.02f, 40), Pal.Lit(Pal.H("#C9B3F0"), 0.4f, 0.3f), false);
        // vía y tren rosa
        U.Box(ch, new Vector3(-11.75f, -1.1f, 20), new Vector3(5.6f, 0.2f, 40), dark, false); for (int s = -1; s <= 1; s += 2) U.Box(ch, new Vector3(-11.75f + s * 0.75f, -0.95f, 20), new Vector3(0.12f, 0.12f, 40), steelM, false);
        U.Box(ch, new Vector3(-11.7f, 1.75f, 20), new Vector3(5f, 4.5f, 40), trainPink, false);
        U.Box(ch, new Vector3(-9.16f, 0.15f, 20), new Vector3(0.1f, 0.7f, 40), trainYel, false); U.Box(ch, new Vector3(-9.16f, 3.95f, 20), new Vector3(0.1f, 0.35f, 40), trainYel, false); U.Box(ch, new Vector3(-9.16f, 0.62f, 20), new Vector3(0.12f, 0.05f, 40), glowPink, false);
        for (int i = 0; i < 4; i++)
        {
            float zc = 5 + i * 10;
            U.Box(ch, new Vector3(-9.17f, 2.6f, zc - 3.2f), new Vector3(0.08f, 1.6f, 2.5f), trainWin, false); U.Box(ch, new Vector3(-9.17f, 2.6f, zc + 3.2f), new Vector3(0.08f, 1.6f, 2.5f), trainWin, false);
            U.Box(ch, new Vector3(-9.15f, 1.9f, zc), new Vector3(0.1f, 3.1f, 1.7f), trainDoor, false); U.Box(ch, new Vector3(-9.12f, 1.95f, zc), new Vector3(0.06f, 2.5f, 1.2f), doorGlow, false); U.Box(ch, new Vector3(-9.13f, 3.4f, zc), new Vector3(0.08f, 0.12f, 1.3f), glowAmber, false);
        }
        // vagón: faros redondos y luces de cabina entre coches
        for (int i = 0; i < 4; i++) { U.Box(ch, new Vector3(-9.15f, 3.6f, 10 * i), new Vector3(0.1f, 0.9f, 0.18f), Pal.Lit(Pal.H("#C97FA2"), 0.4f), false); U.Sph(ch, new Vector3(-9.1f, 0.9f, 10 * i + 0.3f), 0.16f, glowWhite, false); }
        // paredes y bóveda
        U.Box(ch, new Vector3(8.8f, 2.4f, 20), new Vector3(0.9f, 4.9f, 40), wallTile, false); U.Box(ch, new Vector3(-14.8f, 2.6f, 20), new Vector3(1.2f, 5.2f, 40), wallTile, false);
        for (int k = 0; k < 12; k++)
        {
            float th = (k + 0.5f) * 15f * Mathf.Deg2Rad; float chord = 2f * R * Mathf.Sin(7.5f * Mathf.Deg2Rad) + 0.35f; var pos = new Vector3(XC + R * Mathf.Cos(th), R * Mathf.Sin(th), 20); var rot = Quaternion.Euler(0, 0, th * Mathf.Rad2Deg + 90f);
            var seg = U.Box(ch, pos, new Vector3(chord, 0.45f, 40), wallTile, false); seg.transform.localRotation = rot;
            for (int rb = 0; rb < 4; rb++) { var rr = U.Box(ch, pos + new Vector3(-Mathf.Cos(th), -Mathf.Sin(th), 0) * 0.28f + new Vector3(0, 0, -15 + rb * 10), new Vector3(chord, 0.3f, 0.5f), ribM, false); rr.transform.localRotation = rot; }
        }
        foreach (var thd in new[] { 24f, 156f })
        {
            float th = thd * Mathf.Deg2Rad; var s = U.Box(ch, new Vector3(XC + (R - 0.3f) * Mathf.Cos(th), (R - 0.3f) * Mathf.Sin(th), 20), new Vector3(0.35f, 0.12f, 40), glowMag, false); s.transform.localRotation = Quaternion.Euler(0, 0, thd + 90f);
        }
        foreach (var thd in new[] { 80f, 100f })
            for (int i = 0; i < 6; i++) { float th = thd * Mathf.Deg2Rad; var s = U.Box(ch, new Vector3(XC + (R - 0.35f) * Mathf.Cos(th), (R - 0.35f) * Mathf.Sin(th), 3.4f + i * 6.6f), new Vector3(0.55f, 0.12f, 3.4f), glowWhite, false); s.transform.localRotation = Quaternion.Euler(0, 0, thd + 90f); }
        // pantalla colgante de llegadas: placa clara con letras oscuras grandes
        { var tx = new[] { "PRÓXIMO · STUPID SONG", "CUIDADO CON EL HUECO", "NUEVA YORK · 11:18", "LÍNEA 4 · OLIVIA" }[c % 4]; var dp = U.Empty(ch, "display", new Vector3(-2.5f, 8.2f, 20));
          Sign(dp.transform, tx, Vector3.zero, new Vector2(6.4f, 1.2f), Pal.H("#FFF1FA"), Pal.H("#3A1F6B"), Pal.H("#FF4FA8"), 0.95f);
          U.Box(dp.transform, new Vector3(-2.6f, 1.6f, 0.1f), new Vector3(0.06f, 2.2f, 0.06f), steelM, false); U.Box(dp.transform, new Vector3(2.6f, 1.6f, 0.1f), new Vector3(0.06f, 2.2f, 0.06f), steelM, false); }
        // carteles en la pared derecha, bancos y pegatinas del suelo
        for (int i = 0; i < 3; i++)
        {
            var tex = scr[(c * 5 + i * 3 + 2) % scr.Count]; var g = U.Empty(ch, "poster", new Vector3(8.3f, 2.5f, 6 + i * 14)); g.transform.localRotation = Quaternion.Euler(0, 90, 0);
            U.Box(g.transform, new Vector3(0, 0, 0.06f), new Vector3(2.9f, 3.9f, 0.1f), dark, false); U.Quad(g.transform, new Vector3(0, 0, -0.01f), new Vector2(2.6f, 3.5f), RNTex.ScreenMat(tex), Quaternion.identity);
        }
        { var rr = Quaternion.Euler(0, 90, 0);
          Sign(ch, c % 2 == 0 ? "ESTACIÓN STUPID SONG" : "NUEVA YORK · LÍNEA 4", new Vector3(8.3f, 3.0f, 13f), new Vector2(5.2f, 1.1f), Pal.H("#FFF1FA"), Pal.H("#3A1F6B"), Pal.H("#C9B3F0"), 0.85f, rr);
          Sign(ch, c % 2 == 0 ? "CUIDADO CON EL HUECO" : "NO PARES", new Vector3(8.3f, 1.2f, 27f), new Vector2(5.2f, 0.9f), Pal.H("#3A1F6B"), Pal.H("#7DFFB5"), Pal.H("#7DFFB5"), 0.8f, rr); }
        for (int i = 0; i < 2; i++) { float zz = 10 + i * 20; U.Box(ch, new Vector3(7.7f, 0.5f, zz), new Vector3(0.7f, 0.1f, 2.4f), benchM, false); U.Box(ch, new Vector3(8.0f, 0.85f, zz), new Vector3(0.1f, 0.7f, 2.4f), benchM, false); U.Box(ch, new Vector3(7.7f, 0.25f, zz - 1f), new Vector3(0.6f, 0.5f, 0.1f), steelM, false); U.Box(ch, new Vector3(7.7f, 0.25f, zz + 1f), new Vector3(0.6f, 0.5f, 0.1f), steelM, false); }
        for (int i = 0; i < 3; i++) { var d = U.Cyl(ch, new Vector3(-5.8f + (float)rnd.NextDouble() * 12f, 0.015f, 4 + i * 13 + (float)rnd.NextDouble() * 4f), 0.55f, 0.02f, stickerM, false); }
        YSPSCombine.Chunk(ch); return ch;
    }
    /// <summary>Muro de luz con la puerta de salida al final del andén.</summary>
    public static void Exit(Transform world, float z)
    {
        Init(); var g = U.Empty(world, "exit", new Vector3(0, 0, z)).transform;
        U.Box(g, new Vector3(0, 5, 0), new Vector3(26, 11, 0.5f), Pal.Glow(Pal.H("#FFE6F4"), 2.6f), false); U.Box(g, new Vector3(0, 3.0f, -0.3f), new Vector3(8f, 6f, 0.2f), glowWhite, false);
        U.Box(g, new Vector3(-4.2f, 3.0f, -0.35f), new Vector3(0.4f, 6.4f, 0.3f), glowPink, false); U.Box(g, new Vector3(4.2f, 3.0f, -0.35f), new Vector3(0.4f, 6.4f, 0.3f), glowPink, false); U.Box(g, new Vector3(0, 6.2f, -0.35f), new Vector3(8.8f, 0.4f, 0.3f), glowPink, false);
        U.Label(g, "SALIDA", new Vector3(0, 8.4f, -0.4f), 3.6f, Pal.H("#2A1240")); U.Lamp(g, new Vector3(0, 3f, -6f), Pal.H("#FFE6F4"), 6f, 30f);
    }

    /// <summary>Rascacielos lejanos con torres rosa fosforito (siguen a la cámara).</summary>
    public static void Skyline(Transform world)
    {
        Init(); var sky = new GameObject("Skyline").AddComponent<SkyFollow>(); sky.transform.SetParent(world, false); var r = new System.Random(19);
        var wall = new[] { Pal.Textured(Tex.Windows(31, Pal.H("#150C28"), Pal.H("#FFB86B"), Pal.H("#FF9BD2")), 0.2f, null, 1.1f), Pal.Textured(Tex.Windows(32, Pal.H("#1A0E33"), Pal.H("#FFE29A"), Pal.H("#C9B3F0")), 0.2f, null, 1.1f) };
        var neon = Pal.Glow(Pal.H("#FF2FB8"), 2.2f);
        for (int i = 0; i < 46; i++)
        {
            float a = i / 46f * Mathf.PI * 2f + (float)r.NextDouble() * 0.05f; float rad = 330f + (float)r.NextDouble() * 40f; float h = 60 + (float)r.NextDouble() * 170; bool pinky = i % 9 == 4;
            var b = U.Box(sky.transform, new Vector3(Mathf.Cos(a) * rad, h / 2 - 70f, Mathf.Sin(a) * rad), new Vector3(24 + (float)r.NextDouble() * 22, h, 24 + (float)r.NextDouble() * 18), pinky ? neon : wall[i % 2], false);
            b.transform.rotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg + 90f, 0);
        }
    }
}
