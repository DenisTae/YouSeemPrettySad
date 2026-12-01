#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Al abrir el proyecto crea automáticamente: materiales base (Resources/Mats), las 8 escenas, la lista de escenas del build
/// y los ajustes de importación del audio. También añade el menú YSPS (compilar WebGL / PC).
/// </summary>
public static class YSPSSetup
{

    [InitializeOnLoadMethod]
    static void Auto()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            try
            {
                // Corrige el fondo fucsia incluso cuando Game.unity ya existía.
                bool wasMissing = !File.Exists("Assets/Resources/Mats/_base.mat") || !File.Exists("Assets/Scenes/Game.unity");
                EnsurePipelineIfAvailable();
                AvoidVariantExplosion();
                CreateMaterials();
                if (wasMissing)
                {
                    ConfigureAudio(); CreateGameScene();
                    Debug.Log("YSPS: se prepararon los materiales y la escena Game.");
                }
                AssetDatabase.SaveAssets();
            }
            catch (System.Exception e) { Debug.LogError("YSPS auto-setup: " + e); }
        };
    }

    [MenuItem("YSPS/0 · Reparar fondo fucsia y materiales (Unity 6)", false, 8)]
    public static void FixMagenta()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("YSPS", "Detén Play antes de reparar los materiales.", "Aceptar");
            return;
        }
        EnsurePipelineIfAvailable();
        AvoidVariantExplosion();
        CreateMaterials();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("YSPS: Reparación de materiales completada. Si la escena estaba ejecutándose, vuelve a iniciar Play.");
        EditorUtility.DisplayDialog("YSPS - Materiales", "Materiales base reparados para el pipeline activo. Vuelve a iniciar Play. Si el rosa fucsia continúa, revisa Edit > Project Settings > Graphics y Quality.", "Entendido");
    }

    // No instalamos URP/Lit en 'Always Included Shaders': incluir todas sus
    // variantes disparaba compilaciones de shaders muy prolongadas en WebGL.
    static void EnsurePipelineIfAvailable()
    {
        RenderPipelineAsset active = QualitySettings.renderPipeline != null
            ? QualitySettings.renderPipeline : GraphicsSettings.defaultRenderPipeline;
        if (active != null)
        {
            Debug.Log("YSPS: pipeline activo: " + active.name);
            return;
        }
        // En un proyecto Universal 3D a veces el asset URP está creado pero
        // no asignado en los ajustes del proyecto: esto causa materiales fucsia.
        string[] guids = AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset", new[] { "Assets" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var candidate = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(path);
            if (candidate == null || !candidate.GetType().FullName.Contains("UniversalRenderPipelineAsset")) continue;
            GraphicsSettings.defaultRenderPipeline = candidate;
            QualitySettings.renderPipeline = candidate;
            Debug.Log("YSPS: URP asignado automáticamente: " + path);
            return;
        }
        Debug.LogWarning("YSPS: no se encontró un URP Asset asignable. Se utilizarán shaders Standard del pipeline Built-in. Para URP: instala Universal RP y asigna un URP Asset en Project Settings > Graphics.");
    }

    // En paquetes anteriores se añadió URP/Lit a Always Included Shaders,
    // lo que puede forzar millones de variantes al compilar WebGL.
    static void AvoidVariantExplosion()
    {
        var settings = GraphicsSettings.GetGraphicsSettings();
        if (settings == null) return;
        var so = new SerializedObject(settings);
        var shaders = so.FindProperty("m_AlwaysIncludedShaders");
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (shaders == null || lit == null) return;
        int removed = 0;
        for (int i = shaders.arraySize - 1; i >= 0; i--)
        {
            if (shaders.GetArrayElementAtIndex(i).objectReferenceValue != lit) continue;
            int before = shaders.arraySize;
            shaders.DeleteArrayElementAtIndex(i);
            // Para referencias a Object Unity primero puede convertir el
            // elemento en null; la segunda eliminación compacta el array.
            if (shaders.arraySize == before && i < shaders.arraySize)
                shaders.DeleteArrayElementAtIndex(i);
            removed++;
        }
        if (removed > 0)
        {
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("YSPS: se retiró URP/Lit de Always Included Shaders (" + removed + "). Los materiales siguen utilizando URP/Lit normalmente.");
        }
    }

    /// <summary>UN SOLO CLIC: prepara todo (materiales, audio, escena Game), la abre y arranca el juego.</summary>
    [MenuItem("YSPS/▶ JUGAR - TODO AUTOMÁTICO (1 clic) %#g", false, 0)]
    public static void OneClick()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        BuildAll();
        EditorSceneManager.OpenScene("Assets/Scenes/Game.unity", OpenSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("YSPS/1 · Crear materiales, audio y escena Game", false, 20)]
    public static void BuildAll()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("YSPS: Detén Play antes de generar Game.unity."); return; }
        EnsurePipelineIfAvailable(); AvoidVariantExplosion(); CreateMaterials(); ConfigureAudio(); CreateGameScene();
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("YOU SEEM PRETTY SAD listo. Assets/Scenes/Game.unity creada. Pulsa Play.");
    }

    static void CreateMaterials()
    {
        Directory.CreateDirectory("Assets/Resources/Mats");
        var shader = Pal.LitShader();
        if (shader == null) throw new System.Exception("No se encontró un shader de superficie válido.");
        Make("_base", shader, m => { });
        Make("_emit", shader, m =>
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.black);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        });
        Make("_glass", shader, m => Pal.MakeTransparent(m));
    }

    static void Make(string name, Shader shader, System.Action<Material> configure)
    {
        string path = "Assets/Resources/Mats/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing == null)
        {
            var created = new Material(shader) { name = name };
            configure(created);
            AssetDatabase.CreateAsset(created, path);
            return;
        }
        if (existing.shader != shader)
        {
            existing.shader = shader;
            existing.renderQueue = -1;
            Debug.Log("YSPS: shader reparado en " + path + " -> " + shader.name);
        }
        configure(existing);
        EditorUtility.SetDirty(existing);
    }

    static void ConfigureAudio()
    {
        foreach (var g in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Resources/Audio" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(g); var imp = AssetImporter.GetAtPath(p) as AudioImporter; if (imp == null) continue;
            var s = new AudioImporterSampleSettings { loadType = AudioClipLoadType.CompressedInMemory, compressionFormat = AudioCompressionFormat.Vorbis, quality = 0.55f, sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate };
            imp.defaultSampleSettings = s; imp.SetOverrideSampleSettings("WebGL", s); imp.loadInBackground = true; imp.SaveAndReimport();
        }
    }

    // Los shaders de Materials referenciados se incluyen automáticamente
    // en el build; no añadir URP/Lit manualmente a Always Included.

    static void CreateGameScene()
    {
        Directory.CreateDirectory("Assets/Scenes"); string path = "Assets/Scenes/Game.unity";
        var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var go = new GameObject("YSPS_Bootstrap"); go.AddComponent<SceneBootstrap>().kind = SceneKind.MainMenu;
        EditorSceneManager.SaveScene(sc, path); EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
    }

    [MenuItem("YSPS/Intercambiar música: The Cure <-> Cigarette Smoke", false, 40)]
    public static void SwapSongs()
    {
        string a = "Assets/Resources/Audio/l2_the_cure.ogg", b = "Assets/Resources/Audio/l4_cigarette_smoke.ogg", t = "Assets/Resources/Audio/_tmp_swap.ogg";
        AssetDatabase.MoveAsset(a, t); AssetDatabase.MoveAsset(b, a); AssetDatabase.MoveAsset(t, b); AssetDatabase.Refresh();
        Debug.Log("Canciones intercambiadas: ahora el nivel 2 usa lo que antes usaba el nivel 4.");
    }

    [MenuItem("YSPS/2 · Configurar y compilar WebGL", false, 21)]
    public static void BuildWebGL()
    {
        BuildAll(); PlayerSettings.productName = "YOU SEEM PRETTY SAD"; PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip; PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.memorySize = 512; PlayerSettings.defaultWebScreenWidth = 1280; PlayerSettings.defaultWebScreenHeight = 720;
        Build(BuildTarget.WebGL, "Builds/WebGL");
    }
    [MenuItem("YSPS/3 · Compilar para PC (Windows 64)", false, 22)]
    public static void BuildPC() { BuildAll(); Build(BuildTarget.StandaloneWindows64, "Builds/PC/YouSeemPrettySad.exe"); }
    static void Build(BuildTarget t, string path)
    {
        var rep = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Game.unity" }, path, t, BuildOptions.None); Debug.Log("Build " + t + ": " + rep.summary.result + " → " + path);
    }
}
#endif
