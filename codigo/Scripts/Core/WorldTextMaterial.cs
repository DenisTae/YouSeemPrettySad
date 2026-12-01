using UnityEngine;

/// <summary>Material de los textos 3D. Los textos con la letra normal comparten un material; los que usan otra letra (carteles) llevan el suyo.</summary>
public sealed class WorldTextMaterial : MonoBehaviour
{
    static Material shared;
    TextMesh text; Material own;
    public void Init(TextMesh value) { text = value; ApplyFont(); }
    /// <summary>Vuelve a asignar el material según la letra actual del TextMesh (llamar tras cambiar tm.font).</summary>
    public void ApplyFont()
    {
        if (text == null) return;
        if (!shared) shared = new Material(Resources.Load<Shader>("YSPSWorldText"));
        var r = GetComponent<MeshRenderer>();
        if (text.font == U.UIFont) { own = null; shared.mainTexture = text.font.material.mainTexture; r.sharedMaterial = shared; }
        else { own = new Material(shared); own.mainTexture = text.font.material.mainTexture; r.sharedMaterial = own; }
    }
    void OnEnable() { Font.textureRebuilt += Refresh; }
    void OnDisable() { Font.textureRebuilt -= Refresh; }
    void Refresh(Font font)
    {
        if (!text || font != text.font) return;
        if (own != null) own.mainTexture = font.material.mainTexture; else if (shared) shared.mainTexture = font.material.mainTexture;
    }
}
