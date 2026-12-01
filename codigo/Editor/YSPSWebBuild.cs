using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Exporta el juego para navegador (WebGL) a la carpeta Build/Web del proyecto.</summary>
public static class YSPSWebBuild
{
    [MenuItem("YSPS/Exportar Web (WebGL)")]
    public static void Build()
    {
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Build/Web"));
        if (Directory.Exists(outDir)) Directory.Delete(outDir, true);
        Directory.CreateDirectory(outDir);
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;   // GitHub Pages no envía cabeceras .br/.gz
        PlayerSettings.WebGL.decompressionFallback = true;                       // por eso el propio cargador descomprime
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.nameFilesAsHashes = false;

        // WebGL2 rechaza los dibujos con sombras de luces adicionales (el sampler de sombra recibe una textura normal y la escena sale negra).
        // Para la versión web se apagan solo durante la exportación y después se restauran los valores originales.
        var assets = new List<RenderPipelineAsset>(); var olds = new List<bool>();
        void Add(RenderPipelineAsset a) { if (a != null && !assets.Contains(a)) assets.Add(a); }
        Add(GraphicsSettings.defaultRenderPipeline);
        for (int i = 0; i < QualitySettings.names.Length; i++) Add(QualitySettings.GetRenderPipelineAssetAt(i));
        foreach (var a in assets)
        {
            var so = new SerializedObject(a); var p = so.FindProperty("m_AdditionalLightShadowsSupported");
            if (p == null) { olds.Add(false); continue; }
            olds.Add(p.boolValue); p.boolValue = false; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a);
        }
        AssetDatabase.SaveAssets();

        string msg;
        try
        {
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Game.unity" },
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None
            };
            var rep = BuildPipeline.BuildPlayer(opts);
            msg = "YSPS Web build: " + rep.summary.result + " · " + (rep.summary.totalSize / (1024 * 1024)) + " MB · errores " + rep.summary.totalErrors + " · " + outDir;
        }
        finally
        {
            for (int i = 0; i < assets.Count; i++)
            {
                var so = new SerializedObject(assets[i]); var p = so.FindProperty("m_AdditionalLightShadowsSupported");
                if (p != null) { p.boolValue = olds[i]; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(assets[i]); }
            }
            AssetDatabase.SaveAssets();
        }
        Debug.Log(msg);
        File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "../Build/web_build_result.txt")), msg);
    }
}
