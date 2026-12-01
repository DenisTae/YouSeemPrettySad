using System.Collections.Generic;
using UnityEngine;

/// <summary>Original, reusable PBR surfaces to replace flat-color procedural blocks.</summary>
public static class YSPSVisuals
{
    static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
    static Mesh roundedCube;

    public static void Enhance(GameObject obj, PrimitiveType primitive, Vector3 dimensions, Material original)
    {
        if (obj == null || original == null) return;
        if (primitive == PrimitiveType.Cylinder)
        {
            var cf = obj.GetComponent<MeshFilter>();
            if (cf != null && Mathf.Max(dimensions.x, Mathf.Max(dimensions.y, dimensions.z)) < 4.5f) cf.sharedMesh = RoundedCylinder();
            return;
        }
        if (primitive != PrimitiveType.Cube) return;
        bool flatFloor = dimensions.x > 2.5f && dimensions.z > 2.5f && dimensions.y < 0.75f;
        bool wall = dimensions.y > 2.2f && (dimensions.x > 3f || dimensions.z > 3f) && Mathf.Min(dimensions.x, dimensions.z) < 1.1f;
        string level = GameController.I != null ? GameController.I.CurrentScene : "";
        string tex = "";
        if (flatFloor || wall)
        {
            if (level == "Bedroom_Prologue") tex = flatFloor ? "SourHearts_Wood" : "SourHearts_Wallpaper";
            else if (level == "Bedroom_Epilogue") tex = flatFloor ? "SourHearts_Wood" : "Epilogue_SoftFloral";
            else if (level == "Level2_TheCure") tex = flatFloor ? "TheCure_HospitalTile" : "TheCure_AgedPlaster";
            else if (level == "Level3_StupidSong") tex = "StupidSong_Stage";
            else if (level == "Level4_CigaretteSmoke") tex = "CigaretteSmoke_Stone";
            else if (level == "Level1_Less") tex = "SourHearts_Wallpaper";
        }
        if (!string.IsNullOrEmpty(tex) && original.mainTexture == null)
        {
            float rx = Mathf.Clamp(Mathf.Max(dimensions.x, dimensions.z) / 3f, 1f, 18f);
            string key = tex + ":" + rx.ToString("F1") + ":" + original.color.ToString();
            if (!cache.TryGetValue(key, out var mat) || mat == null)
            {
                var image = Resources.Load<Texture2D>("Environment/" + tex);
                if (image != null)
                {
                    mat = new Material(Pal.LitShader());
                    mat.color = Color.Lerp(original.color, Color.white, 0.7f);
                    mat.mainTexture = image;
                    mat.mainTextureScale = new Vector2(rx, rx);
                    if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", flatFloor ? 0.25f : 0.16f);
                    cache[key] = mat;
                }
            }
            if (mat != null) obj.GetComponent<Renderer>().sharedMaterial = mat;
        }
        if (!flatFloor && !wall && Mathf.Max(dimensions.x, Mathf.Max(dimensions.y, dimensions.z)) < 4.5f &&
            Mathf.Min(dimensions.x, Mathf.Min(dimensions.y, dimensions.z)) > 0.09f)
        {
            var filter = obj.GetComponent<MeshFilter>();
            if (filter != null) filter.sharedMesh = RoundedBox();
        }
    }

    public static void EnhanceTinted(GameObject obj, Material material)
    {
        if (obj == null || material == null) return;
        Vector3 size = obj.transform.localScale;
        bool floor = size.x > 2.5f && size.z > 2.5f && size.y < 0.75f;
        bool wall = size.y > 2.2f && (size.x > 3f || size.z > 3f) && Mathf.Min(size.x, size.z) < 1.1f;
        if (!floor && !wall) return;
        string scene = GameController.I != null ? GameController.I.CurrentScene : "";
        string name = scene == "Bedroom_Epilogue" ? (floor ? "SourHearts_Wood" : "Epilogue_SoftFloral") :
            (floor ? "SourHearts_Wood" : "SourHearts_Wallpaper");
        Texture2D tex = Resources.Load<Texture2D>("Environment/" + name);
        if (tex != null)
        {
            tex.wrapMode = TextureWrapMode.Repeat;
            material.mainTexture = tex;
            material.mainTextureScale = Vector2.one * Mathf.Clamp(Mathf.Max(size.x, size.z) / 3f, 1f, 8f);
        }
    }

