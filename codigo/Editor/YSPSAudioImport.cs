using UnityEditor;
using UnityEngine;

/// <summary>Las canciones largas de Resources/Audio se guardan comprimidas en memoria (Vorbis): pesan poco en el navegador y el bucle sigue sin cortes.</summary>
public class YSPSAudioImport : AssetPostprocessor
{
    public override uint GetVersion() { return 3; }   // subir el número fuerza a reimportar las canciones con estos ajustes
    void OnPreprocessAudio()
    {
        if (!assetPath.Replace('\\', '/').StartsWith("Assets/Resources/Audio/")) return;
        var imp = (AudioImporter)assetImporter; imp.forceToMono = false; imp.loadInBackground = false; imp.ambisonic = false;
        var s = new AudioImporterSampleSettings { loadType = AudioClipLoadType.CompressedInMemory, compressionFormat = AudioCompressionFormat.Vorbis, quality = 0.7f, sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate };
        s.preloadAudioData = true; imp.defaultSampleSettings = s;
        imp.SetOverrideSampleSettings("WebGL", s);
    }
}
