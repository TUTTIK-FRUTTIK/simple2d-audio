#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class AudioSettingsWindow : EditorWindow
{
    public static void Open()
    {
        var window = GetWindow<AudioSettingsWindow>();
        window.titleContent = new GUIContent("Audio Settings");
        window.minSize = new Vector2(360, 260);
    }

    private void OnGUI()
    {
        AudioPluginSettings settings = AudioPluginTools.GetOrCreateSettings();
        AudioSettingsDrawer.Draw(settings);
    }
}
#endif
