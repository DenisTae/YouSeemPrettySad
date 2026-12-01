using System.Collections.Generic;
using UnityEngine;

/// <summary>Tipos de casilla del tablero (estilo Mario Party).</summary>
public enum TT { Start, Heart, Star, Broken, Memory, Portal, PortalOut, Eco, Dice, Goal, Used }

public class Tile
{
    public int id; public TT type; public Vector3 pos; public string seg; public int dist = 9999;
    public List<Tile> next = new List<Tile>(); public Tile link;
    public Transform root; public Renderer topR; public Collider col; public bool isNode;
    public bool Fork { get { return next.Count > 1; } }
}

/// <summary>Grafo del tablero: 70 casillas, 6 bifurcaciones y 3 portales. Solo avanza hacia la salida.</summary>
public static class MPMap
{
    public static List<Tile> Tiles = new List<Tile>(); public static Tile Start, Goal;
    static readonly Dictionary<string, Tile> N = new Dictionary<string, Tile>();
    static readonly Dictionary<string, List<Tile>> S = new Dictionary<string, List<Tile>>();
    static readonly Dictionary<string, float> H = new Dictionary<string, float>();

    static Tile Node(string k, float x, float y, float z, TT t)
    {
        var tl = new Tile { id = Tiles.Count, type = t, pos = new Vector3(x, y, z), seg = k, isNode = true }; Tiles.Add(tl); N[k] = tl; H[k] = y; return tl;
    }
    static TT Kind(char c)
    {
        switch (c) { case 's': return TT.Star; case 'b': return TT.Broken; case 'm': return TT.Memory; case 'p': return TT.Portal; case 'q': return TT.PortalOut; case 'e': return TT.Eco; case 'd': return TT.Dice; default: return TT.Heart; }
    }
    static void Seg(string a, string b, float[] mid, string types)
    {
        var pts = new List<Vector2> { new Vector2(N[a].pos.x, N[a].pos.z) };
        for (int i = 0; i + 1 < mid.Length; i += 2) pts.Add(new Vector2(mid[i], mid[i + 1]));
        pts.Add(new Vector2(N[b].pos.x, N[b].pos.z));
        var cum = new List<float> { 0f }; for (int i = 1; i < pts.Count; i++) cum.Add(cum[i - 1] + Vector2.Distance(pts[i - 1], pts[i]));
        float tot = cum[cum.Count - 1]; int n = types.Length; var list = new List<Tile>(); Tile prev = N[a];
        for (int i = 0; i < n; i++)
        {
            float d = tot * (i + 1) / (n + 1); int j = 0; while (j < cum.Count - 2 && cum[j + 1] < d) j++;
            float u = (d - cum[j]) / Mathf.Max(0.001f, cum[j + 1] - cum[j]); Vector2 p = Vector2.Lerp(pts[j], pts[j + 1], u);
            float y = Mathf.Lerp(H[a], H[b], (i + 1f) / (n + 1f)) + Mathf.Sin((i + 1) * 1.7f + tot) * 0.35f;
            var tl = new Tile { id = Tiles.Count, type = Kind(types[i]), pos = new Vector3(p.x, y, p.y), seg = a + b }; Tiles.Add(tl); list.Add(tl);
            prev.next.Add(tl); prev = tl;
        }
        prev.next.Add(N[b]); S[a + b] = list;
    }
    static void Portal(string sa, int ia, string sb, int ib)
    {
        var a = S[sa][ia]; var b = S[sb][ib]; a.type = TT.Portal; b.type = TT.PortalOut; a.link = b;
    }

    public static void Build()
    {
        Tiles = new List<Tile>(); N.Clear(); S.Clear(); H.Clear();
        Start = Node("S", -70, 0f, -34, TT.Start);
        Node("J1", -34, 1.5f, -34, TT.Heart); Node("J2", -12, 4f, -2, TT.Heart); Node("J3", 2, 0.5f, -30, TT.Dice); Node("J4", 26, 3f, 2, TT.Heart);
        Node("J5", 30, -1f, -24, TT.Star); Node("J6", 4, 7f, 28, TT.Star); Goal = Node("F", 54, 9f, 22, TT.Goal);
        Seg("S", "J1", new float[0], "hsdhmh");
        Seg("J1", "J2", new float[] { -30, -22, -22, -10 }, "hsbhpms");
        Seg("J1", "J3", new float[] { -20, -38, -6, -34 }, "hdpbhm");
        Seg("J2", "J4", new float[] { 0, 4, 14, 6 }, "sbeshb");
        Seg("J2", "J6", new float[] { -14, 12, -6, 22 }, "hsdqme");
        Seg("J3", "J5", new float[] { 16, -33 }, "hqsdh");
        Seg("J3", "J4", new float[] { 10, -18, 18, -8 }, "bsdmpeh");
        Seg("J5", "J4", new float[] { 40, -12, 37, -3 }, "hmsdbh");
        Seg("J4", "F", new float[] { 34, 10, 44, 16 }, "sqhmd");
        Seg("J6", "F", new float[] { 20, 34, 36, 32, 46, 30 }, "hsebmdsh");
        Portal("J1J2", 4, "J2J6", 3); Portal("J1J3", 2, "J3J5", 1); Portal("J3J4", 4, "J4F", 1);
        // distancia a la salida (sin portales)
        foreach (var t in Tiles) t.dist = 9999; Goal.dist = 0;
        for (int it = 0; it < 120; it++) { bool ch = false; foreach (var t in Tiles) foreach (var n in t.next) if (n.dist + 1 < t.dist) { t.dist = n.dist + 1; ch = true; } if (!ch) break; }
    }
    public static Vector3 Center { get { return new Vector3(-8f, 2f, -2f); } }
}
