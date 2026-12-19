#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Keeps the library and the AudioId enum in sync whenever audio files change
/// inside any of the source folders (subfolders included).
/// </summary>
public class AudioAssetsHandler : AssetPostprocessor
{
    static void OnPostprocessAllAssets(
        string[] importedAssets,
        string[] deletedAssets,
        string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        var settings = AssetDatabase.LoadAssetAtPath<AudioPluginSettings>(AudioPluginTools.SettingsAssetPath);
        if (settings == null || settings.sourceFolders == null) return;

        string[] folders = settings.sourceFolders
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Select(f => f.Trim().TrimEnd('/'))
            .ToArray();

        if (folders.Length == 0) return;

        // The library asset often lives inside a source folder; saving it must not
        // count as new audio, or every rescan triggers another rescan forever.
        string libraryPath = settings.library != null ? AssetDatabase.GetAssetPath(settings.library) : null;

        bool touchedAudio = importedAssets.Concat(deletedAssets).Concat(movedAssets).Concat(movedFromAssetPaths)
            .Where(p => !p.EndsWith(".meta"))
            .Where(p => libraryPath == null || !string.Equals(p, libraryPath, System.StringComparison.OrdinalIgnoreCase))
            .Any(p => folders.Any(f => p.StartsWith(f + "/")));

        if (!touchedAudio) return;

        EditorApplication.delayCall += AudioPluginTools.RescanNow;
    }
}
#endif
