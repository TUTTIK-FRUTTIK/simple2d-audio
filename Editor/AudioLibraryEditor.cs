#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AudioLibrary))]
public class AudioLibraryEditor : Editor
{
    private Vector2 scroll;

    public override void OnInspectorGUI()
    {
        var lib = (AudioLibrary)target;

        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox(
            $"Clips are filled automatically from the folders in Tools > Audio > Settings.\n" +
            $"{lib.clips?.Length ?? 0} clip(s), {lib.ids?.Length ?? 0} id(s).",
            MessageType.Info);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Rescan Now"))
            AudioPluginTools.RescanNow();
        if (GUILayout.Button("Audio Settings"))
            AudioPluginTools.OpenSettings();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();
        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.MinHeight(60), GUILayout.MaxHeight(360));
        int count = Mathf.Min(lib.clips?.Length ?? 0, lib.ids?.Length ?? 0);
        for (int i = 0; i < count; i++)
        {
            bool wasEnabled = GUI.enabled;
            GUI.enabled = false;
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.TextField(lib.ids[i], GUILayout.Width(150));
                EditorGUILayout.ObjectField(lib.clips[i], typeof(AudioClip), false);
                EditorGUILayout.EndHorizontal();
            GUI.enabled = wasEnabled;
        }
        EditorGUILayout.EndScrollView();
    }
}
#endif
