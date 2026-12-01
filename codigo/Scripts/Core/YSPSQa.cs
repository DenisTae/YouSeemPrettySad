using System.Collections;
using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>Banderas de prueba (solo las usa el QA del editor).</summary>
public static class YSPSDebug { public static bool God; }

#if UNITY_EDITOR

/// <summary>Solo editor: ejecuta una receta (Lk = cargar capítulo k, wN = esperar N s, sNombre = captura, god, metro, life, puzzle) y guarda capturas en Shots/.</summary>
public class YSPSQa : MonoBehaviour
{
    const string KSpec = "ysps_qa_spec";

    [MenuItem("YSPS/QA · Niveles 2-5")] static void A() { Go("L2,w5,s_a,w6,s_b,L3,w5,s_a,w6,s_b,w8,s_c,L4,god,w5,s_a,w6,s_b,L5,w5,s_a,w6,s_b,w8,s_c"); }
    [MenuItem("YSPS/QA · Metro (STUPID SONG)")] static void B() { Go("L4,god,w6,metro,w4,s_m1,w4,s_m2,w5,s_m3,w5,s_m4"); }
    [MenuItem("YSPS/QA · Recuerdo al perder vida")] static void C() { Go("L5,w9,life,w0.35,s_f1,w0.6,s_f2,w1.5,s_f3,w3,s_f4,L3,w9,life,w0.4,s_g1,w1,s_g2"); }
    [MenuItem("YSPS/QA · Rompecabezas")] static void D() { Go("L2,w6,puzzle,w3,s_p1,w10,s_p2"); }
    [MenuItem("YSPS/QA · Prólogo y menú")] static void E() { Go("L0,w4,s_a,L1,w6,s_a,w6,s_b"); }
    [MenuItem("YSPS/QA · Música y transición")] static void F() { Go("L3,w4,log,w9,log,end,w1,log,w1.5,log,w1.5,log,w1.5,log,w1,log,w1.5,log,w2,log,w2,log,w2,log,s_z"); }
    [MenuItem("YSPS/QA · Luces al ritmo")] static void G() { Go("L4,god,w16,log,s_a,w0.11,s_b,w0.11,s_c,w0.11,s_d,w0.11,s_e,w0.11,s_f,w0.11,s_g,w0.11,s_h,w0.11,s_i,w0.11,s_j,w0.11,s_k,w0.11,s_l,L5,w16,log,s_a,w0.11,s_b,w0.11,s_c,w0.11,s_d,w0.11,s_e,w0.11,s_f,w0.11,s_g,w0.11,s_h"); }
    [MenuItem("YSPS/QA · Diario")] static void H() { Go("L1,w4,diary,w1.8,s_a,w1.8,s_b,w1.4,s_c,w1.4,s_d,w1.2,s_e,w1.2,s_f,w1.2,s_g,w1.2,s_h,w1.2,s_i,w1.2,s_j,w1.2,s_k,w1.2,s_l,w1.2,s_m,w1.2,s_n"); }
    static void Go(string spec)
    {
        EditorPrefs.SetString(KSpec, spec);
        Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "../Shots")));
        File.Delete(Path.GetFullPath(Path.Combine(Application.dataPath, "../Shots/qa_done.txt")));
        EditorApplication.isPlaying = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!EditorPrefs.HasKey(KSpec)) return;
        var g = new GameObject("YSPSQa"); DontDestroyOnLoad(g); g.AddComponent<YSPSQa>();
    }

    IEnumerator Start()
    {
        string spec = EditorPrefs.GetString(KSpec); EditorPrefs.DeleteKey(KSpec);
        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Shots"));
        float wait = 0; while (GameController.I == null || !GameController.I.Started) { wait += Time.unscaledDeltaTime; if (wait > 20f) yield break; yield return null; }
        yield return new WaitForSecondsRealtime(2f);
        int lvl = 0; YSPSDebug.God = false;
        foreach (var st in spec.Split(','))
        {
            if (st.StartsWith("L")) { lvl = int.Parse(st.Substring(1)); GameController.I.Load(GameController.Scenes[lvl], true); }
            else if (st.StartsWith("w")) { yield return new WaitForSecondsRealtime(float.Parse(st.Substring(1), System.Globalization.CultureInfo.InvariantCulture)); }
            else if (st.StartsWith("s")) { yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(dir, "qa_L" + lvl + st.Substring(1) + ".png"), 1); yield return null; }
            else if (st == "diary") { var bs = FindAnyObjectByType<BedroomScene>(); if (bs != null) { float tw = 0; while (!bs.QaReady && tw < 150f) { tw += Time.unscaledDeltaTime; yield return null; } bs.SendMessage("QaDiary"); } else Debug.Log("[YSPS-QA] sin BedroomScene"); }
            else if (st == "god") YSPSDebug.God = true;
            else if (st == "metro") { var r = FindAnyObjectByType<RunnerController>(); if (r != null) r.QaMetro(); }
            else if (st == "log") Debug.Log("[YSPS-QA] " + (AudioManager.I != null ? AudioManager.I.Dbg() : "sin AudioManager"));
            else if (st == "end") GameController.I.CompleteChapter();
            else if (st == "life") GameController.I.LoseLife("prueba QA");
            else if (st == "puzzle") { PuzzleRequest.index = 0; PuzzleRequest.additive = false; PuzzleRequest.done = false; new GameObject("PuzzleRoot").AddComponent<MemoryPuzzleManager>(); }
        }
        yield return new WaitForSecondsRealtime(1.5f);
        YSPSDebug.God = false;
        File.WriteAllText(Path.Combine(dir, "qa_done.txt"), System.DateTime.Now.ToString());
        EditorApplication.isPlaying = false;
    }
}
#endif
