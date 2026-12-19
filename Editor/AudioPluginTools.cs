#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;

/// <summary>
/// Editor-side entry points: settings asset lookup/creation, library population
/// and the menu items.
/// </summary>
public static class AudioPluginTools
{
    private const string MenuRoot = "Tools/Audio/";

    /// <summary>Package root (e.g. "Packages/com.simple2d.audio"), resolved from the assembly.</summary>
    public static string PackageRoot
    {
        get
        {
            UnityEditor.PackageManager.PackageInfo package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(AudioLibrary).Assembly);
            return package != null
                ? package.assetPath
                : Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? "", "Packages/com.simple2d.audio").Replace('\\', '/');
        }
    }

    public static string SettingsAssetPath => $"{PackageRoot}/Runtime/Resources/{AudioPluginSettings.ResourcePath}.asset";

    [MenuItem(MenuRoot + "Settings")]
    public static void OpenSettings()
    {
        GetOrCreateSettings();
        AudioSettingsWindow.Open();
    }

    [MenuItem(MenuRoot + "Rescan Now")]
    public static void RescanNow()
    {
        AudioPluginSettings settings = GetOrCreateSettings();
        if (settings == null) return;

        RefreshAll(settings);
    }

    /// <summary>Loads the settings asset, creating it (and a library) when missing.</summary>
    public static AudioPluginSettings GetOrCreateSettings()
    {
        var settings = AssetDatabase.LoadAssetAtPath<AudioPluginSettings>(SettingsAssetPath);
        if (settings == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsAssetPath));

            settings = ScriptableObject.CreateInstance<AudioPluginSettings>();
            settings.sourceFolders = new[] { "Assets/Audio/SFX" };

            AssetDatabase.CreateAsset(settings, SettingsAssetPath);
        }

        if (settings.library == null)
        {
            // Reuse an existing library (the project may already have one) before making a new one.
            string[] guids = AssetDatabase.FindAssets("t:AudioLibrary");
            if (guids.Length > 0)
                settings.library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(AssetDatabase.GUIDToAssetPath(guids[0]));
            else
            {
                var library = ScriptableObject.CreateInstance<AudioLibrary>();
                string libraryPath = Path.ChangeExtension(SettingsAssetPath, string.Empty).TrimEnd('.') + "Library.asset";
                AssetDatabase.CreateAsset(library, libraryPath);
                settings.library = library;
            }

            EditorUtility.SetDirty(settings);
        }

        return settings;
    }

    /// <summary>Rebuilds the library clip list and regenerates the AudioId enum.</summary>
    public static void RefreshAll(AudioPluginSettings settings)
    {
        AudioLibrary library = settings.library;
        if (library == null) return;

        if (Populate(library, settings.sourceFolders))
        {
            EditorUtility.SetDirty(library);
            AudioIdGenerator.Regenerate(library);
            AssetDatabase.SaveAssets();
        }
    }

    /// <summary>
    /// Fills the library with every AudioClip under the folders (recursively).
    /// Returns true when the library was actually modified; false when nothing
    /// changed or no valid folder was given.
    /// </summary>
    public static bool Populate(AudioLibrary library, string[] folders)
    {
        if (folders == null) return false;

        var validFolders = new System.Collections.Generic.List<string>();
        foreach (string folder in folders)
        {
            if (string.IsNullOrWhiteSpace(folder)) continue;

            if (!AssetDatabase.IsValidFolder(folder))
            {
                Debug.LogWarning($"[AudioPlugin] Folder not found, skipping: '{folder}'");
                continue;
            }

            validFolders.Add(folder);
        }

        if (validFolders.Count == 0)
        {
            Debug.LogWarning("[AudioPlugin] No source folders set. Open Tools > Audio > Settings.");
            return false;
        }

        string[] guids = AssetDatabase.FindAssets("t:AudioClip", validFolders.ToArray());

        var clips = new System.Collections.Generic.List<AudioClip>(guids.Length);
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip != null)
                clips.Add(clip);
        }

        clips.Sort((a, b) =>
            string.Compare(AssetDatabase.GetAssetPath(a),
                AssetDatabase.GetAssetPath(b),
                System.StringComparison.OrdinalIgnoreCase));

        AudioClip[] newClips = clips.ToArray();
        string[] newIds = AssignIds(clips);

        // Only write the library when something actually changed. Re-saving it on every
        // rescan re-imports the asset, which lives inside the source folders and would
        // trigger another rescan, looping forever.
        bool changed = library.clips == null || library.ids == null
            || library.clips.Length != newClips.Length
            || library.ids.Length != newIds.Length;

        if (!changed)
        {
            for (int i = 0; i < newClips.Length; i++)
            {
                if (library.clips[i] != newClips[i] || library.ids[i] != newIds[i])
                {
                    changed = true;
                    break;
                }
            }
        }

        if (changed)
        {
            library.clips = newClips;
            library.ids = newIds;
            Debug.Log($"[AudioPlugin] '{library.name}' now has {clips.Count} clip(s) from {validFolders.Count} folder(s).");
        }

        return changed;
    }

    /// <summary>
    /// Enum member name for each clip. Mirrors AudioIdGenerator, so the library and the
    /// generated enum always agree.
    /// </summary>
    private static string[] AssignIds(System.Collections.Generic.List<AudioClip> clips)
    {
        var usedNames = new System.Collections.Generic.HashSet<string>();
        var ids = new string[clips.Count];

        for (int i = 0; i < clips.Count; i++)
        {
            string id = AudioIdGenerator.SanitizeIdentifier(clips[i].name);
            if (string.IsNullOrEmpty(id)) continue;

            string final = id;
            int suffix = 2;
            while (!usedNames.Add(final))
                final = $"{id}_{suffix++}";

            ids[i] = final;
        }

        return ids;
    }
}
#endif
