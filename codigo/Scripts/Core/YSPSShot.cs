#if UNITY_EDITOR
using System.IO;
using UnityEngine;

/// <summary>Solo editor: la tecla Insert guarda una captura del juego en la carpeta Shots/ del proyecto (para la web y el tráiler).</summary>
public class YSPSShot : MonoBehaviour
{
    static int n;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<YSPSShot>() != null) return;
        var g = new GameObject("YSPSShot"); DontDestroyOnLoad(g); g.AddComponent<YSPSShot>();
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.insertKey.wasPressedThisFrame)
        {
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Shots")); Directory.CreateDirectory(dir);
            string f = Path.Combine(dir, "shot_" + System.DateTime.Now.ToString("HHmmss") + "_" + (n++) + ".png");
            ScreenCapture.CaptureScreenshot(f, 1);
            Debug.Log("YSPS captura: " + f);
        }
#endif
    }
}
#endif
