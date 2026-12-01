using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Ejecuta Build/cmds.bat (Windows) o Build/cmds.sh (Mac) — publicación del sitio web con git — y guarda la salida en Build/cmds_out.txt.</summary>
public static class YSPSRunBat
{
    [MenuItem("YSPS/Ejecutar Build-cmds.bat")]
    public static void Run()
    {
        string build = Path.GetFullPath(Path.Combine(Application.dataPath, "../Build"));
        bool win = Application.platform == RuntimePlatform.WindowsEditor;
        string script = Path.Combine(build, win ? "cmds.bat" : "cmds.sh");
        if (!File.Exists(script)) { UnityEngine.Debug.LogWarning("YSPS: no existe " + script); return; }
        ProcessStartInfo psi = win ? new ProcessStartInfo("cmd.exe", "/c \"" + script + "\"") : new ProcessStartInfo("/bin/bash", "\"" + script + "\"");
        psi.WorkingDirectory = build; psi.UseShellExecute = false; psi.CreateNoWindow = true;
        psi.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0";
        if (!win) psi.EnvironmentVariables["PATH"] = "/usr/bin:/bin:/usr/local/bin:/opt/homebrew/bin:/Library/Developer/CommandLineTools/usr/bin";
        Process.Start(psi);
        UnityEngine.Debug.Log("YSPS: ejecutando " + script);
    }
}
