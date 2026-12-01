#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Atajos de desarrollo: fija el capítulo y luego pulsa "Continuar" en el menú.</summary>
public static class YSPSDebug
{
    static void Set(int n) { PlayerPrefs.SetInt("ysps_progress", n); PlayerPrefs.Save(); Debug.Log("YSPS: progreso = " + n + " (pulsa Continuar en el menú)"); }
    [MenuItem("YSPS/Capítulo/1 Prólogo")] static void C1() { Set(1); }
    [MenuItem("YSPS/Capítulo/2 LESS")] static void C2() { Set(2); }
    [MenuItem("YSPS/Capítulo/3 THE CURE")] static void C3() { Set(3); }
    [MenuItem("YSPS/Capítulo/4 STUPID SONG")] static void C4() { Set(4); }
    [MenuItem("YSPS/Capítulo/5 CIGARETTE SMOKE")] static void C5() { Set(5); }
    [MenuItem("YSPS/Capítulo/6 Epílogo")] static void C6() { Set(6); }
    [MenuItem("YSPS/Exportar recuerdos a PNG")] static void ExportMem()
    {
        var dir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.dataPath), "Memorias"); System.IO.Directory.CreateDirectory(dir); YSPSMemories.Reset();
        for (int i = 0; i < YSPSMemories.Count; i++) System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, "recuerdo_" + i + ".png"), YSPSMemories.Get(i).EncodeToPNG());
        Debug.Log("YSPS: recuerdos exportados a " + dir);
    }
    [MenuItem("YSPS/Probar pérdida de vida (recuerdo)")] static void Lose() { if (Application.isPlaying && GameController.I != null) GameController.I.LoseLife("prueba"); else Debug.Log("YSPS: entra en Play primero"); }
}
#endif