    static Mesh roundedCyl;
    // Cilindro con bordes biselados y ligera cintura (deja de verse como figura geométrica pura)
    static Mesh RoundedCylinder()
    {
        if (roundedCyl != null) return roundedCyl;
        Vector2[] prof = { new Vector2(0f, 1f), new Vector2(.40f, 1f), new Vector2(.47f, .93f), new Vector2(.5f, .78f), new Vector2(.49f, 0f),
                           new Vector2(.5f, -.78f), new Vector2(.47f, -.93f), new Vector2(.40f, -1f), new Vector2(0f, -1f) };
        const int seg = 24; var pos = new List<Vector3>(); var nor = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        for (int i = 0; i < prof.Length; i++)
        {
            Vector2 a = prof[Mathf.Max(i - 1, 0)], b = prof[Mathf.Min(i + 1, prof.Length - 1)];
            Vector2 tg = (b - a).normalized; Vector2 n2 = new Vector2(tg.y, -tg.x);
            for (int j = 0; j <= seg; j++)
            {
                float ang = j / (float)seg * Mathf.PI * 2f; float c = Mathf.Cos(ang), s = Mathf.Sin(ang);
                pos.Add(new Vector3(prof[i].x * c, prof[i].y, prof[i].x * s));
                nor.Add(new Vector3(n2.x * c, n2.y, n2.x * s).normalized);
                uv.Add(new Vector2(j / (float)seg, (prof[i].y + 1f) * .5f));
            }
        }
        for (int i = 0; i < prof.Length - 1; i++) for (int j = 0; j < seg; j++)
        {
            int a0 = i * (seg + 1) + j, b0 = a0 + 1, c0 = a0 + seg + 1, d0 = c0 + 1;
            tri.Add(a0); tri.Add(b0); tri.Add(c0); tri.Add(b0); tri.Add(d0); tri.Add(c0);
        }
        roundedCyl = new Mesh { name = "YSPS_Rounded_Cylinder" };
        roundedCyl.SetVertices(pos); roundedCyl.SetNormals(nor); roundedCyl.SetUVs(0, uv); roundedCyl.SetTriangles(tri, 0);
        roundedCyl.RecalculateBounds(); return roundedCyl;
    }

    static Mesh RoundedBox()
    {
        if (roundedCube != null) return roundedCube;
        const int divisions = 4; const float radius = 0.045f;
        var positions = new List<Vector3>(); var normals = new List<Vector3>();
        var uvs = new List<Vector2>(); var tris = new List<int>();
        Vector3[] ns = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        Vector3[] us = { Vector3.back, Vector3.forward, Vector3.right, Vector3.right, Vector3.right, Vector3.left };
        Vector3[] vs = { Vector3.up, Vector3.up, Vector3.back, Vector3.forward, Vector3.up, Vector3.up };
        for (int face = 0; face < 6; face++)
        {
            int offset = positions.Count;
            for (int y = 0; y <= divisions; ++y) for (int x = 0; x <= divisions; ++x)
            {
                float u = x / (float)divisions, v = y / (float)divisions;
                Vector3 cube = ns[face] * .5f + us[face] * (u - .5f) + vs[face] * (v - .5f);
                Vector3 inside = new Vector3(Mathf.Clamp(cube.x, -.5f + radius, .5f - radius),
                    Mathf.Clamp(cube.y, -.5f + radius, .5f - radius), Mathf.Clamp(cube.z, -.5f + radius, .5f - radius));
                Vector3 n = (cube - inside).normalized;
                positions.Add(inside + n * radius); normals.Add(n); uvs.Add(new Vector2(u, v));
            }
            for (int y = 0; y < divisions; ++y) for (int x = 0; x < divisions; ++x)
            {
                int a = offset + y * (divisions + 1) + x;
                int b = a + 1, c = a + divisions + 1, d = c + 1;
                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(b); tris.Add(d); tris.Add(c);
            }
        }
        roundedCube = new Mesh { name = "YSPS_Rounded_Props" };
        roundedCube.SetVertices(positions); roundedCube.SetNormals(normals); roundedCube.SetUVs(0, uvs); roundedCube.SetTriangles(tris, 0);
        roundedCube.RecalculateBounds(); return roundedCube;
    }
}
