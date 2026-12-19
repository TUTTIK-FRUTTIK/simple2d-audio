#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

/// <summary>Settings GUI shared by the Tools > Audio > Settings window and Project Settings.</summary>
public static class AudioSettingsDrawer
{
    public static void Draw(AudioPluginSettings settings)
    {
        EditorGUIUtility.labelWidth = 110;
        var so = new SerializedObject(settings);

        EditorGUILayout.PropertyField(so.FindProperty("library"));
        EditorGUILayout.PropertyField(so.FindProperty("voiceCount"));

        var foldersProperty = so.FindProperty("sourceFolders");
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Source Folders (scanned with all subfolders)", EditorStyles.boldLabel);

        var list = new ReorderableList(so, foldersProperty, draggable: true, displayHeader: false,
            displayAddButton: false, displayRemoveButton: true);
        list.drawElementCallback = (rect, index, active, focused) =>
        {
            var element = foldersProperty.GetArrayElementAtIndex(index);
            string path = element.stringValue;
            bool valid = !string.IsNullOrEmpty(path) && AssetDatabase.IsValidFolder(path);
            string previous = path;

            rect.height = EditorGUIUtility.singleLineHeight;
            EditorGUI.BeginProperty(rect, GUIContent.none, element);
            var content = new GUIContent(path, valid ? path : "Folder not found: " + path);
            string newPath = EditorGUI.TextField(rect, content, path);
            EditorGUI.EndProperty();

            element.stringValue = newPath;
            if (newPath != previous) so.ApplyModifiedProperties();
        };

        list.DoLayoutList();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Folder…"))
        {
            string picked = PickFolder();
            if (picked != null)
            {
                foldersProperty.arraySize++;
                foldersProperty.GetArrayElementAtIndex(foldersProperty.arraySize - 1).stringValue = picked;
                so.ApplyModifiedProperties();
            }
        }

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();

        so.ApplyModifiedProperties();

        EditorGUILayout.Space();
        int clipCount = settings.library != null && settings.library.clips != null ? settings.library.clips.Length : 0;
        EditorGUILayout.HelpBox($"Clips in library: {clipCount}", MessageType.None);

        bool wasEnabled = GUI.enabled;
        GUI.enabled = wasEnabled && settings.library != null;
        if (GUILayout.Button("Rescan Now"))
            EditorApplication.delayCall += AudioPluginTools.RescanNow;
        GUI.enabled = wasEnabled;
    }

    /// <summary>Opens a folder picker and returns the project-relative path, or null.</summary>
    private static string PickFolder()
    {
        string absolute = EditorUtility.OpenFolderPanel("Select audio folder", "Assets", "");
        if (string.IsNullOrEmpty(absolute)) return null;

        string dataPath = Path.GetFullPath(Application.dataPath);
        string full = Path.GetFullPath(absolute);

        if (!full.StartsWith(dataPath + Path.DirectorySeparatorChar))
            return null;

        return "Assets/" + full.Substring(dataPath.Length + 1).Replace('\\', '/');
    }
}
#endif
