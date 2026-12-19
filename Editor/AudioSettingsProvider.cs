#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Exposes the audio plugin settings under Project Settings.</summary>
public class AudioSettingsProvider : SettingsProvider
{
    private const string SettingsPath = "Project/Audio Plugin";

    public AudioSettingsProvider(string path, SettingsScope scopes = SettingsScope.Project)
        : base(path, scopes)
    {
    }

    [SettingsProvider]
    public static SettingsProvider Create()
    {
        var provider = new AudioSettingsProvider(SettingsPath);
        provider.keywords = new[] { "audio", "sfx", "sound", "library", "voices" };
        return provider;
    }

    public override void OnGUI(string searchContext)
    {
        using (new EditorGUI.IndentLevelScope(1))
        {
            AudioPluginSettings settings = AudioPluginTools.GetOrCreateSettings();
            AudioSettingsDrawer.Draw(settings);
        }
    }

    public override void OnDeactivate()
    {
        base.OnDeactivate();
        // The project settings window closes without saving; make sure edits persist.
        AssetDatabase.SaveAssets();
    }
}
#endif
